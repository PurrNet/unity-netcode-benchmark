#!/usr/bin/env python3
"""Render PurrNet Cheetah promotional PNG/SVG charts from docs/prediction/latest.json.

Matches the visual language of render-promo.py (1920x1080 dark canvas, PurrNet logo,
coral-orange highlight, slate-grey competitors, hatched bars for overloaded cases).

Usage:
  python .github/scripts/render-prediction-promo.py
"""
import argparse
import json
import math
import re
from pathlib import Path

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib import font_manager, ticker
from matplotlib.lines import Line2D
from matplotlib.patches import FancyBboxPatch
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
LOGO = ROOT / "docs/promo/assets/purrnet-logo-orange.png"

BG = "#111417"
INK = "#f5f2ea"
MUTED = "#adb4bb"
GRID = "#343d45"
ORANGE = "#ff854c"
OTHER = "#8b9298"
OTHER_LIGHT = "#c2c8ce"
OTHER_DIM = "#6a7279"
W, H = 1920, 1080

NAMES = {
    "framework": "PurrNet Cheetah",
    "quantum": "Photon Quantum",
    "fusion": "Photon Fusion",
    "purrdiction": "PurrDiction",
    "fishnet": "FishNet",
}


def setup_fonts(family=None):
    for name in ("segoeui.ttf", "segoeuib.ttf", "seguisb.ttf"):
        path = Path("C:/Windows/Fonts") / name
        if path.exists():
            font_manager.fontManager.addfont(str(path))
    family = family or ("Segoe UI" if Path("C:/Windows/Fonts/segoeui.ttf").exists() else "DejaVu Sans")
    plt.rcParams.update({
        "font.family": family,
        "font.size": 14,
        "text.color": INK,
        "axes.labelcolor": MUTED,
        "xtick.color": MUTED,
        "ytick.color": MUTED,
        "svg.fonttype": "path",
        "svg.hashsalt": "purrnet-cheetah-promo",
    })


def text(fig, x, y, s, size=16, color=INK, weight="normal", **kwargs):
    item = fig.text(x / W, 1 - y / H, s, fontsize=size, color=color,
                    weight=weight, va="top", **kwargs)
    if kwargs.get("ha") != "right":
        width = item.get_window_extent(fig.canvas.get_renderer()).width
        available = 1816 - x
        if width > available:
            item.set_fontsize(size * available / width)
    return item


def line(fig, x1, y1, x2, y2, color=GRID):
    fig.add_artist(Line2D([x1 / W, x2 / W], [1 - y1 / H, 1 - y2 / H],
                          transform=fig.transFigure, color=color, linewidth=0.8))


def draw_chrome(fig, title, takeaway, kicker, subtitle, note, method, footer, date):
    with Image.open(LOGO) as source:
        logo = source.convert("RGBA")
    logo_height = 66
    logo_width = logo_height * logo.width / logo.height
    logo_ax = fig.add_axes([104 / W, 1 - 111 / H, logo_width / W, logo_height / H])
    logo_ax.imshow(logo, interpolation="lanczos")
    logo_ax.set_axis_off()
    text(fig, 185, 62, "PurrNet", 21, color=INK, weight="bold")
    text(fig, 373, 72, "Unity prediction benchmark", 13, color=MUTED)
    text(fig, 1816, 72, date, 13, color=MUTED, ha="right")
    line(fig, 104, 120, 1816, 120)
    text(fig, 102, 162, title, 35, weight="bold")
    text(fig, 104, 240, takeaway, 18, color=ORANGE)
    text(fig, 104, 293, kicker, 13, color=MUTED)
    text(fig, 104, 359, subtitle, 13, color=MUTED)
    if note:
        text(fig, 104, 861, note, 12, color=MUTED)
    if method:
        text(fig, 104, 900, method, 12, color=MUTED)
    line(fig, 104, 950, 1816, 950)
    text(fig, 104, 975, footer, 12, color=MUTED)


