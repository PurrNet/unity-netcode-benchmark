# Prediction benchmark

Separate from the replication benchmark; no physics or graphics. Workloads: **held-input-v3**, a 12-byte input and 32-byte integer state, where the last command goes on moving its object every tick; **arena-v1**, a top-down shooter by the same whole-number rules in every solution (prediction/Arena), where objects are its actors, a player's each and bots. Arena ticks/s is how fast its match ran: under the tick rate, the solution could not keep up.

Sequential cases; the server alone on one machine, the clients 4 to a machine on others. This is a diagnostic baseline, not a ranking. Fusion and Quantum use Photon Cloud; the others use loopback or, between machines, Tailscale. Quantum has no server that runs the game: the harness's server peer only watches its match, so it has no server rows. Cases with an RTT went through a link of the harness's own that delays, drops and counts each client's datagrams; `direct` ones had none. Quantum's client adds what Photon's own distance leaves of that round trip, and counts its own traffic; that delaying costs more processor time than its match, so its CPU is shown only without it. Traffic includes UDP and IPv4 headers.

The clients' machines were 82 to 174 ms from where their match was, there and back, and the harness added what that left of the round trip, so RTT is the whole of it: 170 to 174 ms. To Photon's servers it was 82 to 145 ms, which Quantum's matches run on and Fusion's go through where a client can't reach its server. **24 of 688 machine shares were further away than the round trip asked for.**

Client figures average peers within a run, then take the median across repeats. CPU is whole-process, all threads, as a percentage of one core. Frame time includes the 60 fps cap. RSS is the process-lifetime high-water mark. Machine is how much of all its processors the peer's machine used, the busiest one's for clients: near 100% the machine held its players back, and the figures are its limit and not the solution's. Estimated GC allocation is marked with `~`.

**Native replay counts have different definitions and prediction scopes.** They explain work within an adapter; they are not interchangeable amounts of service.

Input distribution is native: Fusion, Quantum and the Framework collect one 12-byte command per player per tick, shared by that player's pawns; PurrDiction/FishNet collect commands per owned pawn. Input record counts are not normalized. This workload does not compare independently controlled objects.

Detailed telemetry is optional: development players enable it by default; release players disable it. On, off and unrecorded legacy modes are never pooled.

Validated cases: 94 / 96.


## Full prediction

A client predicts and re-simulates every object, other players' included. The harness rejects a case whose remote objects were simulated less than owned ones.

