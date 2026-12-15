# Prediction benchmark

Separate from the replication benchmark; no physics or graphics. Workloads: **held-input-v3**, a 12-byte input and 32-byte integer state, where the last command goes on moving its object every tick; **arena-v1**, a top-down shooter by the same whole-number rules in every solution (prediction/Arena), where objects are its actors, a player's each and bots. Arena ticks/s is how fast its match ran: under the tick rate, the solution could not keep up.

Sequential cases; the server alone on one machine, the clients 1 to a machine on others. This is a diagnostic baseline, not a ranking. Fusion and Quantum use Photon Cloud; the others use loopback or, between machines, Tailscale. Quantum has no server that runs the game: the harness's server peer only watches its match, so it has no server rows. Cases with an RTT went through a link of the harness's own that delays, drops and counts each client's datagrams; `direct` ones had none. Quantum's client adds what Photon's own distance leaves of that round trip, and counts its own traffic; that delaying costs more processor time than its match, so its CPU is shown only without it. Traffic includes UDP and IPv4 headers.

The clients' machines were 81 to 175 ms from where their match was, there and back, and the harness added what that left of the round trip, so RTT is the whole of it: 170 to 175 ms. To Photon's servers it was 81 to 144 ms, which Quantum's matches run on and Fusion's go through where a client can't reach its server. **6 of 192 machine shares were further away than the round trip asked for.**

Client figures average peers within a run, then take the median across repeats. CPU is whole-process, all threads, as a percentage of one core. Frame time includes the 60 fps cap. RSS is the process-lifetime high-water mark. Machine is how much of all its processors the peer's machine used, the busiest one's for clients: near 100% the machine held its players back, and the figures are its limit and not the solution's. Estimated GC allocation is marked with `~`.

**Native replay counts have different definitions and prediction scopes.** They explain work within an adapter; they are not interchangeable amounts of service.

Input distribution is native: Fusion, Quantum and the Framework collect one 12-byte command per player per tick, shared by that player's pawns; PurrDiction/FishNet collect commands per owned pawn. Input record counts are not normalized. This workload does not compare independently controlled objects.

Detailed telemetry is optional: development players enable it by default; release players disable it. On, off and unrecorded legacy modes are never pooled.

Validated cases: 24 / 24.


## Full prediction

A client predicts and re-simulates every object, other players' included. The harness rejects a case whose remote objects were simulated less than owned ones.

| Solution | Clients | Hz | Objects | RTT ms | Loss % | Role | Details | Repeats | CPU % | Machine % | Frame p95 ms | Heap MiB | Peak RSS MiB | GC bytes/s | Calls/s | Native replay calls/s | Unconfirmed ticks | Up KiB/s | Down KiB/s | Arena ticks/s |
|---|---:|---:|---:|---:|---:|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| fishnet | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 11.93 | 5.63 | 16.67 | 8.83 | 134.76 | ~375471.17 | 288637.91 | 273273.93 | unavailable | 3.57 | 999.41 | 60.05 |
| fishnet | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 9.32 | 2.94 | 16.67 | 9.70 | 135.71 | ~2056449.38 | 15362.07 | 0.00 | unavailable | 7995.27 | 28.59 | 60.01 |
| fishnet | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 53.71 | 20.27 | 16.67 | 31.84 | 163.52 | ~1486854.05 | 1366789.83 | 1305281.06 | unavailable | 3.58 | 4016.26 | 60.07 |
| fishnet | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 31.92 | 8.36 | 16.67 | 32.93 | 171.32 | ~53490658.50 | 61470.28 | 0.00 | unavailable | 32130.10 | 28.66 | 60.03 |
| framework | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 5.01 | 2.73 | 16.67 | 2.90 | 186.92 | ~818.44 | 180010.99 | 164656.76 | 13.31 | 5.08 | 8.12 | 59.98 |
| framework | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 3.14 | 1.39 | 16.67 | 3.51 | 187.56 | ~818.39 | 15361.94 | 0.00 | 0.00 | 64.96 | 40.66 | 60.01 |
| framework | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 8.34 | 4.05 | 16.67 | 3.99 | 192.12 | ~818.47 | 305436.25 | 244000.18 | 12.92 | 5.05 | 8.12 | 59.99 |
| framework | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 4.04 | 0.77 | 16.67 | 4.62 | 190.66 | ~818.42 | 61449.98 | 0.00 | 0.00 | 64.94 | 40.42 | 60.01 |
| framework-search | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 7.27 | 3.18 | 16.67 | 3.08 | 201.87 | ~818.36 | 84378.72 | 69017.37 | 13.38 | 5.10 | 8.12 | 60.00 |
| framework-search | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 3.86 | 1.36 | 16.67 | 3.67 | 198.71 | ~818.41 | 15362.30 | 0.00 | 0.00 | 64.95 | 40.82 | 60.01 |
| framework-search | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 17.43 | 7.82 | 16.67 | 4.62 | 217.38 | ~886.62 | 314626.19 | 253188.84 | 13.36 | 5.11 | 8.17 | 60.00 |
| framework-search | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 8.25 | 2.14 | 16.67 | 5.23 | 211.32 | ~818.45 | 61451.58 | 0.00 | 0.00 | 65.35 | 40.92 | 60.01 |
| fusion | 8 | 60 | 256 | 170 | - | client | off | 2 | 7.19 | 2.79 | 16.67 | 4.94 | 398.92 | ~5626.95 | 68546.37 | 53182.04 | unavailable | unavailable | unavailable | 60.02 |
| fusion | 8 | 60 | 256 | 170 | - | server | off | 2 | 6.77 | 1.70 | 16.67 | 4.07 | 397.83 | ~3137.28 | 15362.41 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 8 | 60 | 1024 | 170 | - | client | off | 2 | 9.54 | 3.30 | 16.67 | 11.72 | 408.38 | ~6378.98 | 160241.90 | 98746.19 | unavailable | unavailable | unavailable | 60.06 |
| fusion | 8 | 60 | 1024 | 170 | - | server | off | 2 | 7.62 | 2.07 | 16.67 | 6.32 | 402.25 | ~2455.29 | 61450.58 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| purrdiction | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 8.04 | 3.68 | 16.67 | 26.46 | 229.04 | ~276374.20 | 217454.16 | 202091.14 | unavailable | 8.12 | 139.53 | 60.01 |
| purrdiction | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 5.12 | 1.33 | 16.67 | 18.02 | 223.56 | ~5729.05 | 15362.73 | 0.00 | unavailable | 1116.23 | 64.94 | 60.01 |
| purrdiction | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 23.57 | 8.83 | 16.67 | 87.68 | 304.80 | ~25372.05 | 906302.09 | 844858.34 | unavailable | 8.32 | 495.00 | 60.00 |
| purrdiction | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 10.32 | 2.56 | 16.67 | 59.55 | 295.48 | ~10094.47 | 61453.50 | 0.00 | unavailable | 3960.01 | 66.53 | 60.01 |
| quantum | 8 | 60 | 256 | 170 | - | client | off | 2 | 6.92 | 2.31 | 16.67 | 5.20 | 142.40 | ~7694.29 | 77185.37 | 61818.39 | 10.01 | 9.88 | 6.55 | 60.03 |
| quantum | 8 | 60 | 1024 | 170 | - | client | off | 2 | 13.25 | 4.28 | 16.67 | 5.20 | 142.81 | ~2984.20 | 309711.09 | 248253.11 | 9.94 | 9.85 | 6.54 | 60.02 |

