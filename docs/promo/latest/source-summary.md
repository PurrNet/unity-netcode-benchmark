_Last run 2026-12-19: PurrNet 1.27.0 · FishNet 4.7.3 · Mirror 96.0.1 · NGO 2.13.2 · Fusion 2.1.2 Stable 2279 · Unity 6000.5.4f1 · 100 objects per test · 10 s windows · sessions 10c @ 20 Hz / 100c @ 20 Hz / 100c @ 30 Hz × 2000 objects / 100c @ 60 Hz._

_Note: NGO at 100c @ 30 Hz × 2000 objects: resource limit exceeded (8 GiB memory); NGO at 100c @ 60 Hz: resource limit exceeded (8 GiB memory)._

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="latest-dark.svg">
  <img alt="At a glance, 100 connections @ 20 Hz; how it scales. Best value per column highlighted in green." src="latest-light.svg">
</picture>

<details><summary>Same tables as text</summary>

**Who's ahead, 100 connections @ 20 Hz** (best per category; no averaging across categories)

| Category | Bandwidth | Server CPU | GC alloc |
|---|---:|---:|---:|
| State replication | PurrNet | PurrNet | PurrNet |
| Messaging | PurrNet | PurrNet | PurrNet |
| Spawn / despawn | Fusion | NGO | PurrNet |

**State replication** (100 connections @ 20 Hz · MoveY, MoveWander, SyncVars)

| Netcode | Status | Bandwidth | Server CPU | GC alloc | Collections | Frame p99 |
|---|---:|---:|---:|---:|---:|---:|
| PurrNet | Completed | **1.45 MB/s** | **5.3%** | **6.4 KB/s** | **0** | **16.7 ms** |
| FishNet | Completed | 2.53 MB/s | 6.9% | 727 KB/s | 29 | 17.6 ms |
| Mirror | Completed | 4.10 MB/s | 11.3% | 3.13 MB/s | 23 | **16.7 ms** |
| NGO | Overloaded (3/3) | 4.79 MB/s | 71.1% | 0.5 KB/s | 0 | 41.8 ms |
| Fusion | Completed | 3.50 MB/s | 18.2% | 949 KB/s | 16 | **16.7 ms** |

**Messaging** (100 connections @ 20 Hz · SendRPC, ClientInput)

| Netcode | Status | Bandwidth | Server CPU | GC alloc | Collections | Frame p99 |
|---|---:|---:|---:|---:|---:|---:|
| PurrNet | Completed | **693 KB/s** | **7.2%** | **170 KB/s** | **1** | **16.7 ms** |
| FishNet | Completed | 769 KB/s | 7.8% | 829 KB/s | 28 | 17.7 ms |
| Mirror | Completed | 1.62 MB/s | 11.3% | 3.61 MB/s | 19 | **16.7 ms** |
| NGO | Overloaded (1/2) | 1.64 MB/s | 38.0% | 47.5 KB/s | 1 | 37.0 ms |
| Fusion | Completed | 1.98 MB/s | 13.0% | 949 KB/s | 3 | **16.7 ms** |

**Spawn / despawn** (100 connections @ 20 Hz · SpawnChurn)

| Netcode | Status | Bandwidth | Server CPU | GC alloc | Collections | Frame p99 |
|---|---:|---:|---:|---:|---:|---:|
| PurrNet | Completed | 645 KB/s | 8.5% | **42.0 KB/s** | **0** | **16.7 ms** |
| FishNet | Completed | 640 KB/s | 8.3% | 1.44 MB/s | 22 | 17.8 ms |
| Mirror | Completed | 788 KB/s | 9.0% | 4.29 MB/s | 11 | **16.7 ms** |
| NGO | Completed | 1.87 MB/s | **8.1%** | 1.03 MB/s | 10 | **16.7 ms** |
| Fusion | Completed | **580 KB/s** | 12.1% | 389 KB/s | 2 | **16.7 ms** |

**What one more costs** (marginal server cost; 10 → 100 connections at 20 Hz; 20 → 60 Hz at 100 connections)

| Netcode | Bandwidth per conn | Server CPU per conn | Bandwidth per Hz | Server CPU per Hz |
|---|---:|---:|---:|---:|
| PurrNet | **10.8 KB/s** | **0.042 pts** | **52.8 KB/s** | **0.176 pts** |
| FishNet | 16.6 KB/s | 0.052 pts | 81.8 KB/s | 0.230 pts |
| Mirror | 27.9 KB/s | 0.088 pts | 124 KB/s | 0.308 pts |
| NGO | 31.8 KB/s | 0.495 pts | – | – |
| Fusion | 25.6 KB/s | 0.112 pts | 137 KB/s | 0.685 pts |

</details>

Categories are reported separately, with no combined ranking. Bandwidth, CPU and allocation: averages; collections: total; frame p99: maximum. Categories that did not complete have no averages. Completed means the test finished. Overloaded means it finished but the server could not hold the 60 fps budget in that many tests (frame p99 past 33 ms or a sixth of frames dropped); its numbers are shown but never marked best, since they describe a saturated server. Idle and Static remain baselines; scaling requires the full suite.
Full results: [interactive report](https://purrnet.github.io/unity-netcode-benchmark/) · [workflow run](https://github.com/PurrNet/unity-netcode-benchmark/actions/runs/50490948318) · [raw datapoints](latest.json).
