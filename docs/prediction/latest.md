# Prediction benchmark

Separate from the replication benchmark; no physics or graphics. Workloads: **held-input-v3**, a 12-byte input and 32-byte integer state, where the last command goes on moving its object every tick; **arena-v1**, a top-down shooter by the same whole-number rules in every solution (prediction/Arena), where objects are its actors, a player's each and bots. Arena ticks/s is how fast its match ran: under the tick rate, the solution could not keep up.

Sequential cases; the server alone on one machine, the clients 4 to a machine on others. This is a diagnostic baseline, not a ranking. Fusion and Quantum use Photon Cloud; the others use loopback or, between machines, Tailscale. Quantum has no server that runs the game: the harness's server peer only watches its match, so it has no server rows. Cases with an RTT went through a link of the harness's own that delays, drops and counts each client's datagrams; `direct` ones had none. Quantum's client adds what Photon's own distance leaves of that round trip, and counts its own traffic; that delaying costs more processor time than its match, so its CPU is shown only without it. Traffic includes UDP and IPv4 headers.

The clients' machines were 82 to 230 ms from where their match was, there and back, and the harness added what that left of the round trip, so RTT is the whole of it: 170 to 230 ms. To Photon's servers it was 82 to 145 ms, which Quantum's matches run on and Fusion's go through where a client can't reach its server. **3 of 568 machine shares were further away than the round trip asked for.**

Client figures average peers within a run, then take the median across repeats. CPU is whole-process, all threads, as a percentage of one core. Frame time includes the 60 fps cap. RSS is the process-lifetime high-water mark. Machine is how much of all its processors the peer's machine used, the busiest one's for clients: near 100% the machine held its players back, and the figures are its limit and not the solution's. Estimated GC allocation is marked with `~`.

**Native replay counts have different definitions and prediction scopes.** They explain work within an adapter; they are not interchangeable amounts of service.

Input distribution is native: Fusion, Quantum and the Framework collect one 12-byte command per player per tick, shared by that player's pawns; PurrDiction/FishNet collect commands per owned pawn. Input record counts are not normalized. This workload does not compare independently controlled objects.

Detailed telemetry is optional: development players enable it by default; release players disable it. On, off and unrecorded legacy modes are never pooled.

Validated cases: 78 / 80.


## Full prediction

A client predicts and re-simulates every object, other players' included. The harness rejects a case whose remote objects were simulated less than owned ones.