def axis_range(values, minimum, step):
    largest = max(values)
    if largest <= minimum:
        return minimum, step
    rough = largest / 4
    scale = 10 ** math.floor(math.log10(rough))
    step = next(x for x in (1, 2, 2.5, 5, 10) if x * scale >= rough) * scale
    return math.ceil(largest * 1.12 / step) * step, step


def draw_bar_card(card, date, out):
    fig = plt.figure(figsize=(16, 9), dpi=120, facecolor=BG)
    draw_chrome(fig, card["title"], card["takeaway"], card["kicker"], card["subtitle"],
                card["note"], card["method"], card["footer"], date)

    plot_left, plot_width = 560, 1106
    ax = fig.add_axes([plot_left / W, 1 - 804 / H, plot_width / W, 384 / H], facecolor=BG)
    rows = sorted(card["rows"], key=lambda r: (1 if r.get("overloaded") else 0, r["value"]) if card.get("healthy_first") else r["value"])
    ax.set_xlim(0, card["axis_max"])
    ax.set_ylim(-0.5, len(rows) - 0.5)
    ax.invert_yaxis()
    ax.set_axisbelow(True)
    ax.xaxis.set_major_locator(ticker.MultipleLocator(card["tick_step"]))
    ax.xaxis.set_major_formatter(ticker.StrMethodFormatter("{x:g}"))
    ax.xaxis.grid(True, color=GRID, linewidth=0.7)
    ax.tick_params(axis="x", length=0, labelsize=12, pad=12)
    ax.set_yticks([])
    for spine in ax.spines.values():
        spine.set_visible(False)

    bar_h = min(0.46, 0.44 * max(len(rows), 3) / max(len(rows), 3))
    for i, row in enumerate(rows):
        is_cheetah = row["solution"] == "framework"
        color = ORANGE if is_cheetah else OTHER
        over = row.get("overloaded", False)
        ax.barh(i, row["value"], height=bar_h, color=color, zorder=3,
                alpha=0.40 if over else 1.0,
                hatch="///" if over else None,
                edgecolor=color if over else "none", linewidth=0)
        label = row["label"]
        label_item = ax.text(
            (104 - plot_left) / plot_width * card["axis_max"], i, label,
            ha="left", va="center",
            color=color if is_cheetah else INK,
            fontsize=16, weight="bold" if is_cheetah else "normal",
        )
        label_width = label_item.get_window_extent(fig.canvas.get_renderer()).width
        if label_width > plot_left - 128:
            label_item.set_fontsize(16 * (plot_left - 128) / label_width)
        val_text = row.get("value_text") or card["value_format"].format(row["value"])
        ax.text(
            row["value"] + 0.014 * card["axis_max"], i, val_text,
            va="center", fontsize=16,
            color=color if is_cheetah else INK,
            weight="bold" if is_cheetah else "normal",
            clip_on=False,
            bbox={"facecolor": BG, "edgecolor": "none", "pad": 2},
        )

    fig.savefig(out / f'{card["slug"]}.png', dpi=120, facecolor=BG)
    fig.savefig(out / f'{card["slug"]}.svg', facecolor=BG)
    plt.close(fig)