| Solution | Clients | Hz | Objects | RTT ms | Loss % | Role | Details | Repeats | CPU % | Machine % | Frame p95 ms | Heap MiB | Peak RSS MiB | GC bytes/s | Calls/s | Native replay calls/s | Unconfirmed ticks | Up KiB/s | Down KiB/s | Arena ticks/s |
|---|---:|---:|---:|---:|---:|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| fishnet | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 16.87 | 22.82 | 16.67 | 9.41 | 135.33 | ~392189.72 | 323721.43 | 308359.36 | unavailable | 3.58 | 999.67 | 60.01 |
| fishnet | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 9.10 | 2.90 | 16.67 | 9.39 | 135.91 | ~2023138.82 | 15361.73 | 0.00 | unavailable | 7997.38 | 28.62 | 60.01 |
| fishnet | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 59.62 | 74.33 | 121.42 | 51.84 | 193.98 | ~4689683.11 | 793678.31 | 732720.11 | unavailable | 3.36 | 4014.59 | 59.32 |
| fishnet | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 31.30 | 8.66 | 16.67 | 37.07 | 171.57 | ~53170646.86 | 61468.69 | 0.00 | unavailable | 32116.73 | 26.92 | 60.03 |
| fishnet | 16 | 60 | 256 | 170 | 0 | client | off | 2 | 13.67 | 22.85 | 16.67 | 9.34 | 135.36 | ~377334.09 | 304777.64 | 289409.53 | unavailable | 3.58 | 1002.66 | 60.04 |
| fishnet | 16 | 60 | 256 | 170 | 0 | server | off | 2 | 14.90 | 5.40 | 16.67 | 11.67 | 138.18 | ~2328169.83 | 15368.56 | 0.00 | unavailable | 16042.52 | 57.26 | 60.03 |
| fishnet | 16 | 60 | 1024 | 170 | 0 | client | off | 2 | 65.33 | 94.44 | 87.30 | 43.70 | 181.30 | ~3325561.58 | 1182259.79 | 1120199.41 | unavailable | 3.48 | 3964.18 | 60.23 |
| fishnet | 16 | 60 | 1024 | 170 | 0 | server | off | 2 | 56.42 | 16.18 | 16.67 | 45.10 | 182.64 | ~231933253.61 | 61496.87 | 0.00 | unavailable | 63426.89 | 55.64 | 60.06 |
| fishnet | 32 | 60 | 256 | 170 | 0 | client | off | 2 | 14.06 | 24.21 | 16.67 | 9.46 | 135.55 | ~370169.94 | 305888.99 | 290521.62 | unavailable | 3.58 | 1004.29 | 60.04 |
| fishnet | 32 | 60 | 256 | 170 | 0 | server | off | 2 | 28.74 | 10.40 | 16.67 | 17.29 | 146.32 | ~63993033.52 | 15366.19 | 0.00 | unavailable | 32137.17 | 114.47 | 60.02 |
| fishnet | 32 | 60 | 1024 | 170 | 0 | client | off | 2 | 69.87 | 92.99 | 115.05 | 49.34 | 184.42 | ~3348012.79 | 1277726.09 | 1216517.61 | unavailable | 3.40 | 3612.13 | 59.87 |
| fishnet | 32 | 60 | 1024 | 170 | 0 | server | off | 2 | 116.82 | 29.49 | 18.16 | 52.18 | 213.64 | ~337990649.10 | 61483.59 | 0.00 | unavailable | 115588.05 | 108.79 | 60.04 |
| fishnet | 64 | 60 | 256 | 170 | 0 | client | off | 2 | 13.53 | 23.93 | 16.67 | 9.87 | 135.70 | ~359752.26 | 302721.10 | 287360.04 | unavailable | 3.58 | 999.63 | 60.05 |
| fishnet | 64 | 60 | 256 | 170 | 0 | server | off | 2 | 58.33 | 20.15 | 17.13 | 22.79 | 156.16 | ~96033335.93 | 15356.20 | 0.00 | unavailable | 63976.06 | 228.85 | 59.98 |
| framework | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 6.58 | 9.77 | 16.67 | 3.04 | 188.08 | ~818.43 | 15359.50 | unavailable | 13.09 | 3.52 | 5.66 | 60.00 |
| framework | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 3.10 | 0.69 | 16.67 | 3.51 | 189.12 | ~954.80 | 15362.13 | unavailable | 0.00 | 45.25 | 28.14 | 60.01 |
| framework | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 11.94 | 14.03 | 16.67 | 4.14 | 192.59 | ~835.49 | 61459.23 | unavailable | 13.22 | 3.53 | 5.77 | 60.02 |
| framework | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 4.02 | 1.13 | 16.67 | 4.64 | 192.57 | ~818.43 | 61450.21 | unavailable | 0.00 | 46.15 | 28.27 | 60.01 |
| framework | 16 | 60 | 256 | 170 | 0 | client | off | 2 | 5.78 | 9.17 | 16.67 | 3.10 | 187.98 | ~818.43 | 15358.35 | unavailable | 13.03 | 3.52 | 6.62 | 59.99 |
| framework | 16 | 60 | 256 | 170 | 0 | server | off | 2 | 4.22 | 0.88 | 16.67 | 4.18 | 189.81 | ~954.82 | 15362.31 | unavailable | 0.00 | 105.99 | 56.30 | 60.01 |
| framework | 16 | 60 | 1024 | 170 | 0 | client | off | 2 | 12.68 | 17.06 | 16.67 | 4.20 | 192.82 | ~946.35 | 61427.71 | unavailable | 13.23 | 3.52 | 6.64 | 59.99 |
| framework | 16 | 60 | 1024 | 170 | 0 | server | off | 2 | 5.02 | 1.26 | 16.67 | 5.28 | 193.28 | ~818.43 | 61450.79 | unavailable | 0.00 | 106.22 | 56.27 | 60.01 |
| framework | 32 | 60 | 256 | 170 | 0 | client | off | 2 | 5.79 | 9.08 | 16.67 | 3.22 | 188.23 | ~818.43 | 15362.05 | unavailable | 13.06 | 3.51 | 8.57 | 60.01 |
| framework | 32 | 60 | 256 | 170 | 0 | server | off | 2 | 6.11 | 2.83 | 16.67 | 5.47 | 191.29 | ~954.85 | 15362.87 | unavailable | 0.00 | 274.24 | 112.41 | 60.01 |
| framework | 32 | 60 | 1024 | 170 | 0 | client | off | 2 | 12.93 | 16.25 | 16.67 | 4.32 | 193.60 | ~1040.17 | 61432.13 | unavailable | 13.14 | 3.51 | 8.57 | 59.99 |
| framework | 32 | 60 | 1024 | 170 | 0 | server | off | 2 | 7.01 | 2.55 | 16.67 | 6.59 | 194.60 | ~818.47 | 61453.47 | unavailable | 0.00 | 274.27 | 112.45 | 60.01 |
| framework | 64 | 60 | 256 | 170 | 0 | client | off | 2 | 5.70 | 10.20 | 16.67 | 3.47 | 188.42 | ~871.72 | 15360.82 | unavailable | 13.27 | 3.53 | 12.59 | 60.00 |
| framework | 64 | 60 | 256 | 170 | 0 | server | off | 2 | 10.13 | 4.66 | 16.67 | 8.31 | 194.42 | ~818.47 | 15363.33 | unavailable | 0.00 | 805.93 | 225.75 | 60.01 |
| framework | 64 | 60 | 1024 | 170 | 0 | client | off | 2 | 13.13 | 17.78 | 16.67 | 4.57 | 193.45 | ~925.03 | 61446.23 | unavailable | 13.41 | 3.53 | 12.60 | 60.00 |
| framework | 64 | 60 | 1024 | 170 | 0 | server | off | 2 | 11.17 | 4.96 | 16.67 | 9.44 | 198.34 | ~818.50 | 61455.59 | unavailable | 0.00 | 806.48 | 225.72 | 60.01 |
| framework-search | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 8.22 | 12.09 | 16.67 | 3.25 | 191.82 | ~1278.85 | 15367.48 | unavailable | 13.37 | 3.53 | 5.65 | 60.03 |
| framework-search | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 3.53 | 0.69 | 16.67 | 3.73 | 196.05 | ~818.41 | 15362.28 | unavailable | 0.00 | 45.24 | 28.25 | 60.01 |
| framework-search | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 13.66 | 17.06 | 16.67 | 4.79 | 202.30 | ~1756.45 | 61412.16 | unavailable | 13.16 | 3.51 | 5.67 | 59.97 |
| framework-search | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 4.81 | 1.18 | 16.67 | 5.28 | 206.44 | ~818.44 | 61450.98 | unavailable | 0.00 | 45.34 | 28.10 | 60.01 |
| framework-search | 16 | 60 | 256 | 170 | 0 | client | off | 2 | 7.01 | 10.34 | 16.67 | 3.31 | 191.87 | ~1099.82 | 15365.99 | unavailable | 13.27 | 3.52 | 6.62 | 60.02 |
| framework-search | 16 | 60 | 256 | 170 | 0 | server | off | 2 | 4.49 | 1.11 | 16.67 | 4.37 | 196.37 | ~1091.23 | 15362.49 | unavailable | 0.00 | 105.99 | 56.28 | 60.01 |
| framework-search | 16 | 60 | 1024 | 170 | 0 | client | off | 2 | 14.40 | 17.89 | 16.67 | 4.85 | 202.08 | ~1662.61 | 61414.36 | unavailable | 13.50 | 3.53 | 6.64 | 59.97 |
| framework-search | 16 | 60 | 1024 | 170 | 0 | server | off | 2 | 5.92 | 1.31 | 16.67 | 5.91 | 205.81 | ~818.46 | 61453.02 | unavailable | 0.00 | 106.23 | 56.49 | 60.01 |
| framework-search | 32 | 60 | 256 | 170 | 0 | client | off | 2 | 6.88 | 10.50 | 16.67 | 3.43 | 191.87 | ~1091.27 | 15363.05 | unavailable | 13.14 | 3.53 | 8.58 | 60.01 |
| framework-search | 32 | 60 | 256 | 170 | 0 | server | off | 2 | 6.46 | 2.55 | 16.67 | 5.71 | 198.07 | ~818.43 | 15362.63 | unavailable | 0.00 | 274.55 | 112.85 | 60.01 |
| framework-search | 32 | 60 | 1024 | 170 | 0 | client | off | 2 | 13.76 | 18.27 | 16.67 | 4.96 | 202.67 | ~1705.19 | 61419.67 | unavailable | 13.40 | 3.53 | 8.59 | 59.98 |
| framework-search | 32 | 60 | 1024 | 170 | 0 | server | off | 2 | 7.92 | 2.73 | 16.67 | 7.24 | 208.85 | ~818.49 | 61455.11 | unavailable | 0.00 | 274.98 | 112.96 | 60.01 |
| framework-search | 64 | 60 | 256 | 170 | 0 | client | off | 2 | 6.79 | 11.15 | 16.67 | 3.68 | 192.13 | ~1340.70 | 15362.30 | unavailable | 12.95 | 3.50 | 12.56 | 60.01 |
| framework-search | 64 | 60 | 256 | 170 | 0 | server | off | 2 | 10.42 | 4.69 | 16.67 | 8.59 | 201.20 | ~954.92 | 15364.03 | unavailable | 0.00 | 804.05 | 224.19 | 60.01 |
| framework-search | 64 | 60 | 1024 | 170 | 0 | client | off | 2 | 13.88 | 17.50 | 16.67 | 5.21 | 202.82 | ~1724.42 | 61429.51 | unavailable | 13.32 | 3.53 | 12.59 | 59.99 |
| framework-search | 64 | 60 | 1024 | 170 | 0 | server | off | 2 | 12.06 | 5.07 | 16.67 | 10.11 | 212.67 | ~818.54 | 61458.62 | unavailable | 0.00 | 805.87 | 225.95 | 60.02 |
| fusion | 8 | 60 | 256 | 170 | - | client | off | 2 | 8.37 | 8.93 | 16.67 | 5.06 | 398.77 | ~5218.79 | 68703.17 | 53338.92 | unavailable | unavailable | unavailable | 60.02 |
| fusion | 8 | 60 | 256 | 170 | - | server | off | 2 | 6.68 | 1.69 | 16.67 | 4.11 | 398.16 | ~2182.49 | 15362.66 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 8 | 60 | 1024 | 170 | - | client | off | 2 | 10.40 | 11.80 | 16.67 | 11.85 | 408.38 | ~6858.54 | 160794.43 | 99294.32 | unavailable | unavailable | unavailable | 60.06 |
| fusion | 8 | 60 | 1024 | 170 | - | server | off | 2 | 7.59 | 1.88 | 16.67 | 6.36 | 402.81 | ~2455.35 | 61452.03 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 16 | 60 | 256 | 170 | - | client | off | 2 | 7.70 | 9.92 | 16.67 | 5.15 | 398.94 | ~5371.57 | 67322.49 | 51958.63 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 16 | 60 | 256 | 170 | - | server | off | 2 | 9.73 | 2.27 | 16.67 | 5.22 | 399.87 | ~6410.69 | 15361.58 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 16 | 60 | 1024 | 170 | - | client | off | 2 | 10.66 | 12.37 | 16.67 | 11.94 | 408.36 | ~6329.60 | 161677.80 | 100175.28 | unavailable | unavailable | unavailable | 60.06 |
| fusion | 16 | 60 | 1024 | 170 | - | server | off | 2 | 10.79 | 2.52 | 16.67 | 8.59 | 405.83 | ~2591.30 | 61440.31 | 0.00 | unavailable | unavailable | unavailable | 60.00 |
| fusion | 32 | 60 | 256 | 170 | - | client | off | 2 | 7.78 | 9.51 | 16.67 | 5.30 | 399.14 | ~5345.83 | 68125.77 | 52762.64 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 32 | 60 | 256 | 170 | - | server | off | 2 | 15.61 | 3.88 | 16.67 | 7.27 | 402.95 | ~18143.27 | 15363.66 | 0.00 | unavailable | unavailable | unavailable | 60.01 |
| fusion | 32 | 60 | 1024 | 170 | - | client | off | 2 | 10.45 | 12.74 | 16.67 | 12.09 | 408.53 | ~6635.44 | 159856.99 | 98341.65 | unavailable | unavailable | unavailable | 60.08 |
| fusion | 32 | 60 | 1024 | 170 | - | server | off | 2 | 16.76 | 4.17 | 20.08 | 13.04 | 412.20 | ~2590.20 | 61518.82 | 0.00 | unavailable | unavailable | unavailable | 60.08 |
| fusion | 64 | 60 | 256 | 170 | - | client | off | 2 | 8.01 | 10.70 | 16.67 | 5.72 | 399.64 | ~5631.81 | 68107.02 | 52742.52 | unavailable | unavailable | unavailable | 60.02 |
| fusion | 64 | 60 | 256 | 170 | - | server | off | 2 | 27.80 | 6.84 | 16.67 | 12.20 | 409.85 | ~206063.38 | 15360.60 | 0.00 | unavailable | unavailable | unavailable | 60.00 |
| fusion | 64 | 60 | 1024 | 170 | - | client | off | 2 | 10.10 | 11.96 | 16.67 | 12.42 | 408.85 | ~22672.62 | 156285.80 | 94764.15 | unavailable | unavailable | unavailable | 60.08 |
| fusion | 64 | 60 | 1024 | 170 | - | server | off | 2 | 27.36 | 6.82 | 44.51 | 24.71 | 428.68 | ~222631.48 | 61625.23 | 0.00 | unavailable | unavailable | unavailable | 60.18 |
| purrdiction | 8 | 60 | 256 | 170 | 0 | client | off | 2 | 10.69 | 14.86 | 16.67 | 24.92 | 226.89 | ~17068.76 | 225720.49 | 210359.07 | unavailable | 8.17 | 137.68 | 60.00 |
| purrdiction | 8 | 60 | 256 | 170 | 0 | server | off | 2 | 4.67 | 1.31 | 16.67 | 18.12 | 226.12 | ~3000.89 | 15362.51 | 0.00 | unavailable | 1101.43 | 65.39 | 60.01 |
| purrdiction | 8 | 60 | 1024 | 170 | 0 | client | off | 2 | 33.30 | 38.60 | 16.67 | 102.46 | 322.56 | ~1067859.55 | 908310.44 | 846878.64 | unavailable | 8.59 | 496.97 | 59.99 |
| purrdiction | 8 | 60 | 1024 | 170 | 0 | server | off | 2 | 9.57 | 2.43 | 16.67 | 59.69 | 301.95 | ~3956.07 | 61455.03 | 0.00 | unavailable | 3975.74 | 68.75 | 60.01 |
| purrdiction | 16 | 60 | 256 | 170 | 0 | client | off | 2 | 8.69 | 13.80 | 16.67 | 26.98 | 231.27 | ~18773.30 | 227064.54 | 211700.40 | unavailable | 8.20 | 147.25 | 60.02 |
| purrdiction | 16 | 60 | 256 | 170 | 0 | server | off | 2 | 6.84 | 2.05 | 16.67 | 20.02 | 226.95 | ~5729.28 | 15363.30 | 0.00 | unavailable | 2356.00 | 131.28 | 60.01 |
| purrdiction | 16 | 60 | 1024 | 170 | 0 | client | off | 2 | 27.50 | 36.30 | 16.67 | 95.31 | 322.81 | ~18393.23 | 877053.88 | 815589.57 | unavailable | 8.47 | 500.55 | 60.02 |
| purrdiction | 16 | 60 | 1024 | 170 | 0 | server | off | 2 | 12.76 | 3.51 | 16.67 | 64.74 | 298.03 | ~35877.71 | 61455.97 | 0.00 | unavailable | 8008.80 | 135.52 | 60.02 |
| purrdiction | 32 | 60 | 256 | 170 | 0 | client | off | 2 | 9.42 | 15.37 | 16.67 | 25.37 | 227.21 | ~16126.84 | 231995.42 | 216630.87 | unavailable | 8.21 | 149.81 | 60.02 |
| purrdiction | 32 | 60 | 256 | 170 | 0 | server | off | 2 | 10.45 | 3.89 | 16.67 | 23.42 | 231.19 | ~13504.63 | 15363.34 | 0.00 | unavailable | 4793.94 | 262.87 | 60.01 |
| purrdiction | 32 | 60 | 1024 | 170 | 0 | client | off | 2 | 29.54 | 41.93 | 16.67 | 111.04 | 338.49 | ~1072439.89 | 912006.87 | 850539.16 | unavailable | 8.48 | 506.19 | 60.03 |
| purrdiction | 32 | 60 | 1024 | 170 | 0 | server | off | 2 | 19.13 | 6.86 | 16.67 | 73.89 | 304.65 | ~36971.84 | 61460.41 | 0.00 | unavailable | 16198.05 | 271.39 | 60.02 |
| purrdiction | 64 | 60 | 256 | 170 | 0 | client | off | 2 | 8.94 | 14.07 | 16.67 | 26.17 | 226.05 | ~147214.09 | 233239.62 | 217876.61 | unavailable | 8.15 | 159.89 | 60.01 |
| purrdiction | 64 | 60 | 256 | 170 | 0 | server | off | 2 | 18.65 | 7.21 | 16.67 | 31.36 | 237.01 | ~42562.07 | 15363.96 | 0.00 | unavailable | 10233.25 | 521.66 | 60.01 |
| purrdiction | 64 | 60 | 1024 | 170 | 0 | client | off | 2 | 28.63 | 43.73 | 16.67 | 104.71 | 339.05 | ~18477.41 | 933279.89 | 871820.34 | unavailable | 8.46 | 518.33 | 60.02 |
| purrdiction | 64 | 60 | 1024 | 170 | 0 | server | off | 2 | 32.31 | 13.12 | 16.67 | 95.86 | 317.56 | ~128929.63 | 61463.27 | 0.00 | unavailable | 33173.05 | 541.39 | 60.02 |
| quantum | 8 | 60 | 256 | 170 | - | client | off | 2 | 9.21 | 10.17 | 16.67 | 6.32 | 143.69 | ~2966.75 | 89509.31 | 74145.77 | 11.80 | 9.82 | 6.54 | 60.01 |
| quantum | 8 | 60 | 1024 | 170 | - | client | off | 2 | 16.30 | 16.78 | 16.67 | 8.69 | 146.46 | ~2830.60 | 323185.58 | 261731.13 | 10.17 | 9.80 | 6.53 | 60.01 |
| quantum | 16 | 60 | 256 | 170 | - | client | off | 2 | 7.50 | 9.57 | 16.67 | 6.43 | 143.75 | ~2676.88 | 81795.42 | 66430.57 | 10.37 | 9.82 | 8.27 | 60.02 |
| quantum | 16 | 60 | 1024 | 170 | - | client | off | 2 | 14.59 | 17.37 | 16.67 | 6.29 | 143.96 | ~2702.53 | 321008.18 | 259552.95 | 10.24 | 9.84 | 8.27 | 60.01 |
| quantum | 32 | 60 | 256 | 170 | - | client | off | 2 | 7.61 | 10.85 | 16.67 | 5.55 | 143.01 | ~2817.65 | 81705.49 | 66342.15 | 10.40 | 9.81 | 11.91 | 60.01 |
| quantum | 32 | 60 | 1024 | 170 | - | client | off | 2 | 14.62 | 17.73 | 16.67 | 5.65 | 143.37 | ~5353.85 | 319631.11 | 258177.08 | 10.29 | 9.83 | 11.92 | 60.01 |
| quantum | 64 | 60 | 256 | 170 | - | client | off | 2 | 7.22 | 9.65 | 16.67 | 5.28 | 143.05 | ~5314.73 | 80436.85 | 65073.65 | 10.29 | 9.82 | 19.12 | 60.01 |
| quantum | 64 | 60 | 1024 | 170 | - | client | off | 2 | 14.18 | 19.46 | 16.67 | 5.33 | 143.37 | ~1576.38 | 318999.33 | 257535.15 | 10.34 | 9.83 | 19.13 | 60.02 |