| Solution | Clients | Hz | Objects | RTT ms | Loss % | Role | Details | Repeats | CPU % | Machine % | Frame p95 ms | Heap MiB | Peak RSS MiB | GC bytes/s | Calls/s | Native replay calls/s | Unconfirmed ticks | Up KiB/s | Down KiB/s | Arena ticks/s |
|---|---:|---:|---:|---:|---:|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| fishnet | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 15.83 | 21.99 | 16.67 | 9.01 | 135.14 | ~357156.34 | 306631.19 | 291262.19 | unavailable | 3.59 | 1000.81 | 60.03 |
| fishnet | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 9.24 | 2.77 | 16.67 | 9.22 | 135.73 | ~2024848.84 | 15361.91 | 0.00 | unavailable | 8006.45 | 28.69 | 60.01 |
| fishnet | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 72.72 | 94.68 | 62.84 | 43.50 | 182.32 | ~3092411.98 | 1168212.08 | 1106624.18 | unavailable | 3.44 | 4015.33 | 59.74 |
| fishnet | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 31.62 | 8.88 | 16.67 | 33.86 | 171.90 | ~53181844.96 | 61468.12 | 0.00 | unavailable | 32122.68 | 27.49 | 60.03 |
| fishnet | 16 | 60 | 256 | 170 | 0 | client | off | 2 | 15.30 | 23.53 | 16.67 | 9.40 | 135.27 | ~366223.47 | 313716.41 | 298339.71 | unavailable | 3.59 | 1002.27 | 60.07 |
| fishnet | 16 | 60 | 256 | 170 | 0 | server | off | 2 | 15.00 | 5.52 | 16.67 | 11.61 | 138.47 | ~2291977.14 | 15369.54 | 0.00 | unavailable | 16036.35 | 57.38 | 60.04 |
| fishnet | 16 | 60 | 1024 | 170 | 0 | client | off | 2 | 69.20 | 91.76 | 121.39 | 51.80 | 190.36 | ~4341269.45 | 1054214.40 | 992478.52 | unavailable | 3.40 | 3999.94 | 59.91 |
| fishnet | 16 | 60 | 1024 | 170 | 0 | server | off | 2 | 56.85 | 17.03 | 16.67 | 41.54 | 183.04 | ~238041933.57 | 61489.09 | 0.00 | unavailable | 63999.11 | 54.44 | 60.05 |
| fishnet | 32 | 60 | 256 | 170 | 0 | client | off | 2 | 14.68 | 22.89 | 16.67 | 9.42 | 135.45 | ~370798.14 | 304830.73 | 289461.54 | unavailable | 3.58 | 1006.57 | 60.04 |
| fishnet | 32 | 60 | 256 | 170 | 0 | server | off | 2 | 28.66 | 10.14 | 16.67 | 16.82 | 145.94 | ~64140140.09 | 15366.17 | 0.00 | unavailable | 32210.23 | 114.68 | 60.02 |
| fishnet | 32 | 60 | 1024 | 170 | 0 | client | off | 2 | 69.56 | 90.37 | 112.12 | 46.96 | 180.88 | ~2899145.09 | 1278720.71 | 1216920.78 | unavailable | 3.43 | 3057.04 | 60.52 |
| fishnet | 32 | 60 | 1024 | 170 | 0 | server | off | 2 | 116.14 | 28.78 | 17.38 | 60.64 | 248.49 | ~332629666.27 | 61460.24 | 0.00 | unavailable | 97825.16 | 109.67 | 60.02 |
| fishnet | 64 | 60 | 256 | 170 | 0 | client | off | 2 | 13.75 | 22.77 | 16.67 | 9.92 | 135.84 | ~367972.15 | 308449.26 | 293087.04 | unavailable | 3.57 | 1002.27 | 60.03 |
| fishnet | 64 | 60 | 256 | 170 | 0 | server | off | 2 | 58.08 | 19.94 | 16.90 | 25.61 | 156.37 | ~111303050.09 | 15357.61 | 0.00 | unavailable | 64144.98 | 228.74 | 59.99 |
| framework | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 5.26 | 7.16 | 16.67 | 3.05 | 186.62 | ~818.41 | 155745.80 | 140383.57 | 13.27 | 3.54 | 5.55 | 60.01 |
| framework | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 3.18 | 0.76 | 16.67 | 3.53 | 187.49 | ~818.40 | 15362.10 | 0.00 | 0.00 | 44.43 | 28.34 | 60.01 |
| framework | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 10.49 | 13.35 | 16.67 | 4.15 | 191.65 | ~818.44 | 313582.06 | 252126.49 | 13.31 | 3.54 | 5.56 | 60.01 |
| framework | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 4.08 | 1.35 | 16.67 | 4.65 | 190.57 | ~818.42 | 61449.89 | 0.00 | 0.00 | 44.47 | 28.34 | 60.01 |
| framework | 16 | 60 | 256 | 170 | 0 | client | off | 2 | 5.57 | 7.76 | 16.67 | 3.11 | 186.64 | ~835.48 | 142598.73 | 127231.86 | 13.38 | 3.54 | 6.41 | 60.03 |
| framework | 16 | 60 | 256 | 170 | 0 | server | off | 2 | 4.04 | 1.69 | 16.67 | 4.18 | 188.14 | ~818.42 | 15362.44 | 0.00 | 0.00 | 102.61 | 56.61 | 60.01 |
| framework | 16 | 60 | 1024 | 170 | 0 | client | off | 2 | 10.60 | 14.12 | 16.67 | 4.20 | 191.97 | ~818.60 | 308600.90 | 247184.82 | 13.08 | 3.52 | 6.42 | 59.97 |
| framework | 16 | 60 | 1024 | 170 | 0 | server | off | 2 | 4.98 | 1.88 | 16.67 | 5.29 | 191.28 | ~818.43 | 61450.48 | 0.00 | 0.00 | 102.76 | 56.32 | 60.01 |
| framework | 32 | 60 | 256 | 170 | 0 | client | off | 2 | 5.67 | 9.25 | 16.67 | 3.24 | 186.90 | ~827.02 | 163184.94 | 147821.11 | 13.28 | 3.54 | 8.14 | 60.01 |
| framework | 32 | 60 | 256 | 170 | 0 | server | off | 2 | 5.87 | 2.60 | 16.67 | 5.61 | 189.65 | ~818.42 | 15362.49 | 0.00 | 0.00 | 260.63 | 113.21 | 60.01 |
| framework | 32 | 60 | 1024 | 170 | 0 | client | off | 2 | 9.41 | 17.28 | 16.67 | 4.33 | 191.98 | ~835.57 | 310957.16 | 249538.89 | 13.20 | 3.53 | 8.15 | 59.98 |
| framework | 32 | 60 | 1024 | 170 | 0 | server | off | 2 | 6.95 | 2.66 | 16.67 | 6.71 | 193.21 | ~818.44 | 61451.31 | 0.00 | 0.00 | 260.69 | 112.80 | 60.01 |
| framework | 64 | 60 | 256 | 170 | 0 | client | off | 2 | 5.48 | 9.81 | 16.67 | 3.49 | 187.15 | ~980.50 | 188517.37 | 173170.13 | 14.50 | 3.53 | 12.03 | 59.95 |
| framework | 64 | 60 | 256 | 170 | 0 | server | off | 2 | 9.82 | 5.28 | 16.67 | 8.30 | 192.72 | ~818.46 | 15363.26 | 0.00 | 0.00 | 770.06 | 225.65 | 60.01 |
| framework | 64 | 60 | 1024 | 170 | 0 | client | off | 2 | 9.20 | 14.44 | 16.67 | 4.58 | 192.66 | ~954.97 | 315404.66 | 253982.47 | 13.42 | 3.53 | 11.72 | 59.98 |
| framework | 64 | 60 | 1024 | 170 | 0 | server | off | 2 | 10.68 | 4.92 | 16.67 | 9.58 | 196.53 | ~818.66 | 61467.38 | 0.00 | 0.00 | 750.00 | 226.05 | 60.02 |
| fusion | 8 | 60 | 256 | 170 | - | client | off | 2 | 9.10 | 9.50 | 16.67 | 5.07 | 398.88 | ~5542.15 | 68913.11 | 53548.64 | unavailable | unavailable | unavailable | 60.02 |
| fusion | 8 | 60 | 256 | 170 | - | server | off | 2 | 6.77 | 1.70 | 16.67 | 4.03 | 398.28 | ~3137.09 | 15361.38 | 0.00 | unavailable | unavailable | unavailable | 60.00 |
| fusion | 8 | 60 | 1024 | 170 | - | client | off | 2 | 12.14 | 13.33 | 16.69 | 11.87 | 408.27 | ~6397.65 | 163878.15 | 102362.56 | unavailable | unavailable | unavailable | 60.08 |
| fusion | 8 | 60 | 1024 | 170 | - | server | off | 2 | 7.67 | 2.02 | 16.67 | 6.35 | 402.76 | ~2456.15 | 61437.80 | 0.00 | unavailable | unavailable | unavailable | 60.00 |
| fusion | 16 | 60 | 256 | 170 | - | client | off | 2 | 8.62 | 10.08 | 16.67 | 5.14 | 398.94 | ~5567.26 | 68094.41 | 52730.10 | unavailable | unavailable | unavailable | 60.02 |
| fusion | 16 | 60 | 256 | 170 | - | server | off | 2 | 9.79 | 2.38 | 16.67 | 5.23 | 399.78 | ~4364.74 | 15361.82 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 16 | 60 | 1024 | 170 | - | client | off | 2 | 12.63 | 14.25 | 16.79 | 11.93 | 408.36 | ~6548.81 | 162073.33 | 100569.90 | unavailable | unavailable | unavailable | 60.06 |
| fusion | 16 | 60 | 1024 | 170 | - | server | off | 2 | 10.65 | 2.50 | 16.67 | 8.59 | 405.71 | ~2455.29 | 61450.43 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 32 | 60 | 256 | 170 | - | client | off | 2 | 8.38 | 11.03 | 16.67 | 5.30 | 399.15 | ~5444.15 | 68693.31 | 53327.83 | unavailable | unavailable | unavailable | 60.02 |
| fusion | 32 | 60 | 256 | 170 | - | server | off | 2 | 15.80 | 4.06 | 16.67 | 7.89 | 403.49 | ~53199.23 | 15362.96 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 32 | 60 | 1024 | 170 | - | client | off | 2 | 11.10 | 13.34 | 16.67 | 12.10 | 408.51 | ~6823.66 | 159443.23 | 97937.57 | unavailable | unavailable | unavailable | 60.07 |
| fusion | 32 | 60 | 1024 | 170 | - | server | off | 2 | 16.47 | 4.07 | 20.33 | 13.05 | 412.10 | ~2592.80 | 61475.28 | 0.00 | unavailable | unavailable | unavailable | 60.04 |
| fusion | 64 | 60 | 256 | 170 | - | client | off | 2 | 8.29 | 10.45 | 16.67 | 5.74 | 399.71 | ~5672.32 | 67240.81 | 51876.78 | unavailable | unavailable | unavailable | 60.02 |
| fusion | 64 | 60 | 256 | 170 | - | server | off | 2 | 27.81 | 6.91 | 16.67 | 13.74 | 411.08 | ~343170.95 | 15365.41 | 0.00 | unavailable | unavailable | unavailable | 60.02 |
| fusion | 64 | 60 | 1024 | 170 | - | client | off | 2 | 10.29 | 12.86 | 16.67 | 12.42 | 408.84 | ~25113.66 | 154499.34 | 93014.40 | unavailable | unavailable | unavailable | 60.05 |
| fusion | 64 | 60 | 1024 | 170 | - | server | off | 2 | 26.62 | 6.59 | 44.01 | 26.28 | 430.68 | ~318197.04 | 61379.20 | 0.00 | unavailable | unavailable | unavailable | 59.94 |
| purrdiction | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 10.07 | 13.11 | 16.67 | 24.73 | 224.00 | ~18928.17 | 232278.52 | 216932.51 | unavailable | 8.07 | 136.77 | 59.94 |
| purrdiction | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 5.32 | 1.37 | 16.67 | 18.55 | 223.15 | ~45012.64 | 15362.28 | 0.00 | unavailable | 1094.19 | 64.56 | 60.01 |
| purrdiction | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 35.49 | 44.69 | 16.67 | 87.30 | 303.93 | ~29336.14 | 927285.77 | 865812.10 | unavailable | 8.41 | 494.79 | 60.03 |
| purrdiction | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 10.31 | 2.45 | 16.67 | 59.76 | 299.34 | ~11185.92 | 61454.21 | 0.00 | unavailable | 3958.33 | 67.26 | 60.01 |
| purrdiction | 16 | 60 | 256 | 170 | 0 | client | off | 2 | 9.76 | 14.15 | 16.67 | 24.84 | 224.06 | ~15823.52 | 219255.93 | 203891.77 | unavailable | 8.28 | 143.39 | 60.02 |
| purrdiction | 16 | 60 | 256 | 170 | 0 | server | off | 2 | 7.07 | 2.38 | 16.67 | 19.90 | 223.95 | ~8048.03 | 15362.86 | 0.00 | unavailable | 2294.26 | 132.42 | 60.01 |
| purrdiction | 16 | 60 | 1024 | 170 | 0 | client | off | 2 | 35.41 | 44.13 | 16.67 | 102.75 | 319.89 | ~1078876.41 | 933016.17 | 871549.60 | unavailable | 8.59 | 500.49 | 60.03 |
| purrdiction | 16 | 60 | 1024 | 170 | 0 | server | off | 2 | 13.32 | 3.56 | 16.67 | 64.38 | 299.38 | ~11731.95 | 61456.45 | 0.00 | unavailable | 8007.85 | 137.48 | 60.02 |
| purrdiction | 32 | 60 | 256 | 170 | 0 | client | off | 2 | 10.04 | 16.28 | 16.67 | 25.37 | 224.53 | ~17166.78 | 221428.80 | 206065.66 | unavailable | 8.24 | 150.37 | 60.01 |
| purrdiction | 32 | 60 | 256 | 170 | 0 | server | off | 2 | 11.21 | 3.67 | 16.67 | 23.77 | 228.92 | ~15823.42 | 15363.03 | 0.00 | unavailable | 4811.90 | 263.77 | 60.01 |
| purrdiction | 32 | 60 | 1024 | 170 | 0 | client | off | 2 | 30.44 | 39.59 | 16.67 | 103.33 | 320.11 | ~1076611.59 | 887882.18 | 826420.10 | unavailable | 8.49 | 505.77 | 60.02 |
| purrdiction | 32 | 60 | 1024 | 170 | 0 | server | off | 2 | 19.64 | 6.59 | 16.67 | 72.91 | 295.35 | ~64391.53 | 61458.47 | 0.00 | unavailable | 16184.77 | 271.52 | 60.02 |
| purrdiction | 64 | 60 | 256 | 170 | 0 | client | off | 2 | 9.40 | 15.77 | 16.67 | 26.19 | 225.15 | ~15210.09 | 220963.62 | 205599.82 | unavailable | 8.25 | 160.11 | 60.01 |
| purrdiction | 64 | 60 | 256 | 170 | 0 | server | off | 2 | 20.04 | 7.36 | 16.67 | 32.17 | 233.64 | ~31922.15 | 15364.25 | 0.00 | unavailable | 10246.81 | 528.15 | 60.02 |
| purrdiction | 64 | 60 | 1024 | 170 | 0 | client | off | 2 | 29.07 | 41.91 | 16.67 | 89.19 | 305.81 | ~23085.91 | 902952.87 | 841491.28 | unavailable | 8.45 | 515.36 | 60.02 |
| purrdiction | 64 | 60 | 1024 | 170 | 0 | server | off | 2 | 33.38 | 12.57 | 16.67 | 93.29 | 317.82 | ~114604.81 | 61463.65 | 0.00 | unavailable | 32982.73 | 540.76 | 60.02 |
| quantum | 8 | 60 | 256 | 170 | - | client | off | 2 | 7.72 | 8.19 | 16.67 | 8.12 | 145.44 | ~2847.44 | 78726.67 | 63361.99 | 9.98 | 9.83 | 6.55 | 60.02 |
| quantum | 8 | 60 | 1024 | 170 | - | client | off | 2 | 15.95 | 17.95 | 16.67 | 8.17 | 145.64 | ~2813.46 | 322171.59 | 260714.44 | 10.15 | 9.79 | 6.54 | 60.01 |
| quantum | 16 | 60 | 256 | 170 | - | client | off | 2 | 7.94 | 10.06 | 16.67 | 6.38 | 143.69 | ~2822.19 | 81509.87 | 66146.10 | 10.25 | 9.80 | 8.26 | 60.01 |
| quantum | 16 | 60 | 1024 | 170 | - | client | off | 2 | 16.16 | 18.56 | 16.67 | 6.42 | 144.05 | ~2915.69 | 322312.56 | 260848.43 | 10.27 | 9.82 | 8.26 | 60.02 |
| quantum | 32 | 60 | 256 | 170 | - | client | off | 2 | 7.81 | 9.64 | 16.67 | 5.61 | 143.04 | ~2770.85 | 80483.20 | 65119.38 | 10.30 | 9.80 | 11.90 | 60.01 |
| quantum | 32 | 60 | 1024 | 170 | - | client | off | 2 | 14.77 | 18.23 | 16.67 | 5.56 | 143.27 | ~3256.80 | 326975.23 | 265517.09 | 10.39 | 9.80 | 11.92 | 60.02 |
| quantum | 64 | 60 | 256 | 170 | - | client | off | 2 | 7.32 | 9.18 | 16.67 | 5.25 | 142.99 | ~2075.28 | 80605.56 | 65242.40 | 10.39 | 9.82 | 19.10 | 60.01 |
| quantum | 64 | 60 | 1024 | 170 | - | client | off | 2 | 14.08 | 17.98 | 16.67 | 5.32 | 143.33 | ~1471.57 | 323485.48 | 262030.61 | 10.58 | 9.82 | 19.10 | 60.01 |

