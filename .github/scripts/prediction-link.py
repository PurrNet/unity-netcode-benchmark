#!/usr/bin/env python3
"""One client's UDP link to its server: delays, drops and counts its datagrams, whatever the netcode.

Runs as a process of its own for each client, so no player's traffic waits for another's. Writes a JSON line of
running totals every 100 ms; the launcher subtracts the two that bound the measured window.
"""
import argparse
import json
import queue
import random
import socket
import sys
import threading
import time


class Direction:
    """Datagrams one way, in order: each leaves `delay` seconds after it came."""

    def __init__(self, delay, loss, seed):
        self.delay, self.loss = delay, loss
        self.random = random.Random(seed)
        self.waiting = queue.SimpleQueue()
        self.datagrams = self.bytes = self.dropped = 0
        self.latest = 0.0  # The most one left after its time, which says whether the relay kept up

    def take(self, data):
        # What the sender put on the wire counts, and the loss is the network's.
        self.datagrams += 1
        self.bytes += len(data)
        if self.loss and self.random.random() < self.loss:
            self.dropped += 1
            return
        self.waiting.put((time.perf_counter() + self.delay, data))

    def run(self, send):
        while True:
            due, data = self.waiting.get()
            left = due - time.perf_counter()
            if left > 0:
                time.sleep(left)
            self.latest = max(self.latest, time.perf_counter() - due)
            try:
                send(data)
            except OSError:
                pass  # The other side is gone; the players say so themselves.

    def totals(self):
        return dict(datagrams=self.datagrams, bytes=self.bytes, dropped=self.dropped, latestMs=self.latest * 1000)


def udp():
    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    sock.setsockopt(socket.SOL_SOCKET, socket.SO_RCVBUF, 4 << 20)
    sock.setsockopt(socket.SOL_SOCKET, socket.SO_SNDBUF, 4 << 20)
    return sock


class Link:
    def __init__(self, listen, server, rtt_ms=0, loss_percent=0, seed=1, host='127.0.0.1'):
        self.client = None
        self.near, self.far = udp(), udp()
        self.near.bind(('127.0.0.1', listen))
        self.far.bind(('127.0.0.1' if host == '127.0.0.1' else '0.0.0.0', 0))
        self.server = (host, server)
        self.up = Direction(rtt_ms / 2000, loss_percent / 100, seed * 2)
        self.down = Direction(rtt_ms / 2000, loss_percent / 100, seed * 2 + 1)

    def receive(self, sock, direction, from_client):
        while True:
            try:
                data, address = sock.recvfrom(65535)
            except ConnectionResetError:
                continue  # Windows reports an unreachable peer on the next receive
            except OSError:
                return
            if from_client:
                self.client = address
            direction.take(data)

    def to_client(self, data):
        if self.client:
            self.near.sendto(data, self.client)

    def start(self):
        for target, arguments in ((self.receive, (self.near, self.up, True)), (self.receive, (self.far, self.down, False)),
                                  (self.up.run, (lambda data: self.far.sendto(data, self.server),)), (self.down.run, (self.to_client,))):
            threading.Thread(target=target, args=arguments, daemon=True).start()

    def totals(self):
        return dict(at=time.monotonic(), up=self.up.totals(), down=self.down.totals())


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--listen', type=int, required=True)
    parser.add_argument('--server', type=int, required=True)
    parser.add_argument('--server-host', default='127.0.0.1')
    parser.add_argument('--rtt', type=float, default=0, help='Milliseconds there and back')
    parser.add_argument('--loss', type=float, default=0, help='Percent dropped each way')
    parser.add_argument('--seed', type=int, default=1)
    args = parser.parse_args()
    sys.setswitchinterval(0.0005)
    link = Link(args.listen, args.server, args.rtt, args.loss, args.seed, args.server_host)
    link.start()
    while True:
        print(json.dumps(link.totals()), flush=True)
        time.sleep(0.1)


if __name__ == '__main__':
    main()
