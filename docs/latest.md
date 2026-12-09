_Last run 2026-12-09: PurrNet 1.26.2-beta.8 · FishNet 4.7.3 · Mirror 96.0.1 · NGO 2.13.2 · Fusion 2.1.2 Stable 2279 · Unity 6000.5.4f1 · 100 objects per test · 10 s windows · sessions 10c @ 20 Hz / 100c @ 20 Hz / 100c @ 30 Hz × 2000 objects / 100c @ 60 Hz._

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
| Spawn / despawn | FishNet, Fusion | FishNet | PurrNet |

**State replication** (100 connections @ 20 Hz · MoveY, MoveWander, SyncVars)

| Netcode | Status | Bandwidth | Server CPU | GC alloc | Collections | Frame p99 |
|---|---:|---:|---:|---:|---:|---:|
| PurrNet | Completed | **1.50 MB/s** | **5.3%** | **10.5 KB/s** | **0** | **16.7 ms** |
| FishNet | Completed | 2.54 MB/s | 6.9% | 691 KB/s | 27 | 17.7 ms |
| Mirror | Completed | 4.12 MB/s | 11.4% | 3.17 MB/s | 23 | **16.7 ms** |
| NGO | Overloaded (3/3) | 4.90 MB/s | 71.9% | 0.5 KB/s | 0 | 46.8 ms |
| Fusion | Completed | 3.50 MB/s | 18.5% | 1.01 MB/s | 16 | **16.7 ms** |

**Messaging** (100 connections @ 20 Hz · SendRPC, ClientInput)

| Netcode | Status | Bandwidth | Server CPU | GC alloc | Collections | Frame p99 |
|---|---:|---:|---:|---:|---:|---:|
| PurrNet | Completed | **693 KB/s** | **7.3%** | **170 KB/s** | **1** | **16.7 ms** |
| FishNet | Completed | 770 KB/s | 8.0% | 850 KB/s | 28 | 17.8 ms |
| Mirror | Completed | 1.66 MB/s | 11.2% | 3.63 MB/s | 19 | **16.7 ms** |
| NGO | Overloaded (1/2) | 1.58 MB/s | 37.9% | 47.2 KB/s | 1 | 40.9 ms |
| Fusion | Completed | 2.04 MB/s | 17.3% | 1.00 MB/s | 3 | **16.7 ms** |

**Spawn / despawn** (100 connections @ 20 Hz · SpawnChurn)

| Netcode | Status | Bandwidth | Server CPU | GC alloc | Collections | Frame p99 |
|---|---:|---:|---:|---:|---:|---:|
| PurrNet | Completed | 707 KB/s | 8.6% | **44.0 KB/s** | **0** | **16.7 ms** |
| FishNet | Completed | **643 KB/s** | **8.3%** | 1.47 MB/s | 22 | 17.8 ms |
| Mirror | Completed | 790 KB/s | 8.9% | 4.27 MB/s | 11 | **16.7 ms** |
| NGO | Completed | 2.14 MB/s | 10.4% | 1.03 MB/s | 10 | **16.7 ms** |
| Fusion | Completed | **640 KB/s** | 14.4% | 1.10 MB/s | 1 | **16.7 ms** |

**What one more costs** (marginal server cost; 10 → 100 connections at 20 Hz; 20 → 60 Hz at 100 connections)

| Netcode | Bandwidth per conn | Server CPU per conn | Bandwidth per Hz | Server CPU per Hz |
|---|---:|---:|---:|---:|
| PurrNet | **11.2 KB/s** | **0.043 pts** | **53.9 KB/s** | **0.180 pts** |
| FishNet | 16.7 KB/s | 0.053 pts | 81.8 KB/s | 0.227 pts |
| Mirror | 28.2 KB/s | 0.088 pts | 124 KB/s | 0.316 pts |
| NGO | 32.7 KB/s | 0.505 pts | – | – |
| Fusion | 26.0 KB/s | 0.131 pts | 136 KB/s | 0.949 pts |

</details>

Categories are reported separately, with no combined ranking. Bandwidth, CPU and allocation: averages; collections: total; frame p99: maximum. Categories that did not complete have no averages. Completed means the test finished. Overloaded means it finished but the server could not hold the 60 fps budget in that many tests (frame p99 past 33 ms or a sixth of frames dropped); its numbers are shown but never marked best, since they describe a saturated server. Idle and Static remain baselines; scaling requires the full suite.
Full results: [interactive report](https://purrnet.github.io/unity-netcode-benchmark/) · [workflow run](https://github.com/PurrNet/unity-netcode-benchmark/actions/runs/48357670274) · [raw datapoints](latest.json).