## Client prediction (Full prediction)

Each adapter counts replays differently. The ratio averages replay calls divided by forward calls per client. Unconfirmed ticks measure the average prediction lead. Input delay is sampled at the end of the window. Input → screen p50 measures client wall-clock ms from input poll until the local actor reflects it in LateUpdate; remote gap/Hz measure how often each remote player receives a fresh authoritative update in LateUpdate. A changing sequence number makes even held buttons a new input.

| Adapter | Workload | Clients | Hz | Objects | RTT ms | Loss % | Replays per forward call | Unconfirmed ticks | End input delay (ticks) | Input → screen p50 (ms) | Remote gap avg (ms) | Remote update Hz |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| fishnet | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | 18.95 | unavailable | unavailable | 0.25 | 16.71 | 59.85 |
| fishnet | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | 17.97 | unavailable | unavailable | 1.92 | 26.87 | 38.18 |
| fishnet | arena-v1 | 16 | 60 | 256 | 170.00 | 0.00 | 19.40 | unavailable | unavailable | 0.23 | 16.74 | 59.76 |
| fishnet | arena-v1 | 16 | 60 | 1024 | 170.00 | 0.00 | 16.09 | unavailable | unavailable | 2.75 | 32.50 | 31.10 |
| fishnet | arena-v1 | 32 | 60 | 256 | 170.00 | 0.00 | 18.83 | unavailable | unavailable | 0.23 | 16.75 | 59.71 |
| fishnet | arena-v1 | 32 | 60 | 1024 | 170.00 | 0.00 | 19.72 | unavailable | unavailable | 2.96 | 34.53 | 31.20 |
| fishnet | arena-v1 | 64 | 60 | 256 | 170.00 | 0.00 | 19.08 | unavailable | unavailable | 0.23 | 16.86 | 59.32 |
| framework | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | 9.14 | 13.27 | 0.00 | 0.63 | 25.06 | 44.87 |
| framework | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | 4.10 | 13.31 | 0.00 | 0.78 | 50.03 | 19.99 |
| framework | arena-v1 | 16 | 60 | 256 | 170.00 | 0.00 | 8.28 | 13.38 | 0.00 | 0.75 | 26.54 | 40.08 |
| framework | arena-v1 | 16 | 60 | 1024 | 170.00 | 0.00 | 4.02 | 13.08 | 0.00 | 0.82 | 50.05 | 19.98 |
| framework | arena-v1 | 32 | 60 | 256 | 170.00 | 0.00 | 9.62 | 13.28 | 0.00 | 0.71 | 23.35 | 47.19 |
| framework | arena-v1 | 32 | 60 | 1024 | 170.00 | 0.00 | 4.06 | 13.20 | 0.00 | 0.71 | 50.04 | 19.98 |
| framework | arena-v1 | 64 | 60 | 256 | 170.00 | 0.00 | 11.32 | 14.50 | 0.00 | 0.75 | 20.65 | 51.26 |
| framework | arena-v1 | 64 | 60 | 1024 | 170.00 | 0.00 | 4.13 | 13.42 | 0.00 | 0.70 | 50.07 | 19.97 |
| fusion | arena-v1 | 8 | 60 | 256 | 170.00 | - | 3.49 | unavailable | unavailable | 0.15 | 62.49 | 16.01 |
| fusion | arena-v1 | 8 | 60 | 1024 | 170.00 | - | 1.66 | unavailable | unavailable | 0.35 | 242.28 | 4.13 |
| fusion | arena-v1 | 16 | 60 | 256 | 170.00 | - | 3.43 | unavailable | unavailable | 0.14 | 63.99 | 15.63 |
| fusion | arena-v1 | 16 | 60 | 1024 | 170.00 | - | 1.64 | unavailable | unavailable | 0.42 | 248.21 | 4.03 |
| fusion | arena-v1 | 32 | 60 | 256 | 170.00 | - | 3.47 | unavailable | unavailable | 0.15 | 63.88 | 15.66 |
| fusion | arena-v1 | 32 | 60 | 1024 | 170.00 | - | 1.59 | unavailable | unavailable | 0.35 | 268.21 | 3.73 |
| fusion | arena-v1 | 64 | 60 | 256 | 170.00 | - | 3.38 | unavailable | unavailable | 0.14 | 65.79 | 15.20 |
| fusion | arena-v1 | 64 | 60 | 1024 | 170.00 | - | 1.51 | unavailable | unavailable | 0.35 | 304.98 | 3.28 |
| purrdiction | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | 14.14 | unavailable | unavailable | 1.40 | 17.16 | 58.38 |
| purrdiction | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | 14.08 | unavailable | unavailable | 5.43 | 16.79 | 59.60 |
| purrdiction | arena-v1 | 16 | 60 | 256 | 170.00 | 0.00 | 13.27 | unavailable | unavailable | 1.36 | 16.81 | 59.52 |
| purrdiction | arena-v1 | 16 | 60 | 1024 | 170.00 | 0.00 | 14.18 | unavailable | unavailable | 5.44 | 16.86 | 59.38 |
| purrdiction | arena-v1 | 32 | 60 | 256 | 170.00 | 0.00 | 13.41 | unavailable | unavailable | 1.39 | 16.79 | 59.58 |
| purrdiction | arena-v1 | 32 | 60 | 1024 | 170.00 | 0.00 | 13.45 | unavailable | unavailable | 4.64 | 16.93 | 59.11 |
| purrdiction | arena-v1 | 64 | 60 | 256 | 170.00 | 0.00 | 13.38 | unavailable | unavailable | 1.29 | 16.96 | 59.06 |
| purrdiction | arena-v1 | 64 | 60 | 1024 | 170.00 | 0.00 | 13.69 | unavailable | unavailable | 4.45 | 16.95 | 59.08 |
| quantum | arena-v1 | 8 | 60 | 256 | 170.00 | - | 4.12 | 9.98 | 3.00 | 50.37 | 26.56 | 37.78 |
| quantum | arena-v1 | 8 | 60 | 1024 | 170.00 | - | 4.24 | 10.15 | 3.00 | 50.82 | 27.18 | 36.89 |
| quantum | arena-v1 | 16 | 60 | 256 | 170.00 | - | 4.31 | 10.25 | 3.00 | 50.40 | 27.66 | 36.34 |
| quantum | arena-v1 | 16 | 60 | 1024 | 170.00 | - | 4.24 | 10.27 | 3.00 | 50.82 | 28.38 | 35.70 |
| quantum | arena-v1 | 32 | 60 | 256 | 170.00 | - | 4.24 | 10.30 | 3.00 | 50.39 | 28.23 | 35.83 |
| quantum | arena-v1 | 32 | 60 | 1024 | 170.00 | - | 4.32 | 10.39 | 3.00 | 50.75 | 29.25 | 34.80 |
| quantum | arena-v1 | 64 | 60 | 256 | 170.00 | - | 4.25 | 10.39 | 3.00 | 50.36 | 29.26 | 34.85 |
| quantum | arena-v1 | 64 | 60 | 1024 | 170.00 | - | 4.26 | 10.58 | 3.00 | 50.71 | 32.03 | 32.33 |