## Client prediction (Full prediction)

Each adapter counts replays differently. The ratio averages replay calls divided by forward calls per client. Unconfirmed ticks measure the average prediction lead. Input delay is sampled at the end of the window. Input → screen p50 measures client wall-clock ms from input poll until the local actor reflects it in LateUpdate; remote gap/Hz measure how often each remote player receives a fresh authoritative update in LateUpdate. A changing sequence number makes even held buttons a new input.

| Adapter | Workload | Clients | Hz | Objects | RTT ms | Loss % | Replays per forward call | Unconfirmed ticks | End input delay (ticks) | Input → screen p50 (ms) | Remote gap avg (ms) | Remote update Hz |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| fishnet | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | 20.07 | unavailable | unavailable | 0.24 | 16.72 | 59.80 |
| fishnet | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | 12.02 | unavailable | unavailable | 2.21 | 31.58 | 31.77 |
| fishnet | arena-v1 | 16 | 60 | 256 | 170.00 | 0.00 | 18.83 | unavailable | unavailable | 0.22 | 16.72 | 59.82 |
| fishnet | arena-v1 | 16 | 60 | 1024 | 170.00 | 0.00 | 18.10 | unavailable | unavailable | 1.75 | 26.08 | 40.40 |
| fishnet | arena-v1 | 32 | 60 | 256 | 170.00 | 0.00 | 18.90 | unavailable | unavailable | 0.22 | 16.74 | 59.75 |
| fishnet | arena-v1 | 32 | 60 | 1024 | 170.00 | 0.00 | 19.85 | unavailable | unavailable | 3.21 | 32.78 | 33.15 |
| fishnet | arena-v1 | 64 | 60 | 256 | 170.00 | 0.00 | 18.71 | unavailable | unavailable | 0.23 | 16.86 | 59.32 |
| framework | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | unavailable | 13.09 | 0.00 | 0.86 | 16.67 | 59.99 |
| framework | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | unavailable | 13.22 | 0.00 | 1.08 | 33.28 | 30.05 |
| framework | arena-v1 | 16 | 60 | 256 | 170.00 | 0.00 | unavailable | 13.03 | 0.00 | 0.76 | 16.67 | 59.98 |
| framework | arena-v1 | 16 | 60 | 1024 | 170.00 | 0.00 | unavailable | 13.23 | 0.00 | 2.06 | 26.44 | 41.60 |
| framework | arena-v1 | 32 | 60 | 256 | 170.00 | 0.00 | unavailable | 13.06 | 0.00 | 0.76 | 16.70 | 59.89 |
| framework | arena-v1 | 32 | 60 | 1024 | 170.00 | 0.00 | unavailable | 13.14 | 0.00 | 2.16 | 26.49 | 40.89 |
| framework | arena-v1 | 64 | 60 | 256 | 170.00 | 0.00 | unavailable | 13.27 | 0.00 | 0.74 | 16.70 | 59.87 |
| framework | arena-v1 | 64 | 60 | 1024 | 170.00 | 0.00 | unavailable | 13.41 | 0.00 | 1.85 | 25.57 | 42.44 |
| framework-search | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | unavailable | 13.37 | 0.00 | 1.10 | 16.67 | 59.97 |
| framework-search | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | unavailable | 13.16 | 0.00 | 2.03 | 33.34 | 30.00 |
| framework-search | arena-v1 | 16 | 60 | 256 | 170.00 | 0.00 | unavailable | 13.27 | 0.00 | 0.94 | 16.75 | 59.72 |
| framework-search | arena-v1 | 16 | 60 | 1024 | 170.00 | 0.00 | unavailable | 13.50 | 0.00 | 2.37 | 26.22 | 41.68 |
| framework-search | arena-v1 | 32 | 60 | 256 | 170.00 | 0.00 | unavailable | 13.14 | 0.00 | 0.92 | 16.68 | 59.94 |
| framework-search | arena-v1 | 32 | 60 | 1024 | 170.00 | 0.00 | unavailable | 13.40 | 0.00 | 2.15 | 27.93 | 38.44 |
| framework-search | arena-v1 | 64 | 60 | 256 | 170.00 | 0.00 | unavailable | 12.95 | 0.00 | 0.92 | 16.79 | 59.58 |
| framework-search | arena-v1 | 64 | 60 | 1024 | 170.00 | 0.00 | unavailable | 13.32 | 0.00 | 2.12 | 26.69 | 40.44 |
| fusion | arena-v1 | 8 | 60 | 256 | 170.00 | - | 3.47 | unavailable | unavailable | 0.14 | 63.49 | 15.76 |
| fusion | arena-v1 | 8 | 60 | 1024 | 170.00 | - | 1.61 | unavailable | unavailable | 0.31 | 262.92 | 3.80 |
| fusion | arena-v1 | 16 | 60 | 256 | 170.00 | - | 3.38 | unavailable | unavailable | 0.12 | 64.46 | 15.51 |
| fusion | arena-v1 | 16 | 60 | 1024 | 170.00 | - | 1.63 | unavailable | unavailable | 0.31 | 253.96 | 3.94 |
| fusion | arena-v1 | 32 | 60 | 256 | 170.00 | - | 3.43 | unavailable | unavailable | 0.13 | 65.20 | 15.34 |
| fusion | arena-v1 | 32 | 60 | 1024 | 170.00 | - | 1.60 | unavailable | unavailable | 0.32 | 267.71 | 3.74 |
| fusion | arena-v1 | 64 | 60 | 256 | 170.00 | - | 3.43 | unavailable | unavailable | 0.14 | 65.93 | 15.17 |
| fusion | arena-v1 | 64 | 60 | 1024 | 170.00 | - | 1.54 | unavailable | unavailable | 0.32 | 290.54 | 3.44 |
| purrdiction | arena-v1 | 8 | 60 | 256 | 170.00 | 0.00 | 13.69 | unavailable | unavailable | 1.50 | 16.83 | 59.42 |
| purrdiction | arena-v1 | 8 | 60 | 1024 | 170.00 | 0.00 | 13.79 | unavailable | unavailable | 5.13 | 16.86 | 59.31 |
| purrdiction | arena-v1 | 16 | 60 | 256 | 170.00 | 0.00 | 13.78 | unavailable | unavailable | 1.21 | 16.93 | 59.10 |
| purrdiction | arena-v1 | 16 | 60 | 1024 | 170.00 | 0.00 | 13.27 | unavailable | unavailable | 4.28 | 16.80 | 59.55 |
| purrdiction | arena-v1 | 32 | 60 | 256 | 170.00 | 0.00 | 14.10 | unavailable | unavailable | 1.30 | 16.78 | 59.59 |
| purrdiction | arena-v1 | 32 | 60 | 1024 | 170.00 | 0.00 | 13.84 | unavailable | unavailable | 4.56 | 16.83 | 59.44 |
| purrdiction | arena-v1 | 64 | 60 | 256 | 170.00 | 0.00 | 14.18 | unavailable | unavailable | 1.24 | 16.82 | 59.51 |
| purrdiction | arena-v1 | 64 | 60 | 1024 | 170.00 | 0.00 | 14.19 | unavailable | unavailable | 4.39 | 16.97 | 59.05 |
| quantum | arena-v1 | 8 | 60 | 256 | 170.00 | - | 4.83 | 11.80 | 4.19 | 70.24 | 34.71 | 29.90 |
| quantum | arena-v1 | 8 | 60 | 1024 | 170.00 | - | 4.26 | 10.17 | 3.00 | 50.81 | 27.11 | 37.10 |
| quantum | arena-v1 | 16 | 60 | 256 | 170.00 | - | 4.32 | 10.37 | 3.00 | 50.37 | 29.11 | 35.10 |
| quantum | arena-v1 | 16 | 60 | 1024 | 170.00 | - | 4.22 | 10.24 | 3.00 | 50.73 | 27.53 | 36.72 |
| quantum | arena-v1 | 32 | 60 | 256 | 170.00 | - | 4.32 | 10.40 | 3.00 | 50.38 | 28.99 | 35.06 |
| quantum | arena-v1 | 32 | 60 | 1024 | 170.00 | - | 4.20 | 10.29 | 3.00 | 50.73 | 27.57 | 36.70 |
| quantum | arena-v1 | 64 | 60 | 256 | 170.00 | - | 4.24 | 10.29 | 3.00 | 50.35 | 28.28 | 35.96 |
| quantum | arena-v1 | 64 | 60 | 1024 | 170.00 | - | 4.19 | 10.34 | 3.00 | 50.71 | 28.44 | 35.80 |