def draw_scaling_card(card, date, out):
    fig = plt.figure(figsize=(16, 9), dpi=120, facecolor=BG)
    draw_chrome(fig, card["title"], card["takeaway"], card["kicker"], card["subtitle"],
                card["note"], card["method"], card["footer"], date)

    plot_left, plot_width = 160, 1430
    ax = fig.add_axes([plot_left / W, 1 - 804 / H, plot_width / W, 384 / H], facecolor=BG)
    xs = card["clients"]
    ax.set_xlim(xs[0] - 2, xs[-1] + 2)
    ax.set_ylim(0, card["axis_max"])
    ax.set_xticks(xs)
    ax.set_xticklabels([f"{c} players" for c in xs])
    ax.yaxis.set_major_locator(ticker.MultipleLocator(card["tick_step"]))
    ax.yaxis.set_major_formatter(ticker.StrMethodFormatter(card["y_fmt"]))
    ax.yaxis.grid(True, color=GRID, linewidth=0.7)
    ax.xaxis.grid(True, color=GRID, linewidth=0.5, alpha=0.5)
    ax.set_axisbelow(True)
    ax.tick_params(axis="both", length=0, labelsize=12, pad=12)
    for spine in ax.spines.values():
        spine.set_visible(False)

    styles = {
        "framework": dict(color=ORANGE, lw=3.8, ls="-", marker="o", ms=9, zorder=5),
        "fusion": dict(color=OTHER_LIGHT, lw=2.3, ls="--", marker="s", ms=7, zorder=4),
        "purrdiction": dict(color=OTHER, lw=2.3, ls="-", marker="^", ms=7.5, zorder=3),
        "fishnet": dict(color="#9ba3aa", lw=2.1, ls=":", marker="D", ms=6.5, zorder=2),
    }

    for series in card["series"]:
        sol = series["solution"]
        st = styles[sol]
        pts = [(x, y) for x, y in zip(xs, series["values"]) if y is not None]
        if not pts:
            continue
        px, py = zip(*pts)
        ax.plot(px, py, **st)
        lx, ly = pts[-1]
        is_cheetah = sol == "framework"
        dy = series.get("label_dy", 0.0)
        ax.text(
            lx + 1.8, ly + dy, series["end_label"],
            va="center", ha="left",
            fontsize=14 if is_cheetah else 13,
            weight="bold" if is_cheetah else "normal",
            color=ORANGE if is_cheetah else st["color"],
            clip_on=False,
        )

    fig.savefig(out / f'{card["slug"]}.png', dpi=120, facecolor=BG)
    fig.savefig(out / f'{card["slug"]}.svg', facecolor=BG)
    plt.close(fig)


def draw_overview_card(card, date, out):
    fig = plt.figure(figsize=(16, 9), dpi=120, facecolor=BG)
    draw_chrome(fig, card["title"], card["takeaway"], card["kicker"], "",
                card["note"], card["method"], card["footer"], date)

    panel_w, panel_h = 842, 232
    positions = [
        (104, 344), (974, 344),
        (104, 598), (974, 598),
    ]
    for panel, (px, py) in zip(card["panels"], positions):
        bg_ax = fig.add_axes([px / W, 1 - (py + panel_h) / H, panel_w / W, panel_h / H])
        bg_ax.set_xlim(0, 1)
        bg_ax.set_ylim(0, 1)
        bg_ax.axis("off")
        bg_ax.add_patch(FancyBboxPatch(
            (0.004, 0.012), 0.992, 0.976,
            boxstyle="round,pad=0,rounding_size=0.032",
            facecolor="#171b20", edgecolor="#283038", linewidth=1.1,
        ))
        text(fig, px + 24, py + 18, panel["title"], 15, color=INK, weight="bold")
        text(fig, px + panel_w - 24, py + 21, panel["unit"], 11, color=MUTED, ha="right")

        rows = panel["rows"]
        has_foot = bool(panel.get("footnote"))
        ax_top = py + 58
        ax_bottom = py + panel_h - (36 if has_foot else 18)
        ax_left = px + 228
        ax_w = panel_w - 228 - 132
        ax = fig.add_axes([ax_left / W, 1 - ax_bottom / H, ax_w / W, (ax_bottom - ax_top) / H], facecolor="#171b20")
        ax.set_xlim(0, panel["axis_max"])
        ax.set_ylim(-0.5, len(rows) - 0.5)
        ax.invert_yaxis()
        ax.set_axisbelow(True)
        ax.xaxis.set_major_locator(ticker.MultipleLocator(panel["tick_step"]))
        ax.xaxis.grid(True, color="#252c34", linewidth=0.7)
        ax.set_xticks([])
        ax.set_yticks([])
        for spine in ax.spines.values():
            spine.set_visible(False)

        bar_h = 0.52 if len(rows) >= 4 else (0.46 if len(rows) == 3 else 0.40)
        for i, row in enumerate(rows):
            is_cheetah = row["solution"] == "framework"
            color = ORANGE if is_cheetah else OTHER
            over = row.get("overloaded", False)
            val = row["value"]
            draw_val = max(val, panel["axis_max"] * 0.012)
            ax.barh(i, draw_val, height=bar_h, color=color, zorder=3,
                    alpha=0.38 if over else 1.0,
                    hatch="///" if over else None,
                    edgecolor=color if over else "none", linewidth=0)
            ax.text(
                (px + 24 - ax_left) / ax_w * panel["axis_max"], i, row["label"],
                ha="left", va="center",
                color=ORANGE if is_cheetah else INK,
                fontsize=12.5, weight="bold" if is_cheetah else "normal",
                clip_on=False,
            )
            ax.text(
                draw_val + 0.025 * panel["axis_max"], i, row["value_text"],
                ha="left", va="center",
                color=ORANGE if is_cheetah else INK,
                fontsize=12.5, weight="bold" if is_cheetah else "normal",
                clip_on=False,
            )
        if has_foot:
            text(fig, px + 24, py + panel_h - 27, panel["footnote"], 10.5, color=MUTED)

    fig.savefig(out / f'{card["slug"]}.png', dpi=120, facecolor=BG)
    fig.savefig(out / f'{card["slug"]}.svg', facecolor=BG)
    plt.close(fig)