## Adapter semantics

- **fishnet**: state forwarding enabled: a client simulates and replays every object. Replay classification: ReplicateState.ContainsReplayed.
- **framework**: deterministic world prediction and rollback for every object; inputs on the wire. Replay classification: a predicted tick run again after a guess was wrong (PurrEmbedStatus.againTicks); confirmed ticks are not counted.
- **fusion**: Server mode with NetworkRunner.SetIsSimulated on every proxy: a client predicts and re-simulates every object. Replay classification: NetworkRunner.IsResimulation.
- **purrdiction**: FullPrediction for every object; world rollback. Replay classification: PredictionManager.isReplaying (verified + gap + speculative); diagnosticJson separates passes.
- **quantum**: deterministic world prediction and rollback for every object; inputs on the wire. Replay classification: a simulated tick no newer than one simulated before, verified or predicted.

## PurrDiction work counters

Existing per-world counters are read outside CPU timing, including release runs with detailed diagnostics off. Client peers are averaged before repeat medians. These describe work; CPU scores are not normalized.

Prepared delta frames/section bits include bodies replaced before sending. State/input sections exclude full frames and trailing event sections. Frame body bytes are before RPC compression, headers and fragmentation; they are not wire bandwidth. Start/end snapshots and lead-adjustment counters remain in raw JSON.