## Adapter semantics

- **fishnet**: state forwarding enabled: a client simulates and replays every object. Replay classification: ReplicateState.ContainsReplayed.
- **framework**: deterministic world prediction and rollback for every object; inputs on the wire. Replay classification: unavailable: this Framework build does not expose replayed ticks.
- **framework-search**: deterministic world prediction and rollback for every object; inputs on the wire. Replay classification: unavailable: this Framework build does not expose replayed ticks.
- **fusion**: Server mode with NetworkRunner.SetIsSimulated on every proxy: a client predicts and re-simulates every object. Replay classification: NetworkRunner.IsResimulation.
- **purrdiction**: FullPrediction for every object; world rollback. Replay classification: PredictionManager.isReplaying (verified + gap + speculative); diagnosticJson separates passes.
- **quantum**: deterministic world prediction and rollback for every object; inputs on the wire. Replay classification: a simulated tick no newer than one simulated before, verified or predicted.

## PurrDiction work counters

Existing per-world counters are read outside CPU timing, including release runs with detailed diagnostics off. Client peers are averaged before repeat medians. These describe work; CPU scores are not normalized.

Prepared delta frames/section bits include bodies replaced before sending. State/input sections exclude full frames and trailing event sections. Frame body bytes are before RPC compression, headers and fragmentation; they are not wire bandwidth. Start/end snapshots and lead-adjustment counters remain in raw JSON.