## Client prediction (Full prediction)

Each adapter counts replays differently. The ratio averages replay calls divided by forward calls per client. Unconfirmed ticks measure the average prediction lead. Input delay is sampled at the end of the window. A changing sequence number makes even held buttons a new input.

| Adapter | Workload | Clients | Hz | Objects | RTT ms | Loss % | Replays per forward call | Unconfirmed ticks | End input delay (ticks) |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
| fishnet | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | 17.79 | unavailable | unavailable |
| fishnet | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | 21.22 | unavailable | unavailable |
| framework | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | 10.72 | 13.31 | 0.00 |
| framework | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | 3.97 | 12.92 | 0.00 |
| framework-search | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | 4.49 | 13.38 | 0.00 |
| framework-search | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | 4.12 | 13.36 | 0.00 |
| fusion | arena-v1 | 8 | 60 | 256 | 170.00 | - | 3.46 | unavailable | unavailable |
| fusion | arena-v1 | 8 | 60 | 1024 | 170.00 | - | 1.61 | unavailable | unavailable |
| purrdiction | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | 13.15 | unavailable | unavailable |
| purrdiction | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | 13.75 | unavailable | unavailable |
| quantum | arena-v1 | 8 | 60 | 256 | 170.00 | - | 4.02 | 10.01 | 3.00 |
| quantum | arena-v1 | 8 | 60 | 1024 | 170.00 | - | 4.04 | 9.94 | 3.00 |

## Adapter semantics

- **fishnet**: state forwarding enabled: a client simulates and replays every object. Replay classification: ReplicateState.ContainsReplayed.
- **framework**: deterministic world prediction and rollback for every object; inputs on the wire. Replay classification: a predicted tick run again after a guess was wrong (PurrEmbedStatus.againTicks); confirmed ticks are not counted.
- **framework-search**: deterministic world prediction and rollback for every object; inputs on the wire. Replay classification: a predicted tick run again after a guess was wrong (PurrEmbedStatus.againTicks); confirmed ticks are not counted.
- **fusion**: Server mode with NetworkRunner.SetIsSimulated on every proxy: a client predicts and re-simulates every object. Replay classification: NetworkRunner.IsResimulation.
- **purrdiction**: FullPrediction for every object; world rollback. Replay classification: PredictionManager.isReplaying (verified + gap + speculative); diagnosticJson separates passes.
- **quantum**: deterministic world prediction and rollback for every object; inputs on the wire. Replay classification: a simulated tick no newer than one simulated before, verified or predicted.

## PurrDiction work counters

Existing per-world counters are read outside CPU timing, including release runs with detailed diagnostics off. Client peers are averaged before repeat medians. These describe work; CPU scores are not normalized.

Prepared delta frames/section bits include bodies replaced before sending. State/input sections exclude full frames and trailing event sections. Frame body bytes are before RPC compression, headers and fragmentation; they are not wire bandwidth. Start/end snapshots and lead-adjustment counters remain in raw JSON.

| Policy | Clients | Hz | Objects | Role | Prepared deltas/s | Prepared state kbit/s | Prepared input kbit/s | Frame body KiB/s | Received frames/s | Input sends/s |
|---|---:|---:|---:|---|---:|---:|---:|---:|---:|---:|
| purrdiction | 8 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.01 | 60.01 |
| purrdiction | 8 | 60 | 256 | server | 480.09 | 10442.00 | 168.02 | 1297.43 | 0.00 | 0.00 |
| purrdiction | 8 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.02 | 60.00 |
| purrdiction | 8 | 60 | 1024 | server | 480.11 | 42140.77 | 168.56 | 5166.97 | 0.00 | 0.00 |

Raw JSON contains per-peer counters, exact final state, native PurrDiction pass telemetry and build/source provenance. Validation happens after timing and requires every final state to equal server authority. This does not measure visual correction quality, input-to-display latency, physics interactions, or history growth under long latency.
