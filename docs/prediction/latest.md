# Prediction benchmark

Separate from the replication benchmark; no physics or graphics. Workloads: **held-input-v3**, a 12-byte input and 32-byte integer state, where the last command goes on moving its object every tick; **arena-v1**, a top-down shooter by the same whole-number rules in every solution (prediction/Arena), where objects are its actors, a player's each and bots. Arena ticks/s is how fast its match ran: under the tick rate, the solution could not keep up.

Sequential cases; the server alone on one machine, the clients 4 to a machine on others. This is a diagnostic baseline, not a ranking. Fusion and Quantum use Photon Cloud; the others use loopback or, between machines, Tailscale. Quantum has no server that runs the game: the harness's server peer only watches its match, so it has no server rows. Cases with an RTT went through a link of the harness's own that delays, drops and counts each client's datagrams; `direct` ones had none. Quantum's client adds what Photon's own distance leaves of that round trip, and counts its own traffic; that delaying costs more processor time than its match, so its CPU is shown only without it. Traffic includes UDP and IPv4 headers.

The clients' machines were 81 to 180 ms from where their match was, there and back, and the harness added what that left of the round trip, so RTT is the whole of it: 170 to 180 ms. To Photon's servers it was 81 to 155 ms, which Quantum's matches run on and Fusion's go through where a client can't reach its server. **82 of 564 machine shares were further away than the round trip asked for.**

Client figures average peers within a run, then take the median across repeats. CPU is whole-process, all threads, as a percentage of one core. Frame time includes the 60 fps cap. RSS is the process-lifetime high-water mark. Machine is how much of all its processors the peer's machine used, the busiest one's for clients: near 100% the machine held its players back, and the figures are its limit and not the solution's. Estimated GC allocation is marked with `~`.

**Native replay counts have different definitions and prediction scopes.** They explain work within an adapter; they are not interchangeable amounts of service.

Input distribution is native: Fusion, Quantum and the Framework collect one 12-byte command per player per tick, shared by that player's pawns; PurrDiction/FishNet collect commands per owned pawn. Input record counts are not normalized. This workload does not compare independently controlled objects.

Detailed telemetry is optional: development players enable it by default; release players disable it. On, off and unrecorded legacy modes are never pooled.

Validated cases: 77 / 80.


## Full prediction

A client predicts and re-simulates every object, other players' included. The harness rejects a case whose remote objects were simulated less than owned ones.

