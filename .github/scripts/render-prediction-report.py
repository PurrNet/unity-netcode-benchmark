#!/usr/bin/env python3
"""Render the prediction / CSP benchmark report as a self-contained HTML page.

Matches the visual language of render-report.py (docs/index.html) while keeping
prediction workloads, metrics, and adapters completely separate from the
replication report.

Usage:
  render-prediction-report.py <latest.json> <out.html> [--json-out docs/prediction/latest.json]
                              [--run-url URL] [--title TITLE]
"""
import argparse
import json
import sys
from datetime import datetime, timezone
from pathlib import Path

TEMPLATE = r"""<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<title>__TITLE__</title>
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="preconnect" href="https://fonts.googleapis.com">
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Instrument+Sans:wght@400;500;600&family=JetBrains+Mono:wght@400;500&display=swap">
<style>
  :root {
    color-scheme: light;
    --page: #f9f9f7;
    --surface: #fcfcfb;
    --ink: #0b0b0b;
    --ink-2: #52514e;
    --muted: #898781;
    --grid: #e1e0d9;
    --axis: #c3c2b7;
    --ring: rgba(11, 11, 11, 0.10);
    --wash: rgba(11, 11, 11, 0.04);
    --accent: #2a78d6;
    --best: #006300;
    --best-wash: rgba(12, 163, 12, 0.10);
    --warn: #b45309;
    --warn-wash: rgba(180, 83, 9, 0.12);
    --fail: #cf222e;
    --fail-wash: rgba(207, 34, 46, 0.10);
    --s-framework: #eb6834;
    --s-framework-search: #f09a63;
    --s-purrdiction: #1baf7a;
    --s-quantum: #7c5ce6;
    --s-fusion: #e87ba4;
    --s-fishnet: #2a78d6;
  }
  @media (prefers-color-scheme: dark) {
    :root:not([data-theme="light"]) {
      color-scheme: dark;
      --page: #0d0d0d;
      --surface: #1a1a19;
      --ink: #ffffff;
      --ink-2: #c3c2b7;
      --muted: #898781;
      --grid: #2c2c2a;
      --axis: #383835;
      --ring: rgba(255, 255, 255, 0.10);
      --wash: rgba(255, 255, 255, 0.05);
      --accent: #3987e5;
      --best: #0ca30c;
      --best-wash: rgba(12, 163, 12, 0.16);
      --warn: #f0a24a;
      --warn-wash: rgba(240, 162, 74, 0.14);
      --fail: #f85149;
      --fail-wash: rgba(248, 81, 73, 0.14);
      --s-framework: #e05d28;
      --s-framework-search: #e5935c;
      --s-purrdiction: #199e70;
      --s-quantum: #8e70f2;
      --s-fusion: #d55181;
      --s-fishnet: #3987e5;
    }
  }
  :root[data-theme="dark"] {
    color-scheme: dark;
    --page: #0d0d0d;
    --surface: #1a1a19;
    --ink: #ffffff;
    --ink-2: #c3c2b7;
    --muted: #898781;
    --grid: #2c2c2a;
    --axis: #383835;
    --ring: rgba(255, 255, 255, 0.10);
    --wash: rgba(255, 255, 255, 0.05);
    --accent: #3987e5;
    --best: #0ca30c;
    --best-wash: rgba(12, 163, 12, 0.16);
    --warn: #f0a24a;
    --warn-wash: rgba(240, 162, 74, 0.14);
    --fail: #f85149;
    --fail-wash: rgba(248, 81, 73, 0.14);
    --s-framework: #e05d28;
    --s-framework-search: #e5935c;
    --s-purrdiction: #199e70;
    --s-quantum: #8e70f2;
    --s-fusion: #d55181;
    --s-fishnet: #3987e5;
  }

  * { box-sizing: border-box; }
  body {
    margin: 0;
    background: var(--page);
    color: var(--ink);
    font-family: "Instrument Sans", system-ui, -apple-system, "Segoe UI", sans-serif;
    font-size: 14px;
    line-height: 1.45;
  }
  .mono, table, .chip b { font-family: "JetBrains Mono", ui-monospace, "Cascadia Mono", Consolas, monospace; font-variant-numeric: tabular-nums; }
  a { color: var(--accent); }
  .wrap { max-width: 1440px; margin: 0 auto; padding: 24px clamp(16px, 3vw, 40px) 64px; display: grid; gap: 28px; }

  header { display: grid; gap: 10px; }
  header h1 { font-size: 22px; font-weight: 600; margin: 0; letter-spacing: -0.01em; text-wrap: balance; }
  .topbar { display: flex; flex-wrap: wrap; gap: 8px 16px; align-items: center; justify-content: space-between; }
  .eyebrow { font-size: 11px; letter-spacing: 0.08em; text-transform: uppercase; color: var(--muted); font-weight: 500; }
  .suite-nav { display: inline-flex; gap: 4px; padding: 3px; background: var(--surface); border: 1px solid var(--ring); border-radius: 8px; }
  .suite-nav a { text-decoration: none; font-size: 12px; font-weight: 500; padding: 4px 10px; border-radius: 5px; color: var(--ink-2); }
  .suite-nav a:hover { background: var(--wash); color: var(--ink); }
  .suite-nav a[aria-current="page"] { background: var(--ink); color: var(--page); }
  .chips { display: flex; flex-wrap: wrap; gap: 8px 10px; }
  .chip { display: inline-flex; gap: 6px; align-items: baseline; padding: 4px 10px; border: 1px solid var(--ring); border-radius: 999px; color: var(--ink-2); font-size: 12px; background: var(--surface); }
  .chip b { color: var(--ink); font-weight: 500; font-size: 12px; }
  .chip .sw { width: 10px; height: 10px; border-radius: 2px; align-self: center; }

  section { display: grid; gap: 10px; }
  section h2 { font-size: 16px; font-weight: 600; margin: 0; display: flex; flex-wrap: wrap; gap: 6px 10px; align-items: baseline; }
  section h2 .hint { font-weight: 400; }
  section > p { margin: 0; color: var(--ink-2); max-width: 82ch; }
  .explanation { color: var(--ink-2); font-size: 12px; max-width: 94ch; }
  .explanation summary { cursor: pointer; color: var(--muted); }
  .explanation p { margin: 8px 0 0; }
  .hint { color: var(--muted); font-size: 12px; }

  .controls { display: grid; gap: 12px; padding: 14px 16px; background: var(--surface); border: 1px solid var(--ring); border-radius: 8px; }
  .row { display: flex; flex-wrap: wrap; gap: 8px 16px; align-items: center; }
  .row .lbl { font-size: 11px; letter-spacing: 0.08em; text-transform: uppercase; color: var(--muted); font-weight: 500; min-width: 68px; }
  .seg { display: flex; flex-wrap: wrap; gap: 4px; }
  .seg button, .toggle { font: inherit; font-size: 13px; padding: 5px 10px; border-radius: 6px; border: 1px solid var(--ring); background: transparent; color: var(--ink-2); cursor: pointer; }
  .seg button:hover, .toggle:hover { background: var(--wash); }
  .seg button[aria-pressed="true"], .toggle[aria-pressed="true"] { background: var(--ink); color: var(--page); border-color: var(--ink); }
  .seg button:focus-visible, .toggle:focus-visible, .card:focus-visible { outline: 2px solid var(--accent); outline-offset: 2px; }

  .tablewrap { overflow-x: auto; border: 1px solid var(--ring); border-radius: 8px; background: var(--surface); }
  table { border-collapse: collapse; width: 100%; font-size: 13px; }
  th, td { padding: 8px 12px; text-align: right; border-bottom: 1px solid var(--grid); white-space: nowrap; }
  #detail th, #detail td { padding: 7px 9px; font-size: 12px; }
  th { color: var(--muted); font-weight: 500; font-size: 11px; letter-spacing: 0.06em; text-transform: uppercase; font-family: "Instrument Sans", system-ui, sans-serif; }
  th:first-child, td:first-child { text-align: left; }
  tr:last-child td { border-bottom: 0; }
  td.best { color: var(--best); background: var(--best-wash); font-weight: 500; }
  td.na { color: var(--muted); }
  td .rel { color: var(--muted); font-size: 11px; margin-left: 6px; }
  td.name { font-family: "Instrument Sans", system-ui, sans-serif; font-weight: 500; }
  td.name .sw { display: inline-block; width: 10px; height: 10px; border-radius: 2px; margin-right: 8px; vertical-align: -1px; }
  td .sub { color: var(--muted); font-size: 11px; margin-left: 6px; font-weight: 400; }
  td .sub.stall { color: var(--warn); }
  td.who { font-family: "Instrument Sans", system-ui, sans-serif; font-weight: 500; text-align: right; }
  td.who .sw { display: inline-block; width: 10px; height: 10px; border-radius: 2px; margin: 0 6px 0 10px; vertical-align: -1px; }
  tr.overloaded td, td.overloaded { background: var(--warn-wash); }
  tr.failed td, td.failed { background: var(--fail-wash); }
  .overload-note { color: var(--warn); }

  .grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(360px, 1fr)); gap: 14px; }
  .card { background: var(--surface); border: 1px solid var(--ring); border-radius: 8px; padding: 14px 14px 10px; display: grid; gap: 8px; cursor: pointer; text-align: left; font: inherit; color: inherit; }
  .card[aria-pressed="true"] { border-color: var(--ink); box-shadow: inset 0 0 0 1px var(--ink); }
  .card h3 { margin: 0; font-size: 13px; font-weight: 600; display: flex; justify-content: space-between; gap: 8px; align-items: baseline; }
  .card h3 small { font-weight: 400; color: var(--muted); font-size: 11px; text-align: right; }
  .card .cv { position: relative; height: 225px; }
  .card canvas { position: absolute; inset: 0; width: 100% !important; height: 100% !important; }
  .legend { display: flex; flex-wrap: wrap; gap: 6px 14px; font-size: 12px; color: var(--ink-2); }
  .legend span { display: inline-flex; align-items: center; gap: 6px; }
  .legend .sw { width: 10px; height: 10px; border-radius: 2px; }

  .semantics { margin: 0; padding: 0; list-style: none; display: grid; gap: 6px; }
  .semantics li { padding: 8px 12px; background: var(--surface); border: 1px solid var(--ring); border-radius: 6px; color: var(--ink-2); font-size: 13px; }
  .semantics li strong { color: var(--ink); font-weight: 600; }
  .semantics li .sw { display: inline-block; width: 10px; height: 10px; border-radius: 2px; margin-right: 8px; vertical-align: -1px; }
  .warnings { margin: 0; padding: 10px 14px 10px 30px; border: 1px solid var(--warn); border-radius: 8px; color: var(--warn); background: var(--surface); }
  .warnings li { margin: 2px 0; }
  footer { color: var(--muted); font-size: 12px; }
  @media (prefers-reduced-motion: no-preference) { .seg button, .toggle, .card { transition: background-color 120ms ease, border-color 120ms ease; } }
</style>
</head>
<body>
<div class="wrap">
  <header>
    <div class="topbar">
      <div class="eyebrow">Unity netcode benchmark</div>
      <nav class="suite-nav" aria-label="Benchmark suite">
        <a href="../">Replication</a>
        <a href="./" aria-current="page">Prediction (CSP)</a>
      </nav>
    </div>
    <h1 id="title">__TITLE__</h1>
    <div class="chips" id="meta"></div>
    <div class="chips" id="versions"></div>
  </header>

  <section>
    <h2>At a glance <span class="hint">&#xb7; lower is better</span></h2>
    <div class="row"><span class="lbl">Workload</span><div class="seg workloads" role="group" aria-label="Workload"></div></div>
    <div class="row" id="clients-row" hidden><span class="lbl">Clients</span><div class="seg clients" role="group" aria-label="Clients"></div></div>
    <div class="tablewrap"><table id="winners"></table></div>
    <p class="hint" id="winners-hint"></p>
    <div class="row"><span class="lbl">Peer role</span><div class="seg roles" role="group" aria-label="Peer role"></div></div>
    <div class="tablewrap"><table id="scorecard"></table></div>
    <p id="score-hint"></p>
    <p id="score-overload" class="overload-note" hidden></p>
    <details class="explanation">
      <summary>How to read this</summary>
      <p>This suite is separate from the replication benchmark: every client predicts and re-simulates <strong>all</strong> actors (full prediction), validated after timing by asserting exact final-state equality with server authority.</p>
      <p><strong>Framework</strong> uses the same spatial grid over arrays as Quantum, Fusion, PurrDiction and FishNet so all adapters execute equivalent arena simulation logic.</p>
      <p><strong>Quantum</strong> is input-relay (deterministic simulation runs on clients only; its server peer only observes, so it has no server row), runs with its default 3 ticks (50 ms at 60 Hz) of input delay, and reconciles on 20 Hz input bundles. <strong>Fusion</strong> reconciles on ~15–20 Hz server snapshots and uses Photon Cloud, where link traffic counters are unavailable. <strong>Framework</strong> runs at 0 ticks (0 ms) input delay and 60 Hz reconciliation.</p>
      <p><strong>Input &#8594; screen</strong> measures median client wall-clock delay from input poll to visible local actor reaction in LateUpdate (same-frame zero-delay engines sit near 0&#8211;17 ms; artificial input delay adds directly on top). <strong>Auth update</strong> measures mean wall-clock gap and frequency between fresh authoritative updates per remote player (16.7 ms &#8776; 60 Hz; 50 ms &#8776; 20 Hz). Green marks the best healthy values (within 1% tolerance, or 1.5 ms for responsiveness).</p>
    </details>
  </section>

  <section>
    <h2>Per workload <span class="hint" id="charts-hint"></span></h2>
    <div class="controls" role="region" aria-label="Chart controls">
      <div class="row"><span class="lbl">Peer role</span><div class="seg roles" role="group" aria-label="Peer role"></div></div>
      <div class="row"><span class="lbl">Metric</span><div class="seg" id="metrics" role="group" aria-label="Metric"></div></div>
      <div class="row">
        <span class="lbl">View</span>
        <button class="toggle" id="normalize" aria-pressed="false" title="Ratio to Framework in the same workload and role">Relative to Framework</button>
        <button class="toggle" id="logscale" aria-pressed="false">Log scale</button>
        <span class="hint" id="metric-hint"></span>
      </div>
    </div>
    <div class="legend" id="chart-legend" hidden></div>
    <div class="grid" id="charts"></div>
  </section>

  <section>
    <h2 id="detail-title"></h2>
    <p id="detail-hint"></p>
    <div class="tablewrap"><table id="detail"></table></div>
  </section>

  <section>
    <h2>Adapter semantics</h2>
    <ul class="semantics" id="semantics"></ul>
  </section>

  <section>
    <h2>Run notes</h2>
    <p id="run-notes"></p>
    <ul id="warnings" class="warnings" hidden></ul>
  </section>

  <footer id="footer"></footer>
</div>

<script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/4.5.1/chart.umd.min.js"></script>
<script>
const DATA = __DATA__;

const ORDER = ["framework", "quantum", "fusion", "purrdiction", "fishnet"];
const NAMES = {
  "framework": "Framework",
  "quantum": "Quantum",
  "fusion": "Fusion",
  "purrdiction": "PurrDiction",
  "fishnet": "FishNet"
};
const COLOR_VAR = {
  "framework": "--s-framework",
  "quantum": "--s-quantum",
  "fusion": "--s-fusion",
  "purrdiction": "--s-purrdiction",
  "fishnet": "--s-fishnet"
};

const ROLES = [
  { id: "client", label: "Client" },
  { id: "server", label: "Server" }
];

const METRICS = [
  { id: "cpu", label: "CPU %", unit: "%", hint: "Process CPU time (all threads) as % of one core", get: r => r.cpuPercent, fmt: v => v.toFixed(2) + "%" },
  { id: "down", label: "Download", unit: "KiB/s", hint: "On-wire download rate (UDP + IPv4 headers)", get: r => r.downloadBytesPerSecond != null ? r.downloadBytesPerSecond / 1024 : null, fmt: v => fmtRate(v) },
  { id: "up", label: "Upload", unit: "KiB/s", hint: "On-wire upload rate (UDP + IPv4 headers)", get: r => r.uploadBytesPerSecond != null ? r.uploadBytesPerSecond / 1024 : null, fmt: v => fmtRate(v) },
  { id: "gc", label: "GC alloc/s", unit: "KiB/s", hint: "Managed GC allocation rate across all threads", get: r => r.gcBytesPerSecond != null ? r.gcBytesPerSecond / 1024 : null, fmt: v => fmtRate(v) },
  { id: "heap", label: "Heap", unit: "MiB", hint: "Managed heap size at window end", get: r => r.managedHeapBytes != null ? r.managedHeapBytes / 1048576 : null, fmt: v => v.toFixed(2) + " MiB" },
  { id: "rss", label: "Peak RSS", unit: "MiB", hint: "Process-lifetime peak resident memory", get: r => r.peakRssBytes != null ? r.peakRssBytes / 1048576 : null, fmt: v => v.toFixed(1) + " MiB" },
  { id: "frame", label: "Frame p95", unit: "ms", hint: "95th percentile frame time (16.67 ms = 60 fps cap)", get: r => r.p95FrameMs, fmt: v => v.toFixed(2) + " ms" },
  { id: "inputDelay", label: "Input \u2192 screen", unit: "ms", hint: "Median wall-clock delay from input poll to visible local actor reaction in LateUpdate (lower is better)", get: r => r.inputToScreenP50Ms, fmt: v => v.toFixed(1) + " ms" },
  { id: "remoteGap", label: "Auth update gap", unit: "ms", hint: "Mean wall-clock interval between fresh authoritative updates per remote player (16.7 ms = 60 Hz; lower is better)", get: r => r.remoteUpdateGapAvgMs, fmt: v => v.toFixed(1) + " ms" },
  { id: "replays", label: "Replays / fwd", unit: "x", hint: "Native replay calls divided by forward calls (adapter-specific definitions)", get: r => r.replaysPerForward, fmt: v => v.toFixed(2) + "x", score: false }
];

function fmtRate(kib) {
  if (kib >= 1024) return (kib / 1024).toFixed(2) + " MiB/s";
  if (kib >= 100) return kib.toFixed(1) + " KiB/s";
  return kib.toFixed(2) + " KiB/s";
}
function fmtCpu(v) { return v.toFixed(2) + "%"; }
function fmtMem(bytes) { return (bytes / 1048576).toFixed(2) + " MiB"; }
function fmtRss(bytes) { return (bytes / 1048576).toFixed(1) + " MiB"; }
function css(name) { return getComputedStyle(document.documentElement).getPropertyValue(name).trim(); }
function colorOf(sol) { return css(COLOR_VAR[sol] || "--accent"); }
function nameOf(sol) { return NAMES[sol] || sol; }

function seriesKey(r) {
  const rtt = r.rttMs == null ? "direct" : String(r.rttMs);
  return `${r.workload}|${r.objects}|${r.tickRate}|${rtt}`;
}
function workloadKey(r) {
  const rtt = r.rttMs == null ? "direct" : String(r.rttMs);
  return `${r.workload}|${r.objects}|${r.clients}|${r.tickRate}|${rtt}`;
}
function workloadLabel(w) {
  const base = w.workload === "arena-v1" ? "Arena" : w.workload;
  return `${base} \u00b7 ${w.objects.toLocaleString()} actors`;
}
function workloadSub(w) {
  const rtt = w.rttMs == null ? "direct" : `${w.rttMs} ms RTT`;
  return `${w.clients} clients \u00b7 ${w.tickRate} Hz \u00b7 ${rtt}`;
}
function seriesSub(s) {
  const rtt = s.rttMs == null ? "direct" : `${s.rttMs} ms RTT`;
  const cLabel = s.clientCounts.length > 1
    ? `${s.clientCounts[0]}\u2013${s.clientCounts[s.clientCounts.length - 1]} clients`
    : `${s.clientCounts[0]} clients`;
  return `${cLabel} \u00b7 ${s.tickRate} Hz \u00b7 ${rtt}`;
}

const solutions = ORDER.filter(s => DATA.groups.some(g => g.solution === s))
  .concat([...new Set(DATA.groups.map(g => g.solution))].filter(s => !ORDER.includes(s)));

const workloadMap = new Map();
const seriesMap = new Map();
DATA.groups.forEach(g => {
  const k = workloadKey(g);
  if (!workloadMap.has(k)) {
    workloadMap.set(k, {
      key: k, seriesKey: seriesKey(g), workload: g.workload, objects: g.objects,
      clients: g.clients, tickRate: g.tickRate, rttMs: g.rttMs, lossPercent: g.lossPercent
    });
  }
  const sk = seriesKey(g);
  if (!seriesMap.has(sk)) {
    seriesMap.set(sk, {
      key: sk, workload: g.workload, objects: g.objects, tickRate: g.tickRate,
      rttMs: g.rttMs, clientCounts: []
    });
  }
  const ser = seriesMap.get(sk);
  if (!ser.clientCounts.includes(g.clients)) ser.clientCounts.push(g.clients);
});
seriesMap.forEach(ser => ser.clientCounts.sort((a, b) => a - b));
const seriesList = [...seriesMap.values()].sort((a, b) =>
  a.workload.localeCompare(b.workload) || a.objects - b.objects || a.tickRate - b.tickRate
);
const allClientCounts = [...new Set(DATA.groups.map(g => g.clients))].sort((a, b) => a - b);

const defaultSeries = seriesList[seriesList.length - 1];
const defaultClients = defaultSeries ? defaultSeries.clientCounts[0] : (allClientCounts[0] || 8);

let state = {
  series: defaultSeries?.key || "",
  clients: defaultClients,
  role: "client",
  metric: "cpu",
  normalize: false,
  logscale: false
};
const charts = new Map();

function activeWorkload() {
  const ser = seriesMap.get(state.series);
  if (!ser) return null;
  const c = ser.clientCounts.includes(state.clients) ? state.clients : ser.clientCounts[0];
  const rtt = ser.rttMs == null ? "direct" : String(ser.rttMs);
  return workloadMap.get(`${ser.workload}|${ser.objects}|${c}|${ser.tickRate}|${rtt}`) || null;
}

function rowFor(sol, wKey, role) {
  return DATA.groups.find(g => g.solution === sol && workloadKey(g) === wKey && g.role === role) || null;
}

function isRowOverloaded(r) {
  if (!r) return false;
  if (r.arenaTicksPerSecond != null && r.arenaTicksPerSecond < r.tickRate * 0.95) return true;
  if (r.p95FrameMs != null && r.p95FrameMs > 25) return true;
  return false;
}

function isCaseOverloaded(r) {
  if (!r) return false;
  if (isRowOverloaded(r)) return true;
  const otherRole = r.role === "client" ? "server" : "client";
  return isRowOverloaded(rowFor(r.solution, workloadKey(r), otherRole));
}

function bestValue(rows, getter, minSpread = 0) {
  const vals = rows.filter(r => r && !isCaseOverloaded(r)).map(getter).filter(v => v != null && Number.isFinite(v));
  if (vals.length < 2) return null;
  const min = Math.min(...vals);
  const max = Math.max(...vals);
  if (max - min <= Math.max(1e-9, Math.abs(min) * 0.005, minSpread)) return null;
  return min;
}
function isBest(val, best, r, absTol = 0) {
  if (val == null || best == null || isCaseOverloaded(r)) return false;
  return val <= Math.max(best * 1.01 + 1e-9, best + absTol);
}

function buildHeader() {
  const m = DATA.meta || {};
  const chips = [];
  if (m.unityVersion) chips.push(`Unity <b>${m.unityVersion}</b>${m.scriptingBackend ? " (" + m.scriptingBackend + ")" : ""}`);
  if (m.cpuModel) chips.push(`Server CPU <b>${m.cpuModel}</b>`);
  if (seriesList.length) {
    const s0 = seriesList[0];
    const cSpan = allClientCounts.length > 1
      ? `${allClientCounts[0]}\u2013${allClientCounts[allClientCounts.length - 1]} clients`
      : `${allClientCounts[0]} clients`;
    chips.push(`Session <b>${cSpan} \u00b7 ${s0.tickRate} Hz${s0.rttMs != null ? " \u00b7 " + s0.rttMs + " ms RTT" : ""}</b>`);
  }
  if (m.repeats) chips.push(`Repeats <b>${m.repeats}</b>`);
  chips.push(`Validated <b>${DATA.validatedCases} / ${DATA.totalCases}</b>`);
  if (DATA.rendered) chips.push(`Updated <b>${DATA.rendered}</b>`);
  document.getElementById("meta").innerHTML = chips.map(c => `<span class="chip">${c}</span>`).join("");

  const v = DATA.versions || {};
  document.getElementById("versions").innerHTML = solutions.map(s => {
    const ver = v[s] ? `<b>${v[s]}</b>` : "";
    return `<span class="chip"><span class="sw" style="background:${colorOf(s)}"></span>${nameOf(s)}${ver ? " " + ver : ""}</span>`;
  }).join("");

  const footer = [];
  if (DATA.runUrl) footer.push(`<a href="${DATA.runUrl}">GitHub Actions run</a>`);
  footer.push(`<a href="latest.json">Summary JSON</a>`);
  footer.push(`<a href="latest.md">Markdown report</a>`);
  footer.push(`<a href="https://github.com/PurrNet/unity-netcode-benchmark/blob/master/prediction/README.md">Suite methodology</a>`);
  footer.push(`<a href="../">Back to Replication report</a>`);
  document.getElementById("footer").innerHTML = footer.join(" \u00b7 ");
}

function buildControls() {
  document.querySelectorAll(".workloads").forEach(el => {
    el.innerHTML = seriesList.map(s =>
      `<button type="button" data-s="${s.key}" aria-pressed="${s.key === state.series}">${workloadLabel(s)}</button>`
    ).join("");
    el.addEventListener("click", e => {
      const btn = e.target.closest("button[data-s]");
      if (!btn) return;
      state.series = btn.dataset.s;
      const ser = seriesMap.get(state.series);
      if (ser && !ser.clientCounts.includes(state.clients)) state.clients = ser.clientCounts[0];
      refresh();
    });
  });

  const cRow = document.getElementById("clients-row");
  cRow.hidden = allClientCounts.length <= 1;
  document.querySelectorAll(".clients").forEach(el => {
    el.innerHTML = allClientCounts.map(c =>
      `<button type="button" data-c="${c}" aria-pressed="${c === state.clients}">${c} clients</button>`
    ).join("");
    el.addEventListener("click", e => {
      const btn = e.target.closest("button[data-c]");
      if (!btn) return;
      state.clients = Number(btn.dataset.c);
      refresh();
    });
  });

  document.querySelectorAll(".roles").forEach(el => {
    el.innerHTML = ROLES.map(r =>
      `<button type="button" data-r="${r.id}" aria-pressed="${r.id === state.role}">${r.label}</button>`
    ).join("");
    el.addEventListener("click", e => {
      const btn = e.target.closest("button[data-r]");
      if (!btn) return;
      state.role = btn.dataset.r;
      refresh();
    });
  });

  const mEl = document.getElementById("metrics");
  mEl.innerHTML = METRICS.map(m =>
    `<button type="button" data-m="${m.id}" aria-pressed="${m.id === state.metric}">${m.label}</button>`
  ).join("");
  mEl.addEventListener("click", e => {
    const btn = e.target.closest("button[data-m]");
    if (!btn) return;
    state.metric = btn.dataset.m;
    refresh();
  });

  const norm = document.getElementById("normalize");
  const log = document.getElementById("logscale");
  norm.addEventListener("click", () => { state.normalize = !state.normalize; refresh(); });
  log.addEventListener("click", () => { state.logscale = !state.logscale; refresh(); });
}

function buildWinners() {
  const w = activeWorkload();
  const wKey = w ? w.key : "";
  const cols = [
    { label: "Lowest CPU %", get: r => r.cpuPercent, fmt: fmtCpu },
    { label: "Lowest Download", get: r => r.downloadBytesPerSecond != null ? r.downloadBytesPerSecond / 1024 : null, fmt: fmtRate },
    { label: "Lowest Upload", get: r => r.uploadBytesPerSecond != null ? r.uploadBytesPerSecond / 1024 : null, fmt: fmtRate },
    { label: "Lowest GC Alloc", get: r => r.gcBytesPerSecond != null ? r.gcBytesPerSecond / 1024 : null, fmt: fmtRate },
    { label: "Lowest Heap", get: r => r.managedHeapBytes, fmt: fmtMem }
  ];
  const hasResp = solutions.some(s => {
    const r = rowFor(s, wKey, "client");
    return r && (r.inputToScreenP50Ms != null || r.remoteUpdateGapAvgMs != null);
  });
  if (hasResp) {
    cols.push(
      { label: "Input \u2192 Screen", get: r => r.inputToScreenP50Ms, fmt: v => v.toFixed(1) + " ms" },
      { label: "Auth Update Gap", get: r => r.remoteUpdateGapAvgMs, fmt: (v, r) => `${v.toFixed(1)} ms${r.remoteUpdateHz != null ? " (" + Math.round(r.remoteUpdateHz) + " Hz)" : ""}` }
    );
  }
  let html = "<thead><tr><th>Role</th>" + cols.map(c => `<th>${c.label}</th>`).join("") + "</tr></thead><tbody>";
  ROLES.forEach(role => {
    const rows = solutions.map(s => rowFor(s, wKey, role.id)).filter(Boolean);
    html += `<tr><td class="name">${role.label}</td>`;
    cols.forEach(col => {
      const valid = rows.filter(r => !isCaseOverloaded(r) && col.get(r) != null);
      if (!valid.length) { html += `<td class="na">\u2014</td>`; return; }
      valid.sort((a, b) => col.get(a) - col.get(b));
      const win = valid[0];
      html += `<td class="who">${col.fmt(col.get(win), win)}<span class="sw" style="background:${colorOf(win.solution)}"></span>${nameOf(win.solution)}</td>`;
    });
    html += "</tr>";
  });
  html += "</tbody>";
  document.getElementById("winners").innerHTML = html;
  document.getElementById("winners-hint").textContent = w ? `${workloadLabel(w)} (${workloadSub(w)}). Lowest healthy median across repeats.` : "";
}

function buildScorecard() {
  const w = activeWorkload();
  const wKey = w ? w.key : "";
  const isClient = state.role === "client";
  const rows = solutions.map(s => ({ sol: s, r: rowFor(s, wKey, state.role) }));
  const present = rows.map(x => x.r).filter(Boolean);

  const bCpu = bestValue(present, r => r.cpuPercent);
  const bDown = bestValue(present, r => r.downloadBytesPerSecond);
  const bUp = bestValue(present, r => r.uploadBytesPerSecond);
  const bGc = bestValue(present, r => r.gcBytesPerSecond);
  const bHeap = bestValue(present, r => r.managedHeapBytes);
  const bRss = bestValue(present, r => r.peakRssBytes);
  const bInScr = bestValue(present, r => r.inputToScreenP50Ms, 2.0);
  const bAuthGap = bestValue(present, r => r.remoteUpdateGapAvgMs, 2.0);
  const hasResp = isClient && present.some(r => r.inputToScreenP50Ms != null || r.remoteUpdateGapAvgMs != null);

  const headers = isClient
    ? (hasResp
      ? ["Solution", "CPU %", "Frame p95", "Down", "Up", "GC alloc/s", "Heap", "Peak RSS", "Input \u2192 screen", "Auth update", "Replays / fwd"]
      : ["Solution", "CPU %", "Frame p95", "Down", "Up", "GC alloc/s", "Heap", "Peak RSS", "Replays / fwd", "Input delay"])
    : ["Solution", "CPU %", "Frame p95", "Up", "Down", "GC alloc/s", "Heap", "Peak RSS", "Machine %"];

  let html = "<thead><tr>" + headers.map(h => `<th>${h}</th>`).join("") + "</tr></thead><tbody>";
  let anyOverload = false;
  rows.forEach(({ sol, r }) => {
    if (!r) {
      const reason = sol === "quantum" && !isClient ? "input-relay (no game server)" : "n/a";
      html += `<tr><td class="name"><span class="sw" style="background:${colorOf(sol)}"></span>${nameOf(sol)}</td>`
        + `<td class="na" colspan="${headers.length - 1}" style="text-align:left">${reason}</td></tr>`;
      return;
    }
    const over = isCaseOverloaded(r);
    if (over) anyOverload = true;
    const cell = (val, text, best, absTol = 0) => {
      if (val == null) return `<td class="na">n/a</td>`;
      return `<td class="${isBest(val, best, r, absTol) ? "best" : ""}">${text}</td>`;
    };
    const gcPrefix = r.gcEstimated ? "~" : "";
    const frameText = r.p95FrameMs != null ? r.p95FrameMs.toFixed(2) + " ms" : "n/a";
    const delayText = r.endDelayTicks != null ? `${r.endDelayTicks.toFixed(1)} ticks (${Math.round(r.endDelayTicks * 1000 / r.tickRate)} ms)` : "n/a";
    html += `<tr class="${over ? "overloaded" : ""}">`;
    html += `<td class="name"><span class="sw" style="background:${colorOf(sol)}"></span>${nameOf(sol)}</td>`;
    html += cell(r.cpuPercent, fmtCpu(r.cpuPercent), bCpu);
    html += `<td>${frameText}</td>`;
    if (isClient) {
      html += cell(r.downloadBytesPerSecond, r.downloadBytesPerSecond != null ? fmtRate(r.downloadBytesPerSecond / 1024) : "", bDown);
      html += cell(r.uploadBytesPerSecond, r.uploadBytesPerSecond != null ? fmtRate(r.uploadBytesPerSecond / 1024) : "", bUp);
    } else {
      html += cell(r.uploadBytesPerSecond, r.uploadBytesPerSecond != null ? fmtRate(r.uploadBytesPerSecond / 1024) : "", bUp);
      html += cell(r.downloadBytesPerSecond, r.downloadBytesPerSecond != null ? fmtRate(r.downloadBytesPerSecond / 1024) : "", bDown);
    }
    html += cell(r.gcBytesPerSecond, r.gcBytesPerSecond != null ? gcPrefix + fmtRate(r.gcBytesPerSecond / 1024) : "", bGc);
    html += cell(r.managedHeapBytes, r.managedHeapBytes != null ? fmtMem(r.managedHeapBytes) : "", bHeap);
    html += cell(r.peakRssBytes, r.peakRssBytes != null ? fmtRss(r.peakRssBytes) : "", bRss);
    if (isClient) {
      if (hasResp) {
        const inText = r.inputToScreenP50Ms != null
          ? `${r.inputToScreenP50Ms.toFixed(1)} ms${r.inputToScreenP95Ms != null ? `<span class="sub">p95 ${r.inputToScreenP95Ms.toFixed(1)}</span>` : ""}`
          : "";
        const authText = r.remoteUpdateGapAvgMs != null
          ? `${r.remoteUpdateGapAvgMs.toFixed(1)} ms${r.remoteUpdateHz != null ? `<span class="sub">${Math.round(r.remoteUpdateHz)} Hz</span>` : ""}`
          : "";
        html += cell(r.inputToScreenP50Ms, inText, bInScr, 1.5);
        html += cell(r.remoteUpdateGapAvgMs, authText, bAuthGap, 2.0);
        html += `<td class="${r.replaysPerForward == null ? "na" : ""}">${r.replaysPerForward != null ? r.replaysPerForward.toFixed(2) + "x" : "n/a"}</td>`;
      } else {
        html += `<td class="${r.replaysPerForward == null ? "na" : ""}">${r.replaysPerForward != null ? r.replaysPerForward.toFixed(2) + "x" : "n/a"}</td>`;
        html += `<td class="${r.endDelayTicks == null ? "na" : ""}">${delayText}</td>`;
      }
    } else {
      html += `<td class="${r.machinePercent == null ? "na" : ""}">${r.machinePercent != null ? r.machinePercent.toFixed(2) + "%" : "n/a"}</td>`;
    }
    html += "</tr>";
  });
  html += "</tbody>";
  document.getElementById("scorecard").innerHTML = html;
  document.getElementById("score-hint").textContent = w
    ? `${isClient ? "Client" : "Server"} medians for ${workloadLabel(w)} (${workloadSub(w)}). Estimated GC allocation is marked with ~.`
    : "";
  const overEl = document.getElementById("score-overload");
  overEl.hidden = !anyOverload;
  overEl.textContent = "Amber rows belong to a case where the client or server fell behind the target tick rate or 60 fps frame budget and are excluded from best highlights.";
}

function buildCharts() {
  const grid = document.getElementById("charts");
  grid.innerHTML = "";
  charts.forEach(c => c.destroy());
  charts.clear();

  const metric = METRICS.find(m => m.id === state.metric);
  const anyMulti = seriesList.some(s => s.clientCounts.length > 1);
  document.getElementById("metric-hint").textContent = metric.hint;
  document.getElementById("charts-hint").textContent = anyMulti
    ? `\u00b7 ${state.role === "client" ? "client" : "server"} scaling over client count \u00b7 click a card to inspect`
    : `\u00b7 ${state.role === "client" ? "client" : "server"} \u00b7 click a card to inspect full breakdown`;

  const legendEl = document.getElementById("chart-legend");
  legendEl.hidden = !anyMulti;
  if (anyMulti) {
    legendEl.innerHTML = solutions.map(s =>
      `<span><span class="sw" style="background:${colorOf(s)}"></span>${nameOf(s)}</span>`
    ).join("");
  }

  seriesList.forEach(ser => {
    const card = document.createElement("button");
    card.type = "button";
    card.className = "card";
    card.setAttribute("aria-pressed", String(ser.key === state.series));
    card.innerHTML = `<h3><span>${workloadLabel(ser)}</span><small>${seriesSub(ser)}</small></h3><div class="cv"><canvas></canvas></div>`;
    card.addEventListener("click", () => {
      state.series = ser.key;
      if (!ser.clientCounts.includes(state.clients)) state.clients = ser.clientCounts[0];
      refresh();
    });
    grid.appendChild(card);

    const ctx = card.querySelector("canvas").getContext("2d");
    const gridColor = css("--grid");
    const tickColor = css("--muted");
    const rtt = ser.rttMs == null ? "direct" : String(ser.rttMs);

    if (ser.clientCounts.length > 1) {
      const datasets = [];
      solutions.forEach(s => {
        const pts = ser.clientCounts.map(c => {
          const wk = `${ser.workload}|${ser.objects}|${c}|${ser.tickRate}|${rtt}`;
          const r = rowFor(s, wk, state.role);
          const raw = r ? metric.get(r) : null;
          if (raw == null) return null;
          if (state.normalize) {
            const fw = rowFor("framework", wk, state.role);
            const baseVal = fw ? metric.get(fw) : null;
            if (baseVal == null || baseVal <= 0) return null;
            const v = raw / baseVal;
            return state.logscale && v <= 0 ? null : v;
          }
          return state.logscale && raw <= 0 ? null : raw;
        });
        if (!pts.some(v => v != null)) return;
        const col = colorOf(s);
        datasets.push({
          label: nameOf(s),
          data: pts,
          borderColor: col,
          backgroundColor: col,
          borderWidth: 2.2,
          tension: 0.12,
          pointRadius: 4,
          pointHoverRadius: 6,
          spanGaps: false
        });
      });
      const chart = new Chart(ctx, {
        type: "line",
        data: { labels: ser.clientCounts.map(c => `${c}c`), datasets },
        options: {
          responsive: true,
          maintainAspectRatio: false,
          animation: false,
          interaction: { mode: "index", intersect: false },
          plugins: {
            legend: { display: false },
            tooltip: {
              callbacks: {
                title: items => items.length ? `${ser.clientCounts[items[0].dataIndex]} clients` : "",
                label: ctx => {
                  const v = ctx.parsed.y;
                  if (v == null) return null;
                  return `${ctx.dataset.label}: ${state.normalize ? v.toFixed(2) + "x Framework" : metric.fmt(v)}`;
                }
              }
            }
          },
          scales: {
            x: {
              grid: { color: gridColor },
              ticks: { color: tickColor, font: { family: "JetBrains Mono, monospace", size: 11 } }
            },
            y: {
              type: state.logscale ? "logarithmic" : "linear",
              beginAtZero: !state.logscale,
              grid: { color: gridColor },
              ticks: {
                color: tickColor,
                font: { family: "JetBrains Mono, monospace", size: 11 },
                callback: v => state.normalize ? v + "x" : (metric.unit === "%" ? v + "%" : v)
              }
            }
          }
        }
      });
      charts.set(ser.key, chart);
    } else {
      const wk = `${ser.workload}|${ser.objects}|${ser.clientCounts[0]}|${ser.tickRate}|${rtt}`;
      const fwRow = rowFor("framework", wk, state.role);
      const baseVal = fwRow ? metric.get(fwRow) : null;
      const labels = [];
      const values = [];
      const colors = [];
      solutions.forEach(s => {
        const r = rowFor(s, wk, state.role);
        const raw = r ? metric.get(r) : null;
        if (raw == null) return;
        let v = raw;
        if (state.normalize && baseVal != null && baseVal > 0) v = raw / baseVal;
        if (state.logscale && v <= 0) return;
        labels.push(nameOf(s));
        values.push(v);
        colors.push(colorOf(s));
      });
      const chart = new Chart(ctx, {
        type: "bar",
        data: {
          labels,
          datasets: [{ data: values, backgroundColor: colors, borderRadius: 4, maxBarThickness: 26 }]
        },
        options: {
          indexAxis: "y",
          responsive: true,
          maintainAspectRatio: false,
          animation: false,
          plugins: {
            legend: { display: false },
            tooltip: {
              callbacks: {
                label: ctx => {
                  const v = ctx.parsed.x;
                  return state.normalize ? `${v.toFixed(2)}x Framework` : metric.fmt(v);
                }
              }
            }
          },
          scales: {
            x: {
              type: state.logscale ? "logarithmic" : "linear",
              beginAtZero: !state.logscale,
              grid: { color: gridColor },
              ticks: {
                color: tickColor,
                font: { family: "JetBrains Mono, monospace", size: 11 },
                callback: v => state.normalize ? v + "x" : (metric.unit === "%" ? v + "%" : v)
              }
            },
            y: {
              grid: { display: false },
              ticks: { color: css("--ink-2"), font: { family: "Instrument Sans, sans-serif", size: 12 } }
            }
          }
        }
      });
      charts.set(ser.key, chart);
    }
  });
}

function buildDetail() {
  const w = activeWorkload();
  const wKey = w ? w.key : "";
  document.getElementById("detail-title").textContent = w ? `${workloadLabel(w)} \u2014 full breakdown` : "Full breakdown";
  document.getElementById("detail-hint").textContent = w
    ? `All client and server rows for ${workloadLabel(w)} (${workloadSub(w)}).`
    : "";

  const rows = [];
  solutions.forEach(s => {
    ["client", "server"].forEach(role => {
      const r = rowFor(s, wKey, role);
      if (r) rows.push(r);
    });
  });

  const headers = ["Solution", "Role", "N", "CPU %", "Mach %", "p95", "Heap", "RSS", "GC/s", "Up", "Down", "In\u2192Scr", "Auth Gap", "Auth Hz", "Replays", "Lead", "Delay", "Ticks/s"];
  let html = "<thead><tr>" + headers.map(h => `<th>${h}</th>`).join("") + "</tr></thead><tbody>";
  rows.forEach(r => {
    const gcPrefix = r.gcEstimated ? "~" : "";
    html += `<tr class="${isRowOverloaded(r) ? "overloaded" : ""}">`
      + `<td class="name"><span class="sw" style="background:${colorOf(r.solution)}"></span>${nameOf(r.solution)}</td>`
      + `<td>${r.role}</td>`
      + `<td>${r.repeats}</td>`
      + `<td>${r.cpuPercent != null ? fmtCpu(r.cpuPercent) : "n/a"}</td>`
      + `<td>${r.machinePercent != null ? r.machinePercent.toFixed(2) + "%" : "n/a"}</td>`
      + `<td>${r.p95FrameMs != null ? r.p95FrameMs.toFixed(2) + " ms" : "n/a"}</td>`
      + `<td>${r.managedHeapBytes != null ? fmtMem(r.managedHeapBytes) : "n/a"}</td>`
      + `<td>${r.peakRssBytes != null ? fmtRss(r.peakRssBytes) : "n/a"}</td>`
      + `<td>${r.gcBytesPerSecond != null ? gcPrefix + fmtRate(r.gcBytesPerSecond / 1024) : "n/a"}</td>`
      + `<td class="${r.uploadBytesPerSecond == null ? "na" : ""}">${r.uploadBytesPerSecond != null ? fmtRate(r.uploadBytesPerSecond / 1024) : "n/a"}</td>`
      + `<td class="${r.downloadBytesPerSecond == null ? "na" : ""}">${r.downloadBytesPerSecond != null ? fmtRate(r.downloadBytesPerSecond / 1024) : "n/a"}</td>`
      + `<td class="${r.inputToScreenP50Ms == null ? "na" : ""}">${r.inputToScreenP50Ms != null ? r.inputToScreenP50Ms.toFixed(1) + " ms" : "n/a"}</td>`
      + `<td class="${r.remoteUpdateGapAvgMs == null ? "na" : ""}">${r.remoteUpdateGapAvgMs != null ? r.remoteUpdateGapAvgMs.toFixed(1) + " ms" : "n/a"}</td>`
      + `<td class="${r.remoteUpdateHz == null ? "na" : ""}">${r.remoteUpdateHz != null ? r.remoteUpdateHz.toFixed(1) + " Hz" : "n/a"}</td>`
      + `<td class="${r.replaysPerForward == null ? "na" : ""}">${r.replaysPerForward != null ? r.replaysPerForward.toFixed(2) + "x" : "n/a"}</td>`
      + `<td class="${r.unconfirmedTicks == null ? "na" : ""}">${r.unconfirmedTicks != null ? r.unconfirmedTicks.toFixed(2) : "n/a"}</td>`
      + `<td class="${r.endDelayTicks == null ? "na" : ""}">${r.endDelayTicks != null ? r.endDelayTicks.toFixed(1) + " ticks" : "n/a"}</td>`
      + `<td>${r.arenaTicksPerSecond != null ? r.arenaTicksPerSecond.toFixed(2) : "n/a"}</td>`
      + `</tr>`;
  });
  html += "</tbody>";
  document.getElementById("detail").innerHTML = html;
}

function buildSemanticsAndNotes() {
  const sem = document.getElementById("semantics");
  sem.innerHTML = solutions.map(s => {
    const r = DATA.groups.find(g => g.solution === s);
    if (!r) return "";
    return `<li><span class="sw" style="background:${colorOf(s)}"></span><strong>${nameOf(s)}</strong>: ${r.predictionScope}. Replay classification: <code>${r.replayDefinition}</code>.</li>`;
  }).join("");

  const m = DATA.meta || {};
  const parts = [];
  if (m.execution) parts.push(m.execution + ".");
  if (m.distances) parts.push(m.distances);
  parts.push("Validation runs after timing and requires every client's final state hash to match server authority.");
  document.getElementById("run-notes").textContent = parts.join(" ");

  const warns = [];
  (DATA.failures || []).forEach(f => {
    warns.push(`${f.case.solution} (${f.case.clients} clients, ${f.case.objects} objects): ${f.error}`);
  });
  if (m.distanceNote) warns.push(m.distanceNote);
  const ul = document.getElementById("warnings");
  ul.innerHTML = warns.map(t => `<li>${t}</li>`).join("");
  ul.hidden = warns.length === 0;
}

function refresh() {
  const ser = seriesMap.get(state.series);
  if (ser && !ser.clientCounts.includes(state.clients)) state.clients = ser.clientCounts[0];
  document.querySelectorAll(".workloads button[data-s]").forEach(b => b.setAttribute("aria-pressed", String(b.dataset.s === state.series)));
  document.querySelectorAll(".clients button[data-c]").forEach(b => {
    const c = Number(b.dataset.c);
    b.hidden = ser ? !ser.clientCounts.includes(c) : false;
    b.setAttribute("aria-pressed", String(c === state.clients));
  });
  document.querySelectorAll(".roles button[data-r]").forEach(b => b.setAttribute("aria-pressed", String(b.dataset.r === state.role)));
  document.querySelectorAll("#metrics button[data-m]").forEach(b => b.setAttribute("aria-pressed", String(b.dataset.m === state.metric)));
  document.getElementById("normalize").setAttribute("aria-pressed", String(state.normalize));
  document.getElementById("logscale").setAttribute("aria-pressed", String(state.logscale));
  buildWinners();
  buildScorecard();
  buildCharts();
  buildDetail();
}

buildHeader();
buildControls();
buildSemanticsAndNotes();
refresh();

const rethemes = () => buildCharts();
window.matchMedia("(prefers-color-scheme: dark)").addEventListener("change", rethemes);
new MutationObserver(rethemes).observe(document.documentElement, { attributes: true, attributeFilter: ["data-theme"] });
</script>
</body>
</html>
"""