| Policy | Clients | Hz | Objects | Role | Prepared deltas/s | Prepared state kbit/s | Prepared input kbit/s | Frame body KiB/s | Received frames/s | Input sends/s |
|---|---:|---:|---:|---|---:|---:|---:|---:|---:|---:|
| purrdiction | 8 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.01 | 60.01 |
| purrdiction | 8 | 60 | 256 | server | 480.08 | 10368.33 | 168.37 | 1288.48 | 0.00 | 0.00 |
| purrdiction | 8 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.03 | 59.99 |
| purrdiction | 8 | 60 | 1024 | server | 480.12 | 42261.36 | 169.40 | 5181.79 | 0.00 | 0.00 |
| purrdiction | 16 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.02 | 60.02 |
| purrdiction | 16 | 60 | 256 | server | 960.21 | 21192.89 | 665.68 | 2672.80 | 0.00 | 0.00 |
| purrdiction | 16 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.03 | 60.02 |
| purrdiction | 16 | 60 | 1024 | server | 960.25 | 84679.99 | 665.84 | 10422.70 | 0.00 | 0.00 |
| purrdiction | 32 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.01 | 60.02 |
| purrdiction | 32 | 60 | 256 | server | 1920.42 | 43179.27 | 2566.21 | 5593.20 | 0.00 | 0.00 |
| purrdiction | 32 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.02 | 60.03 |
| purrdiction | 32 | 60 | 1024 | server | 1920.64 | 169922.30 | 2607.24 | 21069.75 | 0.00 | 0.00 |
| purrdiction | 64 | 60 | 256 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.01 | 60.01 |
| purrdiction | 64 | 60 | 256 | server | 3840.99 | 90172.29 | 9874.39 | 12230.81 | 0.00 | 0.00 |
| purrdiction | 64 | 60 | 1024 | client | 0.00 | 0.00 | 0.00 | 0.00 | 60.03 | 60.02 |
| purrdiction | 64 | 60 | 1024 | server | 3841.45 | 344147.84 | 10203.44 | 43273.85 | 0.00 | 0.00 |

## Incomplete cases

- fishnet, 64 clients, 1024 objects, case 17: Case timeout (client-1: The fight's end: Request timeout)
- fishnet, 64 clients, 1024 objects, case 22: Case timeout (client-1: The fight's end: Request timeout)

Raw JSON contains per-peer counters, exact final state, responsiveness timings, native PurrDiction pass telemetry and build/source provenance. Validation happens after timing and requires every final state to equal server authority. This does not measure visual correction quality, physics interactions, or history growth under long latency.