| Solution | Clients | Hz | Objects | RTT ms | Loss % | Role | Details | Repeats | CPU % | Machine % | Frame p95 ms | Heap MiB | Peak RSS MiB | GC bytes/s | Calls/s | Native replay calls/s | Unconfirmed ticks | Up KiB/s | Down KiB/s | Arena ticks/s |
|---|---:|---:|---:|---:|---:|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| fishnet | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 13.86 | 19.61 | 16.67 | 9.15 | 135.00 | ~393243.57 | 307850.07 | 292490.23 | unavailable | 3.58 | 1000.60 | 60.02 |
| fishnet | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 9.26 | 2.77 | 16.67 | 9.45 | 135.68 | ~2045793.56 | 15362.03 | 0.00 | unavailable | 8004.84 | 28.63 | 60.01 |
| fishnet | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 71.11 | 94.65 | 71.75 | 45.84 | 181.61 | ~3108751.67 | 1268112.83 | 1206707.07 | unavailable | 3.43 | 4019.07 | 59.81 |
| fishnet | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 31.62 | 8.98 | 16.67 | 36.13 | 171.34 | ~53433952.28 | 61474.21 | 0.00 | unavailable | 32152.57 | 27.47 | 60.03 |
| fishnet | 16 | 60 | 256 | 170 | 0 | client | off | 2 | 14.19 | 21.41 | 16.67 | 9.19 | 135.15 | ~400161.21 | 307634.64 | 292266.91 | unavailable | 3.58 | 1002.01 | 60.05 |
| fishnet | 16 | 60 | 256 | 170 | 0 | server | off | 2 | 15.00 | 5.46 | 16.67 | 11.79 | 138.50 | ~2339719.90 | 15368.08 | 0.00 | unavailable | 16032.12 | 57.28 | 60.03 |
| fishnet | 16 | 60 | 1024 | 170 | 0 | client | off | 2 | 61.13 | 76.94 | 86.14 | 48.42 | 188.17 | ~3735661.43 | 997553.07 | 936078.69 | unavailable | 3.41 | 3867.10 | 59.67 |
| fishnet | 16 | 60 | 1024 | 170 | 0 | server | off | 2 | 57.01 | 15.83 | 16.67 | 42.35 | 182.71 | ~232055970.10 | 61494.57 | 0.00 | unavailable | 61873.60 | 54.57 | 60.05 |
| fishnet | 32 | 60 | 256 | 170 | 0 | client | off | 2 | 15.08 | 22.44 | 16.67 | 9.20 | 135.20 | ~386701.23 | 311244.22 | 295880.72 | unavailable | 3.58 | 1005.73 | 60.02 |
| fishnet | 32 | 60 | 256 | 170 | 0 | server | off | 2 | 28.83 | 10.23 | 16.67 | 17.65 | 146.15 | ~64274794.64 | 15357.38 | 0.00 | unavailable | 32183.41 | 114.49 | 59.99 |
| fishnet | 32 | 60 | 1024 | 170 | 0 | client | off | 2 | 68.52 | 92.40 | 114.91 | 49.83 | 187.58 | ~3144649.88 | 1172494.46 | 1111192.34 | unavailable | 3.38 | 3285.96 | 59.68 |
| fishnet | 32 | 60 | 1024 | 170 | 0 | server | off | 2 | 115.45 | 28.68 | 18.46 | 56.17 | 206.93 | ~345385351.55 | 61502.72 | 0.00 | unavailable | 105150.86 | 108.13 | 60.06 |
| fishnet | 64 | 60 | 256 | 170 | 0 | client | off | 2 | 14.45 | 23.59 | 16.67 | 9.23 | 135.31 | ~380889.31 | 310211.62 | 294849.92 | unavailable | 3.57 | 1001.35 | 60.03 |
| fishnet | 64 | 60 | 256 | 170 | 0 | server | off | 2 | 57.95 | 19.22 | 17.10 | 26.21 | 156.23 | ~107175961.99 | 15361.07 | 0.00 | unavailable | 64086.58 | 228.75 | 60.00 |
| framework | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 4.91 | 7.12 | 16.67 | 2.90 | 186.58 | ~818.49 | 151524.35 | 136157.43 | 12.89 | 3.52 | 5.54 | 60.03 |
| framework | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 3.11 | 1.04 | 16.67 | 3.51 | 187.46 | ~818.40 | 15362.02 | 0.00 | 0.00 | 44.35 | 28.12 | 60.01 |
| framework | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 8.69 | 12.19 | 16.67 | 3.99 | 192.08 | ~818.48 | 311640.76 | 250237.74 | 13.29 | 3.52 | 5.56 | 59.96 |
| framework | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 4.05 | 1.12 | 16.67 | 4.62 | 190.82 | ~954.83 | 61450.28 | 0.00 | 0.00 | 44.47 | 28.19 | 60.01 |
| framework | 16 | 60 | 256 | 170 | 0 | client | off | 2 | 5.26 | 8.71 | 16.67 | 2.91 | 186.61 | ~835.48 | 133328.53 | 117965.39 | 13.05 | 3.52 | 6.42 | 60.01 |
| framework | 16 | 60 | 256 | 170 | 0 | server | off | 2 | 4.06 | 1.37 | 16.67 | 4.12 | 188.21 | ~954.81 | 15362.20 | 0.00 | 0.00 | 102.64 | 56.30 | 60.01 |
| framework | 16 | 60 | 1024 | 170 | 0 | client | off | 2 | 9.36 | 12.78 | 16.67 | 4.00 | 192.13 | ~844.05 | 313519.52 | 252117.76 | 13.31 | 3.53 | 6.42 | 59.96 |
| framework | 16 | 60 | 1024 | 170 | 0 | server | off | 2 | 5.04 | 1.93 | 16.67 | 5.27 | 191.53 | ~818.44 | 61450.90 | 0.00 | 0.00 | 102.71 | 56.45 | 60.01 |
| framework | 32 | 60 | 256 | 170 | 0 | client | off | 2 | 5.24 | 8.95 | 16.67 | 2.93 | 186.74 | ~822.69 | 139494.34 | 124131.51 | 13.40 | 3.54 | 8.14 | 60.01 |
| framework | 32 | 60 | 256 | 170 | 0 | server | off | 2 | 5.95 | 2.83 | 16.67 | 5.47 | 189.75 | ~818.43 | 15362.58 | 0.00 | 0.00 | 260.62 | 113.26 | 60.01 |
| framework | 32 | 60 | 1024 | 170 | 0 | client | off | 2 | 9.84 | 13.22 | 16.67 | 4.02 | 192.29 | ~869.57 | 312161.55 | 250737.99 | 13.27 | 3.53 | 8.14 | 59.98 |
| framework | 32 | 60 | 1024 | 170 | 0 | server | off | 2 | 6.90 | 2.66 | 16.67 | 6.68 | 193.27 | ~818.44 | 61451.22 | 0.00 | 0.00 | 260.44 | 113.02 | 60.01 |
| framework | 64 | 60 | 256 | 170 | 0 | client | off | 2 | 5.27 | 8.44 | 16.67 | 2.96 | 186.78 | ~933.51 | 160270.54 | 144911.15 | 13.20 | 3.52 | 11.76 | 60.00 |
| framework | 64 | 60 | 256 | 170 | 0 | server | off | 2 | 9.65 | 4.84 | 16.67 | 8.34 | 192.92 | ~818.48 | 15363.55 | 0.00 | 0.00 | 752.77 | 225.37 | 60.01 |
| framework | 64 | 60 | 1024 | 170 | 0 | client | off | 2 | 9.41 | 15.45 | 16.67 | 4.05 | 192.41 | ~939.98 | 308236.68 | 246824.84 | 13.08 | 3.51 | 11.74 | 59.97 |
| framework | 64 | 60 | 1024 | 170 | 0 | server | off | 2 | 10.81 | 5.18 | 16.67 | 9.48 | 196.59 | ~818.50 | 61455.84 | 0.00 | 0.00 | 751.42 | 224.39 | 60.01 |
| fusion | 8 | 60 | 256 | 170 | - | client | off | 2 | 8.04 | 8.59 | 16.67 | 4.92 | 398.74 | ~5319.79 | 69487.29 | 54123.65 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 8 | 60 | 256 | 170 | - | server | off | 2 | 6.84 | 1.65 | 16.67 | 3.96 | 397.60 | ~2591.58 | 15361.86 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 8 | 60 | 1024 | 170 | - | client | off | 2 | 10.42 | 11.24 | 16.67 | 11.71 | 407.94 | ~6225.19 | 159834.60 | 98345.57 | unavailable | unavailable | unavailable | 60.05 |
| fusion | 8 | 60 | 1024 | 170 | - | server | off | 2 | 7.58 | 1.69 | 16.67 | 6.29 | 402.17 | ~2591.39 | 61443.54 | 0.00 | unavailable | unavailable | unavailable | 60.00 |
| fusion | 16 | 60 | 256 | 170 | - | client | off | 2 | 8.15 | 9.47 | 16.67 | 4.94 | 398.77 | ~5277.87 | 69244.14 | 53879.51 | unavailable | unavailable | unavailable | 60.02 |
| fusion | 16 | 60 | 256 | 170 | - | server | off | 2 | 9.78 | 2.46 | 16.67 | 5.19 | 399.54 | ~2046.08 | 15362.59 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 16 | 60 | 1024 | 170 | - | client | off | 2 | 10.94 | 12.54 | 16.67 | 11.72 | 408.21 | ~6369.77 | 161188.51 | 99716.36 | unavailable | unavailable | unavailable | 60.03 |
| fusion | 16 | 60 | 1024 | 170 | - | server | off | 2 | 10.69 | 2.68 | 16.67 | 8.57 | 405.29 | ~2318.91 | 61451.03 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 32 | 60 | 256 | 170 | - | client | off | 2 | 8.43 | 10.42 | 16.67 | 4.98 | 398.85 | ~5316.24 | 68218.52 | 52854.40 | unavailable | unavailable | unavailable | 60.02 |
| fusion | 32 | 60 | 256 | 170 | - | server | off | 2 | 15.68 | 3.90 | 16.67 | 7.47 | 402.66 | ~37921.49 | 15362.64 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 32 | 60 | 1024 | 170 | - | client | off | 2 | 11.10 | 12.94 | 16.67 | 11.76 | 408.30 | ~7957.86 | 159984.28 | 98475.40 | unavailable | unavailable | unavailable | 60.07 |
| fusion | 32 | 60 | 1024 | 170 | - | server | off | 2 | 16.67 | 4.20 | 16.67 | 13.01 | 411.71 | ~2455.76 | 61428.07 | 0.00 | unavailable | unavailable | unavailable | 59.99 |
| fusion | 64 | 60 | 256 | 170 | - | client | off | 2 | 8.34 | 9.98 | 16.67 | 5.20 | 399.08 | ~5522.33 | 68512.95 | 53149.67 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 64 | 60 | 256 | 170 | - | server | off | 2 | 27.52 | 6.72 | 16.67 | 11.89 | 409.40 | ~184770.39 | 15363.43 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 64 | 60 | 1024 | 170 | - | client | off | 2 | 10.81 | 13.61 | 16.67 | 11.88 | 408.37 | ~24480.54 | 155398.12 | 93893.88 | unavailable | unavailable | unavailable | 60.06 |
| fusion | 64 | 60 | 1024 | 170 | - | server | off | 2 | 27.20 | 6.75 | 32.95 | 23.46 | 427.45 | ~133075.87 | 61556.36 | 0.00 | unavailable | unavailable | unavailable | 60.11 |
| purrdiction | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 8.65 | 12.17 | 16.67 | 24.62 | 224.03 | ~17374.69 | 217202.45 | 201837.64 | unavailable | 8.11 | 139.39 | 60.02 |
| purrdiction | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 5.01 | 1.26 | 16.67 | 17.95 | 222.92 | ~3000.88 | 15362.49 | 0.00 | unavailable | 1115.16 | 64.89 | 60.01 |
| purrdiction | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 28.77 | 37.17 | 16.67 | 102.25 | 319.07 | ~1084781.89 | 896078.34 | 834621.22 | unavailable | 8.36 | 496.02 | 60.02 |
| purrdiction | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 10.39 | 2.50 | 16.67 | 59.64 | 299.30 | ~11186.19 | 61455.78 | 0.00 | unavailable | 3968.18 | 66.90 | 60.02 |
| purrdiction | 16 | 60 | 256 | 170 | 0 | client | off | 2 | 8.55 | 14.84 | 16.67 | 32.56 | 232.10 | ~605874.80 | 195160.98 | 181101.10 | unavailable | 7.57 | 184.71 | 55.55 |
| purrdiction | 16 | 60 | 256 | 170 | 0 | server | off | 2 | 13.66 | 3.62 | 16.67 | 28.29 | 229.85 | ~584983.72 | 15362.71 | 0.00 | unavailable | 2955.28 | 121.08 | 60.01 |
| purrdiction | 16 | 60 | 1024 | 170 | 0 | client | off | 2 | 32.43 | 41.05 | 16.67 | 87.39 | 304.30 | ~28103.98 | 915425.32 | 853975.62 | unavailable | 8.57 | 500.82 | 60.01 |
| purrdiction | 16 | 60 | 1024 | 170 | 0 | server | off | 2 | 13.30 | 3.52 | 16.67 | 63.92 | 297.44 | ~10640.31 | 61454.62 | 0.00 | unavailable | 8013.19 | 137.07 | 60.01 |
| purrdiction | 32 | 60 | 256 | 170 | 0 | client | off | 2 | 10.42 | 15.77 | 16.67 | 28.78 | 228.23 | ~276926.16 | 220738.00 | 205374.46 | unavailable | 8.30 | 150.05 | 60.01 |
| purrdiction | 32 | 60 | 256 | 170 | 0 | server | off | 2 | 11.29 | 3.79 | 16.67 | 23.76 | 227.76 | ~17324.53 | 15363.55 | 0.00 | unavailable | 4801.46 | 265.65 | 60.01 |
| purrdiction | 32 | 60 | 1024 | 170 | 0 | client | off | 2 | 32.70 | 40.87 | 16.67 | 110.52 | 335.37 | ~1077110.13 | 923605.17 | 862131.31 | unavailable | 8.53 | 505.83 | 60.03 |
| purrdiction | 32 | 60 | 1024 | 170 | 0 | server | off | 2 | 19.42 | 6.66 | 16.67 | 72.55 | 296.02 | ~48974.93 | 61457.38 | 0.00 | unavailable | 16186.47 | 272.84 | 60.02 |
| purrdiction | 64 | 60 | 256 | 170 | 0 | client | off | 2 | 10.18 | 14.94 | 16.67 | 29.38 | 228.93 | ~273843.94 | 229613.41 | 214251.94 | unavailable | 8.22 | 159.90 | 60.00 |
| purrdiction | 64 | 60 | 256 | 170 | 0 | server | off | 2 | 19.84 | 6.98 | 16.67 | 32.38 | 233.46 | ~39151.85 | 15364.03 | 0.00 | unavailable | 10233.34 | 525.87 | 60.01 |
| purrdiction | 64 | 60 | 1024 | 170 | 0 | client | off | 2 | 32.06 | 42.79 | 16.67 | 96.26 | 321.09 | ~23016.50 | 893000.16 | 831553.02 | unavailable | 8.56 | 518.36 | 60.01 |
| purrdiction | 64 | 60 | 1024 | 170 | 0 | server | off | 2 | 33.93 | 12.64 | 16.67 | 93.00 | 326.07 | ~96187.31 | 61464.16 | 0.00 | unavailable | 33174.75 | 547.72 | 60.02 |
| quantum | 8 | 60 | 256 | 170 | - | client | off | 2 | 7.70 | 8.01 | 16.67 | 8.12 | 145.35 | ~2915.72 | 81360.38 | 65994.32 | 10.31 | 9.82 | 6.53 | 60.02 |
| quantum | 8 | 60 | 1024 | 170 | - | client | off | 2 | 15.04 | 17.50 | 16.67 | 8.21 | 145.70 | ~3103.16 | 321054.91 | 259605.25 | 10.00 | 9.81 | 6.55 | 60.01 |
| quantum | 16 | 60 | 256 | 170 | - | client | off | 1 | 7.54 | 8.51 | 16.67 | 6.08 | 143.23 | ~3495.40 | 80698.73 | 65334.14 | 10.18 | 9.79 | 8.26 | 60.02 |
| quantum | 16 | 60 | 1024 | 170 | - | client | off | 2 | 15.57 | 17.76 | 16.67 | 6.28 | 143.99 | ~2856.24 | 320688.70 | 259228.63 | 10.14 | 9.82 | 8.28 | 60.02 |
| quantum | 32 | 60 | 256 | 170 | - | client | off | 2 | 7.87 | 9.50 | 16.67 | 5.12 | 142.45 | ~2847.33 | 80951.01 | 65588.04 | 10.46 | 9.83 | 11.90 | 60.01 |
| quantum | 32 | 60 | 1024 | 170 | - | client | off | 2 | 16.59 | 18.99 | 16.67 | 5.60 | 143.35 | ~28504.83 | 349667.72 | 288183.25 | 12.32 | 9.84 | 11.78 | 60.04 |
| quantum | 64 | 60 | 256 | 170 | - | client | off | 2 | 7.54 | 9.15 | 16.67 | 4.75 | 142.36 | ~5526.48 | 82129.93 | 66765.87 | 10.63 | 9.82 | 19.12 | 60.01 |
| quantum | 64 | 60 | 1024 | 170 | - | client | off | 2 | 15.66 | 20.05 | 16.67 | 4.78 | 142.69 | ~5882.46 | 327527.96 | 266073.64 | 10.57 | 9.83 | 19.12 | 60.01 |