def is_row_overloaded(r):
    if not r:
        return False
    if r.get("arenaTicksPerSecond") is not None and r["arenaTicksPerSecond"] < r["tickRate"] * 0.95:
        return True
    if r.get("p95FrameMs") is not None and r["p95FrameMs"] > 25:
        return True
    return False


def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--source", type=Path, default=ROOT / "docs/prediction/latest.json")
    ap.add_argument("--out", type=Path, default=ROOT / "docs/promo/prediction")
    args = ap.parse_args()

    setup_fonts()
    data = json.loads(args.source.read_text(encoding="utf-8"))
    args.out.mkdir(parents=True, exist_ok=True)

    meta = data.get("meta") or {}
    versions = data.get("versions") or {}
    date = (data.get("rendered") or "2026-12-15")[:10]
    cpu_model = re.sub(r"\s+\d+-Core Processor$", "", meta.get("cpuModel") or "AMD EPYC 9R14")
    unity_ver = meta.get("unityVersion") or "6000.5.4f1"
    backend = meta.get("scriptingBackend") or "IL2CPP"
    footer = f"{cpu_model} server, Unity {unity_ver} ({backend}), release build, 60 fps cap, 2 repeats median"

    def find(sol, clients, objects, role):
        for g in data["groups"]:
            if g["solution"] == sol and g["clients"] == clients and g["objects"] == objects and g["role"] == role:
                return g
        return None

    def case_overloaded(sol, clients, objects):
        return is_row_overloaded(find(sol, clients, objects, "client")) or is_row_overloaded(find(sol, clients, objects, "server"))

    def label_for(sol, overloaded=False):
        name = NAMES[sol]
        ver = versions.get(sol, "")
        if sol == "framework" and ver:
            name = f"{name} {ver}"
        return name + ("*" if overloaded else "")

    def pct_lower(val, other):
        return round((1 - val / other) * 100)

    # 1. Client CPU (64 players, 1,024 actors)
    c64 = {s: find(s, 64, 1024, "client") for s in ("framework", "quantum", "fusion", "purrdiction")}
    rows = []
    for s in ("framework", "quantum", "fusion", "purrdiction"):
        r = c64[s]
        if r and r.get("cpuPercent") is not None:
            over = case_overloaded(s, 64, 1024)
            rows.append(dict(solution=s, label=label_for(s, over), value=r["cpuPercent"], overloaded=over))
    axis_max, step = axis_range([r["value"] for r in rows], 35, 10)
    draw_bar_card(dict(
        slug="01-client-cpu",
        title="Client CPU at 64 players",
        takeaway=(f"PurrNet Cheetah used {pct_lower(c64['framework']['cpuPercent'], c64['quantum']['cpuPercent'])}% less client CPU "
                  f"than Photon Quantum and {pct_lower(c64['framework']['cpuPercent'], c64['purrdiction']['cpuPercent'])}% less than PurrDiction."),
        kicker="Arena · 1,024 predicted actors · 64 players · 60 Hz · 170 ms RTT",
        subtitle="Whole-process client CPU, % of one core, lower is better",
        rows=rows, axis_max=axis_max, tick_step=step, value_format="{:.1f}%",
        note="* Photon Fusion: server fell behind (44.0 ms frame p95) and remote actors updated at 3.3 Hz. FishNet timed out at 64 players / 1,024 actors.",
        method="Full prediction (every client simulates all 1,024 actors) validated by exact server state hash. 4 clients per 4-core runner, 15 s windows.",
        footer=footer,
    ), date, args.out)

    # 2. Authoritative Server CPU (64 players, 1,024 actors)
    s64 = {s: find(s, 64, 1024, "server") for s in ("framework", "fusion", "purrdiction")}
    rows = []
    for s in ("framework", "fusion", "purrdiction"):
        r = s64[s]
        if r and r.get("cpuPercent") is not None:
            over = case_overloaded(s, 64, 1024)
            rows.append(dict(solution=s, label=label_for(s, over), value=r["cpuPercent"], overloaded=over))
    axis_max, step = axis_range([r["value"] for r in rows], 40, 10)
    draw_bar_card(dict(
        slug="02-server-cpu",
        title="Authoritative server CPU",
        takeaway=(f"PurrNet Cheetah used {pct_lower(s64['framework']['cpuPercent'], s64['fusion']['cpuPercent'])}% less server CPU "
                  f"than Photon Fusion and {pct_lower(s64['framework']['cpuPercent'], s64['purrdiction']['cpuPercent'])}% less than PurrDiction."),
        kicker="Arena · 1,024 actors · 64 players · 60 Hz · 170 ms RTT",
        subtitle="Whole-process server CPU, % of one core, lower is better",
        rows=rows, axis_max=axis_max, tick_step=step, value_format="{:.1f}%",
        note="* Photon Fusion: server frame p95 hit 44.0 ms. Photon Quantum has no authoritative game server (input relay). FishNet timed out at 64 players.",
        method="Dedicated Linux server on AWS bench-server; identical deterministic arena grid logic across all adapters.",
        footer=footer,
    ), date, args.out)

    # 3. Client Bandwidth (64 players, 1,024 actors — input-sync total down+up)
    fw_down = c64["framework"]["downloadBytesPerSecond"] / 1024
    fw_up = c64["framework"]["uploadBytesPerSecond"] / 1024
    q_down = c64["quantum"]["downloadBytesPerSecond"] / 1024
    q_up = c64["quantum"]["uploadBytesPerSecond"] / 1024
    pd_down = c64["purrdiction"]["downloadBytesPerSecond"] / 1024
    pd_up = c64["purrdiction"]["uploadBytesPerSecond"] / 1024
    fw_tot, q_tot, pd_tot = fw_down + fw_up, q_down + q_up, pd_down + pd_up
    rows = [
        dict(solution="framework", label=label_for("framework"), value=fw_tot, overloaded=False,
             value_text=f"{fw_tot:.1f} KiB/s  ({fw_down:.1f} down + {fw_up:.1f} up)"),
        dict(solution="quantum", label=label_for("quantum"), value=q_tot, overloaded=False,
             value_text=f"{q_tot:.1f} KiB/s  ({q_down:.1f} down + {q_up:.1f} up)"),
    ]
    draw_bar_card(dict(
        slug="03-client-bandwidth",
        title="Client bandwidth (input-sync)",
        takeaway=(f"PurrNet Cheetah used {pct_lower(fw_tot, q_tot)}% less total client bandwidth than Photon Quantum "
                  f"and {round(pd_tot / fw_tot)}× less than PurrDiction."),
        kicker="Arena · 1,024 actors · 64 players · 60 Hz · 170 ms RTT · UDP + IPv4 headers included",
        subtitle="Total client wire traffic (download + upload), KiB/s, lower is better",
        rows=rows, axis_max=45, tick_step=10, value_format="{:.1f}",
        note=f"Off-scale state-sync peers at 64 players: PurrDiction used {pd_tot:.0f} KiB/s ({pd_down:.0f} down + {pd_up:.1f} up); FishNet exceeded 3,000 KiB/s at 32 players and timed out at 64.",
        method="Photon Fusion runs through Photon Cloud without link byte counters. PurrNet Cheetah v0.15.1 (Protocol 30) includes per-tick 64-bit world hashes.",
        footer=footer,
    ), date, args.out)

    # 4. Server GC Allocation (64 players, 1,024 actors)
    rows = []
    for s in ("framework", "purrdiction", "fusion"):
        r = s64[s]
        if r and r.get("gcBytesPerSecond") is not None:
            over = case_overloaded(s, 64, 1024)
            rows.append(dict(solution=s, label=label_for(s, over), value=r["gcBytesPerSecond"] / 1024, overloaded=over))
    fw_gc = s64["framework"]["gcBytesPerSecond"] / 1024
    pd_gc = s64["purrdiction"]["gcBytesPerSecond"] / 1024
    fu_gc = s64["fusion"]["gcBytesPerSecond"] / 1024
    axis_max, step = axis_range([r["value"] for r in rows], 350, 100)
    draw_bar_card(dict(
        slug="04-server-gc",
        title="Server GC allocation",
        takeaway=(f"PurrNet Cheetah allocated >99% less server GC than PurrDiction ({round(pd_gc / fw_gc)}× less) "
                  f"and Photon Fusion ({round(fu_gc / fw_gc)}× less)."),
        kicker="Arena · 1,024 actors · 64 players · 60 Hz · 170 ms RTT",
        subtitle="Estimated server GC allocation rate, KiB/s, lower is better",
        rows=rows, axis_max=axis_max, tick_step=step, value_format="{:.1f}",
        note="* Photon Fusion: server frame p95 hit 44.0 ms. FishNet allocated ~325 MiB/s at 32 players and timed out at 64. Quantum has no game server.",
        method="PurrNet Cheetah executes simulation in native compiled code, keeping managed allocations under 1 KiB/s on both client and server.",
        footer=footer,
    ), date, args.out)

    # 5. Input-to-screen delay (64 players, 1,024 actors)
    rows = []
    for s in ("framework", "fusion", "purrdiction", "quantum"):
        r = c64[s]
        if r and r.get("inputToScreenP50Ms") is not None:
            over = case_overloaded(s, 64, 1024)
            hz_val = r.get("remoteUpdateHz")
            hz_str = f"{hz_val:.1f} Hz" if hz_val is not None and hz_val < 10 else (f"{round(hz_val)} Hz" if hz_val is not None else "")
            gap = r.get("remoteUpdateGapAvgMs")
            extra = f"  (remote auth: {gap:.0f} ms / {hz_str})" if gap is not None else ""
            rows.append(dict(
                solution=s, label=label_for(s, over), value=r["inputToScreenP50Ms"], overloaded=over,
                value_text=f"{r['inputToScreenP50Ms']:.1f} ms{extra}",
            ))
    draw_bar_card(dict(
        slug="05-responsiveness",
        title="Input-to-screen responsiveness",
        takeaway=(f"PurrNet Cheetah reacts in {c64['framework']['inputToScreenP50Ms']:.1f} ms "
                  f"vs Photon Quantum's {c64['quantum']['inputToScreenP50Ms']:.1f} ms — without Fusion's 3.3 Hz remote stalls."),
        kicker="Arena · 1,024 actors · 64 players · 60 Hz · 170 ms RTT",
        subtitle="Median client wall-clock delay from input poll to visible local actor reaction (ms), lower is better",
        rows=rows, healthy_first=True, axis_max=82, tick_step=10, value_format="{:.1f} ms",
        note="* Photon Fusion: server frame p95 hit 44.0 ms and remote actors only updated every 305 ms (3.3 Hz). FishNet timed out at 64 players.",
        method="Black-box Stopwatch measurement in LateUpdate across all adapters (same local clock, zero clock-skew). Quantum uses its default 3-tick input delay.",
        footer=footer,
    ), date, args.out)

    # 6. Server CPU scaling across 8 -> 16 -> 32 -> 64 players (1,024 actors)
    clients = [8, 16, 32, 64]
    def series_vals(sol):
        return [find(sol, c, 1024, "server")["cpuPercent"] if find(sol, c, 1024, "server") else None for c in clients]
    fw_s = series_vals("framework")
    fu_s = series_vals("fusion")
    pd_s = series_vals("purrdiction")
    fn_s = series_vals("fishnet")
    draw_scaling_card(dict(
        slug="06-server-scaling",
        title="Server CPU scaling (8 to 64 players)",
        takeaway=(f"From 8 to 64 players, PurrNet Cheetah stayed at {fw_s[0]:.1f}%–{fw_s[-1]:.1f}% of one core "
                  f"while FishNet hit {fn_s[2]:.0f}% at 32 players and timed out at 64."),
        kicker="Arena · 1,024 actors · 60 Hz · 170 ms RTT",
        subtitle="Whole-process server CPU, % of one core, lower is better",
        clients=clients,
        axis_max=130, tick_step=25, y_fmt="{x:g}%",
        series=[
            dict(solution="framework", values=fw_s, end_label=f"PurrNet Cheetah  {fw_s[-1]:.1f}%"),
            dict(solution="fusion", values=fu_s, end_label=f"Photon Fusion*  {fu_s[-1]:.1f}%", label_dy=-3.5),
            dict(solution="purrdiction", values=pd_s, end_label=f"PurrDiction  {pd_s[-1]:.1f}%", label_dy=3.5),
            dict(solution="fishnet", values=fn_s, end_label=f"FishNet  {fn_s[2]:.1f}% (timeout at 64)", label_dy=0),
        ],
        note="* Photon Fusion server fell behind 60 fps at 64 players (44.0 ms p95). Photon Quantum has no authoritative game server.",
        method="4 clients per GitHub runner connected over Tailscale to AWS bench-server; 15 s timed windows after 10 s warmup.",
        footer=footer,
    ), date, args.out)

    # 0. Single-image executive overview card (2x2 grid at 64 players, 1,024 actors)
    draw_overview_card(dict(
        slug="00-cheetah-overview",
        title="PurrNet Cheetah — 64-player full prediction",
        takeaway=(f"Lowest client CPU, server CPU, bandwidth, and memory at 1,024 predicted actors — with 0 ms input delay and < 1 KiB/s GC."),
        kicker="Arena · 1,024 actors · 64 players · 60 Hz · 170 ms RTT · lower is better",
        panels=[
            dict(
                title="Client CPU",
                unit="% of 1 core · lower is better",
                axis_max=34, tick_step=10,
                rows=[
                    dict(solution="framework", label="PurrNet Cheetah", value=c64["framework"]["cpuPercent"],
                         value_text=f"{c64['framework']['cpuPercent']:.1f}%"),
                    dict(solution="quantum", label="Photon Quantum", value=c64["quantum"]["cpuPercent"],
                         value_text=f"{c64['quantum']['cpuPercent']:.1f}%"),
                    dict(solution="purrdiction", label="PurrDiction", value=c64["purrdiction"]["cpuPercent"],
                         value_text=f"{c64['purrdiction']['cpuPercent']:.1f}%"),
                    dict(solution="fusion", label="Photon Fusion*", value=c64["fusion"]["cpuPercent"],
                         value_text=f"{c64['fusion']['cpuPercent']:.1f}%", overloaded=True),
                ],
                footnote="35% lower than Quantum · 68% lower than PurrDiction · FishNet timed out",
            ),
            dict(
                title="Authoritative server CPU",
                unit="% of 1 core · lower is better",
                axis_max=38, tick_step=10,
                rows=[
                    dict(solution="framework", label="PurrNet Cheetah", value=s64["framework"]["cpuPercent"],
                         value_text=f"{s64['framework']['cpuPercent']:.1f}%"),
                    dict(solution="purrdiction", label="PurrDiction", value=s64["purrdiction"]["cpuPercent"],
                         value_text=f"{s64['purrdiction']['cpuPercent']:.1f}%"),
                    dict(solution="fusion", label="Photon Fusion*", value=s64["fusion"]["cpuPercent"],
                         value_text=f"{s64['fusion']['cpuPercent']:.1f}%", overloaded=True),
                ],
                footnote="60% lower than Fusion* · 68% lower than PurrDiction · Quantum: relay only",
            ),
            dict(
                title="Client bandwidth (down + up)",
                unit="KiB/s · lower is better",
                axis_max=34, tick_step=10,
                rows=[
                    dict(solution="framework", label="PurrNet Cheetah", value=fw_tot,
                         value_text=f"{fw_tot:.1f} KiB/s"),
                    dict(solution="quantum", label="Photon Quantum", value=q_tot,
                         value_text=f"{q_tot:.1f} KiB/s"),
                ],
                footnote=f"47% lower than Quantum · State-sync: PurrDiction {pd_tot:.0f} KiB/s (34×) · Fusion: Photon Cloud",
            ),
            dict(
                title="Input-to-screen delay",
                unit="ms (p50) · lower is better",
                axis_max=58, tick_step=10,
                rows=[
                    dict(solution="framework", label="PurrNet Cheetah", value=c64["framework"]["inputToScreenP50Ms"],
                         value_text=f"{c64['framework']['inputToScreenP50Ms']:.1f} ms"),
                    dict(solution="purrdiction", label="PurrDiction", value=c64["purrdiction"]["inputToScreenP50Ms"],
                         value_text=f"{c64['purrdiction']['inputToScreenP50Ms']:.1f} ms"),
                    dict(solution="quantum", label="Photon Quantum", value=c64["quantum"]["inputToScreenP50Ms"],
                         value_text=f"{c64['quantum']['inputToScreenP50Ms']:.1f} ms"),
                    dict(solution="fusion", label="Photon Fusion*", value=c64["fusion"]["inputToScreenP50Ms"],
                         value_text=f"{c64['fusion']['inputToScreenP50Ms']:.1f} ms", overloaded=True),
                ],
                footnote="0 ticks input delay vs Quantum's 3 ticks (51 ms) · Fusion* remote actors stalled at 3.3 Hz",
            ),
        ],
        note="* Photon Fusion: server fell behind (44.0 ms p95) and remote actors updated at 3.3 Hz (305 ms gaps). FishNet timed out at 64 players / 1,024 actors.",
        method=f"PurrNet Cheetah {versions.get('framework', 'v0.15.1')} also led managed GC (0.8 KiB/s server, 0.9 KiB/s client) and heap (4.6 MiB client). Identical arena rules across all adapters.",
        footer=footer + " · purrnet.github.io/unity-netcode-benchmark/prediction/",
    ), date, args.out)

    print(f"Rendered 7 PurrNet Cheetah promo graphics (PNG + SVG) to {args.out}")


if __name__ == "__main__":
    main()
