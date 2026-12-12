_Last run 2026-12-12: PurrNet 1.26.2-beta.11 · FishNet 4.7.3 · Mirror 96.0.1 · NGO 2.13.2 · Fusion 2.1.2 Stable 2279 · Unity 6000.5.4f1 · 100 objects per test · 10 s windows · sessions 10c @ 20 Hz / 100c @ 20 Hz / 100c @ 30 Hz × 2000 objects / 100c @ 60 Hz._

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
| Spawn / despawn | Fusion | FishNet | PurrNet |

**State replication** (100 connections @ 20 Hz · MoveY, MoveWander, SyncVars)

| Netcode | Status | Bandwidth | Server CPU | GC alloc | Collections | Frame p99 |
|---|---:|---:|---:|---:|---:|---:|
| PurrNet | Completed | **1.44 MB/s** | **5.3%** | **6.9 KB/s** | **0** | **16.7 ms** |
| FishNet | Completed | 2.52 MB/s | 6.9% | 700 KB/s | 29 | 17.6 ms |
| Mirror | Completed | 4.12 MB/s | 11.4% | 3.06 MB/s | 23 | **16.7 ms** |
| NGO | Overloaded (3/3) | 4.98 MB/s | 71.0% | 0.5 KB/s | 0 | 46.4 ms |
| Fusion | Completed | 3.51 MB/s | 18.8% | 1020 KB/s | 15 | **16.7 ms** |

**Messaging** (100 connections @ 20 Hz · SendRPC, ClientInput)

| Netcode | Status | Bandwidth | Server CPU | GC alloc | Collections | Frame p99 |
|---|---:|---:|---:|---:|---:|---:|
| PurrNet | Completed | **693 KB/s** | **7.1%** | **171 KB/s** | **1** | **16.7 ms** |
| FishNet | Completed | 770 KB/s | 7.8% | 833 KB/s | 28 | 17.7 ms |
| Mirror | Completed | 1.63 MB/s | 11.1% | 3.51 MB/s | 19 | **16.7 ms** |
| NGO | Overloaded (1/2) | 1.55 MB/s | 37.8% | 47.3 KB/s | 1 | 40.7 ms |
| Fusion | Completed | 1.98 MB/s | 17.2% | 1.24 MB/s | 3 | **16.7 ms** |

**Spawn / despawn** (100 connections @ 20 Hz · SpawnChurn)

| Netcode | Status | Bandwidth | Server CPU | GC alloc | Collections | Frame p99 |
|---|---:|---:|---:|---:|---:|---:|
| PurrNet | Completed | 646 KB/s | 8.6% | **40.0 KB/s** | **0** | **16.7 ms** |
| FishNet | Completed | 643 KB/s | **8.2%** | 1.41 MB/s | 22 | 17.8 ms |
| Mirror | Completed | 788 KB/s | 8.8% | 4.26 MB/s | 11 | **16.7 ms** |
| NGO | Completed | 2.13 MB/s | 10.2% | 1.04 MB/s | 11 | **16.7 ms** |
| Fusion | Completed | **601 KB/s** | 12.7% | 573 KB/s | 1 | **16.7 ms** |

**What one more costs** (marginal server cost; 10 → 100 connections at 20 Hz; 20 → 60 Hz at 100 connections)

| Netcode | Bandwidth per conn | Server CPU per conn | Bandwidth per Hz | Server CPU per Hz |
|---|---:|---:|---:|---:|
| PurrNet | **10.7 KB/s** | **0.042 pts** | **53.7 KB/s** | **0.175 pts** |
| FishNet | 16.5 KB/s | 0.052 pts | 82.0 KB/s | 0.226 pts |
| Mirror | 28.0 KB/s | 0.088 pts | 123 KB/s | 0.309 pts |
| NGO | 33.1 KB/s | 0.499 pts | – | – |
| Fusion | 25.7 KB/s | 0.128 pts | 145 KB/s | 0.686 pts |

</details>

Categories are reported separately, with no combined ranking. Bandwidth, CPU and allocation: averages; collections: total; frame p99: maximum. Categories that did not complete have no averages. Completed means the test finished. Overloaded means it finished but the server could not hold the 60 fps budget in that many tests (frame p99 past 33 ms or a sixth of frames dropped); its numbers are shown but never marked best, since they describe a saturated server. Idle and Static remain baselines; scaling requires the full suite.
Full results: [interactive report](https://purrnet.github.io/unity-netcode-benchmark/) · [workflow run](https://github.com/PurrNet/unity-netcode-benchmark/actions/runs/48948869003) · [raw datapoints](latest.json).