## Client prediction (Full prediction)

Each adapter counts replays differently. The ratio averages replay calls divided by forward calls per client. Unconfirmed ticks measure the average prediction lead. Input delay is sampled at the end of the window. A changing sequence number makes even held buttons a new input.

| Adapter | Workload | Clients | Hz | Objects | RTT ms | Loss % | Replays per forward call | Unconfirmed ticks | End input delay (ticks) |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
| fishnet | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | 19.04 | unavailable | unavailable |
| fishnet | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | 19.62 | unavailable | unavailable |
| fishnet | arena-v1 | 16 | 60 | 256 | 170.00 | 0.00 | 19.02 | unavailable | unavailable |
| fishnet | arena-v1 | 16 | 60 | 1024 | 170.00 | 0.00 | 15.23 | unavailable | unavailable |
| fishnet | arena-v1 | 32 | 60 | 256 | 170.00 | 0.00 | 19.26 | unavailable | unavailable |
| fishnet | arena-v1 | 32 | 60 | 1024 | 170.00 | 0.00 | 18.11 | unavailable | unavailable |
| fishnet | arena-v1 | 64 | 60 | 256 | 170.00 | 0.00 | 19.19 | unavailable | unavailable |
| framework | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | 8.86 | 12.89 | 0.00 |
| framework | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | 4.08 | 13.29 | 0.00 |
| framework | arena-v1 | 16 | 60 | 256 | 170.00 | 0.00 | 7.68 | 13.05 | 0.00 |
| framework | arena-v1 | 16 | 60 | 1024 | 170.00 | 0.00 | 4.11 | 13.31 | 0.00 |
| framework | arena-v1 | 32 | 60 | 256 | 170.00 | 0.00 | 8.08 | 13.40 | 0.00 |
| framework | arena-v1 | 32 | 60 | 1024 | 170.00 | 0.00 | 4.08 | 13.27 | 0.00 |
| framework | arena-v1 | 64 | 60 | 256 | 170.00 | 0.00 | 9.43 | 13.20 | 0.00 |
| framework | arena-v1 | 64 | 60 | 1024 | 170.00 | 0.00 | 4.02 | 13.08 | 0.00 |
| fusion | arena-v1 | 8 | 60 | 256 | 170.00 | - | 3.52 | unavailable | unavailable |
| fusion | arena-v1 | 8 | 60 | 1024 | 170.00 | - | 1.60 | unavailable | unavailable |
| fusion | arena-v1 | 16 | 60 | 256 | 170.00 | - | 3.51 | unavailable | unavailable |
| fusion | arena-v1 | 16 | 60 | 1024 | 170.00 | - | 1.62 | unavailable | unavailable |
| fusion | arena-v1 | 32 | 60 | 256 | 170.00 | - | 3.44 | unavailable | unavailable |
| fusion | arena-v1 | 32 | 60 | 1024 | 170.00 | - | 1.60 | unavailable | unavailable |
| fusion | arena-v1 | 64 | 60 | 256 | 170.00 | - | 3.46 | unavailable | unavailable |
| fusion | arena-v1 | 64 | 60 | 1024 | 170.00 | - | 1.53 | unavailable | unavailable |
| purrdiction | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | 13.14 | unavailable | unavailable |
| purrdiction | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | 13.58 | unavailable | unavailable |
| purrdiction | arena-v1 | 16 | 60 | 256 | 170.00 | 0.00 | 12.58 | unavailable | unavailable |
| purrdiction | arena-v1 | 16 | 60 | 1024 | 170.00 | 0.00 | 13.90 | unavailable | unavailable |
| purrdiction | arena-v1 | 32 | 60 | 256 | 170.00 | 0.00 | 13.37 | unavailable | unavailable |
| purrdiction | arena-v1 | 32 | 60 | 1024 | 170.00 | 0.00 | 14.02 | unavailable | unavailable |
| purrdiction | arena-v1 | 64 | 60 | 256 | 170.00 | 0.00 | 13.95 | unavailable | unavailable |
| purrdiction | arena-v1 | 64 | 60 | 1024 | 170.00 | 0.00 | 13.53 | unavailable | unavailable |
| quantum | arena-v1 | 8 | 60 | 256 | 170.00 | - | 4.29 | 10.31 | 3.00 |
| quantum | arena-v1 | 8 | 60 | 1024 | 170.00 | - | 4.22 | 10.00 | 3.00 |
| quantum | arena-v1 | 16 | 60 | 256 | 170.00 | - | 4.25 | 10.18 | 3.00 |
| quantum | arena-v1 | 16 | 60 | 1024 | 170.00 | - | 4.22 | 10.14 | 3.00 |
| quantum | arena-v1 | 32 | 60 | 256 | 170.00 | - | 4.27 | 10.46 | 3.00 |
| quantum | arena-v1 | 32 | 60 | 1024 | 170.00 | - | 4.69 | 12.32 | 3.25 |
| quantum | arena-v1 | 64 | 60 | 256 | 170.00 | - | 4.35 | 10.63 | 3.00 |
| quantum | arena-v1 | 64 | 60 | 1024 | 170.00 | - | 4.33 | 10.57 | 3.04 |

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
| purrdiction | 8 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.01 | 60.02 |
| purrdiction | 8 | 60 | 256 | server | 480.08 | 10435.19 | 169.30 | 1296.75 | 0.00 | 0.00 |
| purrdiction | 8 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.03 | 60.02 |
| purrdiction | 8 | 60 | 1024 | server | 480.12 | 42218.16 | 169.36 | 5176.52 | 0.00 | 0.00 |
| purrdiction | 16 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 50.36 | 57.42 |
| purrdiction | 16 | 60 | 256 | server | 960.17 | 20911.98 | 531.24 | 2622.09 | 0.00 | 0.00 |
| purrdiction | 16 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.02 | 60.01 |
| purrdiction | 16 | 60 | 1024 | server | 960.23 | 84698.19 | 666.67 | 10425.03 | 0.00 | 0.00 |
| purrdiction | 32 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.01 | 60.01 |
| purrdiction | 32 | 60 | 256 | server | 1920.44 | 43114.72 | 2600.96 | 5589.53 | 0.00 | 0.00 |
| purrdiction | 32 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.02 | 60.03 |
| purrdiction | 32 | 60 | 1024 | server | 1920.54 | 169883.56 | 2610.77 | 21065.47 | 0.00 | 0.00 |
| purrdiction | 64 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.02 | 60.01 |
| purrdiction | 64 | 60 | 256 | server | 3841.01 | 89822.82 | 10039.59 | 12208.27 | 0.00 | 0.00 |
| purrdiction | 64 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.02 | 60.01 |
| purrdiction | 64 | 60 | 1024 | server | 3841.51 | 344234.68 | 10192.36 | 43283.08 | 0.00 | 0.00 |

## Incomplete cases

- quantum, 16 clients, 256 objects, case 23: The server ended with 1: Client population timeout (client-10: Connection timeout. Was waiting for the other peers; client Joined, players in the room 12, own player added False)
- fishnet, 64 clients, 1024 objects, case 74: Case timeout (client-1: The fight's end: Request timeout)
- fishnet, 64 clients, 1024 objects, case 78: Case timeout (client-1: The fight's end: Request timeout)

Raw JSON contains per-peer counters, exact final state, native PurrDiction pass telemetry and build/source provenance. Validation happens after timing and requires every final state to equal server authority. This does not measure visual correction quality, input-to-display latency, physics interactions, or history growth under long latency.