def extract_summary(src: dict, run_url: str, rendered: str, exclude: set[str]) -> dict:
    """Build a compact publishable JSON summary from prediction-report.py output (or an existing summary)."""
    groups = [g for g in src.get("groups", []) if g.get("solution") not in exclude]
    failures = [f for f in src.get("failures", []) if f.get("case", {}).get("solution") not in exclude]
    raw = src.get("raw")

    if raw is None and "meta" in src:
        summary = dict(src)
        summary["groups"] = groups
        summary["failures"] = failures
        if "versions" in summary:
            summary["versions"] = {k: v for k, v in summary["versions"].items() if k not in exclude}
        if exclude and src.get("groups"):
            kept_cases = sum(g.get("repeats", 1) for g in groups if g.get("role") == "client")
            summary["validatedCases"] = kept_cases
            summary["totalCases"] = kept_cases + len(failures)
        if run_url:
            summary["runUrl"] = run_url
        if rendered:
            summary["rendered"] = rendered
        return summary

    raw = [r for r in (raw or []) if r.get("case", {}).get("solution") not in exclude]
    meta = {}
    versions = {}

    if raw:
        execs = sorted({r["manifest"].get("execution") for r in raw if r.get("manifest", {}).get("execution")})
        if execs:
            meta["execution"] = "; ".join(execs)

        parts = [p for r in raw for p in r.get("distances", [])]
        if parts:
            apart = [p["apartMs"] for p in parts]
            total = [p["apartMs"] + p["addedMs"] for p in parts]
            cloud = [p["apartMs"] for p in parts if p.get("cloud") and not p.get("direct")]
            text = (
                f"Client machines were {min(apart):.0f} to {max(apart):.0f} ms from their match, "
                f"with harness link delay bringing total RTT to {min(total):.0f}-{max(total):.0f} ms."
            )
            if cloud:
                text += f" Photon Cloud regions were {min(cloud):.0f} to {max(cloud):.0f} ms away."
            meta["distances"] = text
            far = sum(1 for p in parts if p["apartMs"] > p["askedMs"] + 1)
            if far:
                meta["distanceNote"] = f"{far} of {len(parts)} machine shares had natural RTT above the target {parts[0]['askedMs']:.0f} ms."

        for r in raw:
            sol = r["case"]["solution"]
            peer = r["reports"].get("server") or r["reports"].get("client-1") or next(iter(r["reports"].values()))
            if "unityVersion" not in meta and peer.get("unityVersion"):
                meta["unityVersion"] = peer["unityVersion"]
            if "scriptingBackend" not in meta and peer.get("scriptingBackend"):
                meta["scriptingBackend"] = peer["scriptingBackend"]
            models = r.get("manifest", {}).get("machine", {}).get("hostSnapshot", {}).get("cpuModels") or []
            if "cpuModel" not in meta and models:
                meta["cpuModel"] = models[0]
            if sol not in versions and peer.get("provenanceJson"):
                try:
                    prov = json.loads(peer["provenanceJson"])
                except ValueError:
                    prov = {}
                if prov.get("frameworkRelease"):
                    versions[sol] = prov["frameworkRelease"]
                elif prov.get("predictionCommit"):
                    versions[sol] = prov["predictionCommit"][:7]

    if groups:
        meta["repeats"] = max(g.get("repeats", 1) for g in groups)

    return {
        "schemaVersion": src.get("schemaVersion", 1),
        "suite": "prediction",
        "complete": bool(src.get("complete")),
        "validatedCases": len(raw) if raw else src.get("validatedCases", len(groups)),
        "totalCases": (len(raw) + len(failures)) if raw else src.get("totalCases", len(groups) + len(failures)),
        "runUrl": run_url or src.get("runUrl", ""),
        "rendered": rendered or datetime.now(timezone.utc).strftime("%Y-%m-%d %H:%M UTC"),
        "meta": meta,
        "versions": versions,
        "groups": groups,
        "failures": failures,
    }


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("source", type=Path, help="prediction-report latest.json")
    ap.add_argument("out", type=Path, help="output HTML path (e.g. docs/prediction/index.html)")
    ap.add_argument("--json-out", type=Path, help="optional compact latest.json output path")
    ap.add_argument("--run-url", default="")
    ap.add_argument("--title", default="Prediction & CSP Benchmark Report")
    ap.add_argument("--rendered", default="")
    ap.add_argument("--exclude", default="framework-search", help="comma-separated solution IDs to omit from the public overview")
    args = ap.parse_args()

    exclude = {s.strip() for s in args.exclude.split(",") if s.strip()}
    src = json.loads(args.source.read_text(encoding="utf-8"))
    rendered = args.rendered or datetime.now(timezone.utc).strftime("%Y-%m-%d %H:%M UTC")
    summary = extract_summary(src, args.run_url, rendered, exclude)

    if args.json_out:
        args.json_out.parent.mkdir(parents=True, exist_ok=True)
        args.json_out.write_text(json.dumps(summary, indent=2) + "\n", encoding="utf-8")

    data_js = json.dumps(summary, separators=(",", ":")).replace("</", "<\\/")
    html_out = TEMPLATE.replace("__TITLE__", args.title).replace("__DATA__", data_js)
    args.out.parent.mkdir(parents=True, exist_ok=True)
    args.out.write_text(html_out, encoding="utf-8")
    print(f"Prediction report written to {args.out} ({len(summary['groups'])} groups, {len(html_out) // 1024} KB)")
    return 0


if __name__ == "__main__":
    sys.exit(main())