| Policy | Clients | Hz | Objects | Role | Prepared deltas/s | Prepared state kbit/s | Prepared input kbit/s | Frame body KiB/s | Received frames/s | Input sends/s |
|---|---:|---:|---:|---|---:|---:|---:|---:|---:|---:|
| purrdiction | 8 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 58.58 | 59.95 |
| purrdiction | 8 | 60 | 256 | server | 480.07 | 10424.82 | 167.81 | 1295.30 | 0.00 | 0.00 |
| purrdiction | 8 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.03 | 60.03 |
| purrdiction | 8 | 60 | 1024 | server | 480.11 | 42091.00 | 169.14 | 5160.96 | 0.00 | 0.00 |
| purrdiction | 16 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.01 | 60.02 |
| purrdiction | 16 | 60 | 256 | server | 960.18 | 21097.92 | 656.97 | 2660.14 | 0.00 | 0.00 |
| purrdiction | 16 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.03 | 60.03 |
| purrdiction | 16 | 60 | 1024 | server | 960.26 | 84694.71 | 666.76 | 10424.61 | 0.00 | 0.00 |
| purrdiction | 32 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.02 | 60.01 |
| purrdiction | 32 | 60 | 256 | server | 1920.38 | 43185.69 | 2581.93 | 5595.89 | 0.00 | 0.00 |
| purrdiction | 32 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.03 | 60.02 |
| purrdiction | 32 | 60 | 1024 | server | 1920.58 | 170087.61 | 2609.28 | 21090.19 | 0.00 | 0.00 |
| purrdiction | 64 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.02 | 60.01 |
| purrdiction | 64 | 60 | 256 | server | 3841.06 | 90460.33 | 9716.11 | 12246.59 | 0.00 | 0.00 |
| purrdiction | 64 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.03 | 60.02 |
| purrdiction | 64 | 60 | 1024 | server | 3841.48 | 342885.16 | 10051.17 | 43101.11 | 0.00 | 0.00 |

## Incomplete cases

- fishnet, 64 clients, 1024 objects, case 74: Case timeout (client-1: The fight's end: Request timeout)
- fishnet, 64 clients, 1024 objects, case 78: Case timeout (client-1: The fight's end: Request timeout)

Raw JSON contains per-peer counters, exact final state, responsiveness timings, native PurrDiction pass telemetry and build/source provenance. Validation happens after timing and requires every final state to equal server authority. This does not measure visual correction quality, physics interactions, or history growth under long latency.
