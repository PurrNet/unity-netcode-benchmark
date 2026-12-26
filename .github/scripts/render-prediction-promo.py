#!/usr/bin/env python3
"""Render PurrNet Cheetah promotional PNG/SVG charts from docs/prediction/latest.json.

Matches the visual language of render-promo.py (1920x1080 dark canvas, PurrNet logo,
coral-orange highlight, hatched bars for overloaded cases) while showing all 5 solutions
and 8-64 player scaling curves without hiding any competitor.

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
PANEL_BG = "#161a1f"
PANEL_BORDER = "#272f37"
INK = "#f5f2ea"
MUTED = "#adb4bb"
DIM = "#757e87"
GRID = "#343d45"
ORANGE = "#ff854c"
OTHER = "#8b9298"
FAIL = "#f87171"
W, H = 1920, 1080

NAMES = {
    "framework": "PurrNet Cheetah",
    "quantum": "Photon Quantum",
    "fusion": "Photon Fusion",
    "purrdiction": "PurrDiction",
    "fishnet": "FishNet",
}

SOL_COLORS = {
    "framework": "#ff854c",
    "quantum": "#a78bfa",
    "fusion": "#f472b6",
    "purrdiction": "#34d399",
    "fishnet": "#60a5fa",
}

ORDER = ("framework", "quantum", "fusion", "purrdiction", "fishnet")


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
    text(fig, 102, 158, title, 34, weight="bold")
    text(fig, 104, 232, takeaway, 17.5, color=ORANGE)
    if kicker:
        text(fig, 104, 282, kicker, 12.5, color=MUTED)
    if subtitle:
        text(fig, 104, 344, subtitle, 12.5, color=MUTED)
    if note:
        text(fig, 104, 864, note, 11.5, color=MUTED)
    if method:
        text(fig, 104, 902, method, 11.5, color=MUTED)
    line(fig, 104, 950, 1816, 950)
    text(fig, 104, 974, footer, 11.5, color=MUTED)


def axis_range(values, minimum, step):
    largest = max(values)
    if largest <= minimum:
        return minimum, step
    rough = largest / 4
    scale = 10 ** math.floor(math.log10(rough))
    step = next(x for x in (1, 2, 2.5, 5, 10) if x * scale >= rough) * scale
    return math.ceil(largest * 1.12 / step) * step, step


def draw_bar_card(card, date, out):
    """Horizontal bar card showing all 5 solutions (numeric bars + explicit status rows)."""
    fig = plt.figure(figsize=(16, 9), dpi=120, facecolor=BG)
    draw_chrome(fig, card["title"], card["takeaway"], card["kicker"], card["subtitle"],
                card["note"], card["method"], card["footer"], date)

    plot_left, plot_width = 560, 1106
    ax = fig.add_axes([plot_left / W, 1 - 808 / H, plot_width / W, 404 / H], facecolor=BG)

    def sort_key(r):
        if r.get("status"):
            return (2, r.get("status_order", 0), 0)
        if card.get("healthy_first"):
            return (1 if r.get("overloaded") else 0, r["value"], 0)
        return (0, r["value"], 0)

    rows = sorted(card["rows"], key=sort_key)
    is_log = card.get("log", False)
    if is_log:
        ax.set_xscale("log")
        ax.set_xlim(card["axis_min"], card["axis_max"])
        ax.set_xticks(card["ticks"])
        ax.xaxis.set_major_formatter(ticker.FuncFormatter(card["tick_fmt"]))
        ax.xaxis.set_minor_locator(ticker.NullLocator())
    else:
        ax.set_xlim(0, card["axis_max"])
        ax.xaxis.set_major_locator(ticker.MultipleLocator(card["tick_step"]))
        ax.xaxis.set_major_formatter(ticker.StrMethodFormatter("{x:g}"))

    ax.set_ylim(-0.5, len(rows) - 0.5)
    ax.invert_yaxis()
    ax.set_axisbelow(True)
    ax.xaxis.grid(True, color=GRID, linewidth=0.7)
    ax.tick_params(axis="x", length=0, labelsize=12, pad=12)
    ax.set_yticks([])
    for spine in ax.spines.values():
        spine.set_visible(False)

    xmin, xmax = ax.get_xlim()
    def x_at_px(px):
        frac = (px - plot_left) / plot_width
        if is_log:
            return xmin * ((xmax / xmin) ** frac)
        return xmin + frac * (xmax - xmin)

    for i, row in enumerate(rows):
        is_cheetah = row["solution"] == "framework"
        status = row.get("status")
        over = row.get("overloaded", False)
        color = ORANGE if is_cheetah else OTHER
        label_color = ORANGE if is_cheetah else (DIM if status else INK)
        label_item = ax.text(
            x_at_px(104), i, row["label"],
            ha="left", va="center",
            color=label_color,
            fontsize=15.5, weight="bold" if is_cheetah else "normal",
            clip_on=False,
        )
        label_width = label_item.get_window_extent(fig.canvas.get_renderer()).width
        if label_width > plot_left - 128:
            label_item.set_fontsize(15.5 * (plot_left - 128) / label_width)

        if status:
            st_color = FAIL if row.get("failed") else DIM
            ax.text(
                x_at_px(plot_left + 12), i, status,
                ha="left", va="center", fontsize=14, style="italic",
                color=st_color, clip_on=False,
            )
            continue

        val = row["value"]
        clipped = row.get("clipped", False)
        draw_val = xmax * 0.80 if clipped else val
        ax.barh(i, draw_val, height=0.44, color=color, zorder=3,
                alpha=0.40 if over else 1.0,
                hatch="///" if over else None,
                edgecolor=color if over else "none", linewidth=0)
        if clipped:
            # Diagonal break slash near the right edge to show bar exceeds axis
            bx = draw_val * 0.91
            ax.plot([bx - xmax * 0.012, bx + xmax * 0.012], [i + 0.28, i - 0.28], color=BG, lw=4.5, zorder=5)
            ax.plot([bx + xmax * 0.008, bx + xmax * 0.032], [i + 0.28, i - 0.28], color=BG, lw=4.5, zorder=5)
        val_text = row.get("value_text") or card["value_format"].format(val)
        txt_x = draw_val + 0.014 * xmax
        ax.text(
            txt_x, i, val_text,
            va="center", fontsize=15.5,
            color=ORANGE if is_cheetah else INK,
            weight="bold" if is_cheetah else "normal",
            clip_on=False,
            bbox={"facecolor": BG, "edgecolor": "none", "pad": 2},
        )

    fig.savefig(out / f'{card["slug"]}.png', dpi=120, facecolor=BG)
    fig.savefig(out / f'{card["slug"]}.svg', facecolor=BG)
    plt.close(fig)


def draw_scaling_card(card, date, out):
    """Single-metric scaling chart across 8-64 players showing all 5 solutions."""
    fig = plt.figure(figsize=(16, 9), dpi=120, facecolor=BG)
    draw_chrome(fig, card["title"], card["takeaway"], card["kicker"], card["subtitle"],
                card["note"], card["method"], card["footer"], date)

    plot_left, plot_width = 160, 1380
    ax = fig.add_axes([plot_left / W, 1 - 806 / H, plot_width / W, 392 / H], facecolor=BG)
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

    for series in card["series"]:
        sol = series["solution"]
        col = SOL_COLORS[sol]
        is_cheetah = sol == "framework"
        pts = [(x, y) for x, y in zip(xs, series["values"]) if y is not None]
        if not pts:
            continue
        px, py = zip(*pts)
        ax.plot(px, py, color=col, lw=3.8 if is_cheetah else 2.4,
                ls="--" if series.get("dashed") else "-",
                marker="o", ms=9 if is_cheetah else 6.8,
                zorder=5 if is_cheetah else 3)
        if series.get("timeout_at"):
            tx = series["timeout_at"]
            ax.plot([px[-1], tx], [py[-1], py[-1]], color=FAIL, lw=1.6, ls=":", alpha=0.75, zorder=2)
            ax.plot(tx, py[-1], marker="x", ms=10, mew=2.4, color=FAIL, zorder=6)
            ax.text(tx + 1.6, py[-1], series["end_label"], va="center", ha="left",
                    fontsize=13, color=FAIL, clip_on=False)
        else:
            lx, ly = pts[-1]
            dy = series.get("label_dy", 0.0)
            ax.text(lx + 1.8, ly + dy, series["end_label"], va="center", ha="left",
                    fontsize=14 if is_cheetah else 13,
                    weight="bold" if is_cheetah else "normal",
                    color=col, clip_on=False)

    fig.savefig(out / f'{card["slug"]}.png', dpi=120, facecolor=BG)
    fig.savefig(out / f'{card["slug"]}.svg', facecolor=BG)
    plt.close(fig)


def draw_overview_scaling_card(card, date, out):
    """2x2 scaling overview across 8-64 players showing all 5 solutions with zero hidden competitors."""
    fig = plt.figure(figsize=(16, 9), dpi=120, facecolor=BG)
    draw_chrome(fig, card["title"], card["takeaway"], "", "",
                card["note"], card["method"], card["footer"], date)

    # Top legend bar showing all 5 solutions + timeout marker
    lx = 104
    ly = 285
    for sol in ORDER:
        col = SOL_COLORS[sol]
        is_cheetah = sol == "framework"
        fig.add_artist(Line2D(
            [lx / W, (lx + 24) / W], [1 - (ly + 9) / H, 1 - (ly + 9) / H],
            transform=fig.transFigure, color=col, linewidth=3.6 if is_cheetah else 2.4,
        ))
        label = f"{NAMES[sol]} {card['cheetah_ver']}" if is_cheetah else NAMES[sol]
        t = text(fig, lx + 32, ly, label, 12.5, color=col if is_cheetah else INK,
                 weight="bold" if is_cheetah else "normal")
        w_px = t.get_window_extent(fig.canvas.get_renderer()).width
        lx += int(w_px) + 56
    text(fig, 1816, ly, "× timed out  ·  * server fell behind 60 fps", 11.5, color=MUTED, ha="right")

    panel_w, panel_h = 842, 250
    positions = [
        (104, 326), (974, 326),
        (104, 594), (974, 594),
    ]
    xs = card["clients"]
    x_pos = list(range(len(xs)))  # Equal visual spacing for 8, 16, 32, 64

    for panel, (px, py) in zip(card["panels"], positions):
        bg_ax = fig.add_axes([px / W, 1 - (py + panel_h) / H, panel_w / W, panel_h / H])
        bg_ax.set_xlim(0, 1)
        bg_ax.set_ylim(0, 1)
        bg_ax.axis("off")
        bg_ax.add_patch(FancyBboxPatch(
            (0.004, 0.012), 0.992, 0.976,
            boxstyle="round,pad=0,rounding_size=0.030",
            facecolor=PANEL_BG, edgecolor=PANEL_BORDER, linewidth=1.1,
        ))
        text(fig, px + 22, py + 15, panel["title"], 14.5, color=INK, weight="bold")
        text(fig, px + panel_w - 22, py + 18, panel["unit"], 10.5, color=MUTED, ha="right")

        ax_left = px + 68
        ax_right = px + panel_w - 134
        ax_top = py + 50
        ax_bottom = py + panel_h - 56

        if panel.get("broken_top"):
            # Two stacked linear axes with a clean // break: top band for state-sync (off-scale), bottom band linear 0..ymax
            top_h = 44
            gap_h = 16
            ax_top_band = fig.add_axes(
                [ax_left / W, 1 - (ax_top + top_h) / H, (ax_right - ax_left) / W, top_h / H],
                facecolor=PANEL_BG,
            )
            ax = fig.add_axes(
                [ax_left / W, 1 - ax_bottom / H, (ax_right - ax_left) / W, (ax_bottom - (ax_top + top_h + gap_h)) / H],
                facecolor=PANEL_BG,
            )
            bt = panel["broken_top"]
            ax_top_band.set_ylim(bt["ymin"], bt["ymax"])
            ax_top_band.set_yticks(bt["ticks"])
            ax_top_band.yaxis.set_major_formatter(ticker.FuncFormatter(bt["tick_fmt"]))
            ax_top_band.set_xlim(-0.15, len(xs) - 0.85)
            ax_top_band.set_xticks([])
            ax_top_band.yaxis.grid(True, color="#252d36", linewidth=0.7)
            ax_top_band.xaxis.grid(True, color="#202730", linewidth=0.5)
            ax_top_band.set_axisbelow(True)
            ax_top_band.tick_params(axis="y", length=0, labelsize=9.5, pad=6, colors=MUTED)
            for spine in ax_top_band.spines.values():
                spine.set_visible(False)
            # Subtle dashed divider indicating axis break
            br_y = ax_top + top_h + gap_h * 0.5
            fig.add_artist(Line2D(
                [(ax_left - 8) / W, ax_right / W], [1 - br_y / H, 1 - br_y / H],
                transform=fig.transFigure, color=DIM, linewidth=0.9, linestyle=(0, (3, 3)),
            ))
            text(fig, ax_left - 24, br_y - 6, "//", 8.5, color=DIM, weight="bold")
            for s in bt["series"]:
                sol = s["solution"]
                col = SOL_COLORS[sol]
                pts = [(xi, v) for xi, v in zip(x_pos, s["values"]) if v is not None]
                if not pts:
                    continue
                sx, sy = zip(*pts)
                ax_top_band.plot(sx, sy, color=col, lw=1.9, marker="o", ms=4.2, zorder=3)
                if s.get("timeout_last"):
                    tx = x_pos[-1]
                    ax_top_band.plot([sx[-1], tx], [sy[-1], sy[-1]], color=FAIL, lw=1.3, ls=":", alpha=0.8, zorder=2)
                    ax_top_band.plot(tx, sy[-1], marker="x", ms=7.0, mew=2.0, color=FAIL, zorder=8)
                    ax_top_band.annotate(
                        s["end_label"], xy=(tx, sy[-1]), xytext=(8, s.get("label_dy_pts", 0)),
                        textcoords="offset points", ha="left", va="center",
                        fontsize=10, color=FAIL, annotation_clip=False,
                    )
                else:
                    ax_top_band.annotate(
                        s["end_label"], xy=(sx[-1], sy[-1]), xytext=(8, s.get("label_dy_pts", 0)),
                        textcoords="offset points", ha="left", va="center",
                        fontsize=10, color=col, annotation_clip=False,
                    )
        else:
            ax = fig.add_axes(
                [ax_left / W, 1 - ax_bottom / H, (ax_right - ax_left) / W, (ax_bottom - ax_top) / H],
                facecolor=PANEL_BG,
            )

        ax.set_ylim(0, panel["ymax"])
        ax.set_yticks(panel["ticks"])
        ax.yaxis.set_major_formatter(ticker.FuncFormatter(panel["tick_fmt"]))

        ax.set_xlim(-0.15, len(xs) - 0.85)
        ax.set_xticks(x_pos)
        ax.set_xticklabels([f"{c}p" for c in xs])
        ax.yaxis.grid(True, color="#252d36", linewidth=0.7)
        ax.xaxis.grid(True, color="#202730", linewidth=0.5)
        ax.set_axisbelow(True)
        ax.tick_params(axis="both", length=0, labelsize=10, pad=6, colors=MUTED)
        for spine in ax.spines.values():
            spine.set_visible(False)

        for s in panel["series"]:
            sol = s["solution"]
            col = SOL_COLORS[sol]
            is_cheetah = sol == "framework"
            pts = [(xi, v) for xi, v in zip(x_pos, s["values"]) if v is not None]
            if not pts:
                continue
            sx, sy = zip(*pts)
            ax.plot(
                sx, sy, color=col,
                lw=3.2 if is_cheetah else 1.9,
                ls="--" if s.get("dashed") else "-",
                marker="o", ms=6.2 if is_cheetah else 4.5,
                zorder=6 if is_cheetah else 3,
            )
            # Mark overloaded last point with open marker
            if s.get("overloaded_last"):
                ax.plot(sx[-1], sy[-1], marker="o", ms=6.0, mfc=PANEL_BG, mec=col, mew=1.8, zorder=7)
            if s.get("timeout_last"):
                # Dotted failure line to 64p with red X
                tx = x_pos[-1]
                ax.plot([sx[-1], tx], [sy[-1], sy[-1]], color=FAIL, lw=1.3, ls=":", alpha=0.8, zorder=2)
                ax.plot(tx, sy[-1], marker="x", ms=7.5, mew=2.0, color=FAIL, zorder=8)
                dy_pts = s.get("label_dy_pts", 0)
                ax.annotate(
                    s["end_label"], xy=(tx, sy[-1]), xytext=(8, dy_pts),
                    textcoords="offset points", ha="left", va="center",
                    fontsize=10.5, color=FAIL, annotation_clip=False,
                )
            else:
                dy_pts = s.get("label_dy_pts", 0)
                ax.annotate(
                    s["end_label"], xy=(sx[-1], sy[-1]), xytext=(8, dy_pts),
                    textcoords="offset points", ha="left", va="center",
                    fontsize=11 if is_cheetah else 10,
                    weight="bold" if is_cheetah else "normal",
                    color=col, annotation_clip=False,
                )

        if panel.get("footnote"):
            text(fig, px + 22, py + panel_h - 21, panel["footnote"], 10, color=MUTED)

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
    cheetah_ver = versions.get("framework", "v0.15.1")
    date = (data.get("rendered") or "2026-12-15")[:10]
    cpu_model = re.sub(r"\s+\d+-Core Processor$", "", meta.get("cpuModel") or "AMD EPYC 9R14")
    unity_ver = meta.get("unityVersion") or "6000.5.4f1"
    backend = meta.get("scriptingBackend") or "IL2CPP"
    footer = f"{cpu_model} server, Unity {unity_ver} ({backend}), release build, 60 fps cap, 2 repeats median"

    clients = [8, 16, 32, 64]

    def find(sol, c, objects, role):
        for g in data["groups"]:
            if g["solution"] == sol and g["clients"] == c and g["objects"] == objects and g["role"] == role:
                return g
        return None

    def case_overloaded(sol, c, objects):
        return is_row_overloaded(find(sol, c, objects, "client")) or is_row_overloaded(find(sol, c, objects, "server"))

    def label_for(sol, overloaded=False):
        name = NAMES[sol]
        if sol == "framework" and cheetah_ver:
            name = f"{name} {cheetah_ver}"
        return name + ("*" if overloaded else "")

    def pct_lower(val, other):
        return round((1 - val / other) * 100)

    def series_metric(sol, role, getter):
        out_vals = []
        for c in clients:
            r = find(sol, c, 1024, role)
            out_vals.append(getter(r) if r else None)
        return out_vals

    c64 = {s: find(s, 64, 1024, "client") for s in ORDER}
    s64 = {s: find(s, 64, 1024, "server") for s in ORDER}

    def total_bw_kib(r):
        if not r or r.get("downloadBytesPerSecond") is None or r.get("uploadBytesPerSecond") is None:
            return None
        return (r["downloadBytesPerSecond"] + r["uploadBytesPerSecond"]) / 1024

    fw_down = c64["framework"]["downloadBytesPerSecond"] / 1024
    fw_up = c64["framework"]["uploadBytesPerSecond"] / 1024
    q_down = c64["quantum"]["downloadBytesPerSecond"] / 1024
    q_up = c64["quantum"]["uploadBytesPerSecond"] / 1024
    pd_down = c64["purrdiction"]["downloadBytesPerSecond"] / 1024
    pd_up = c64["purrdiction"]["uploadBytesPerSecond"] / 1024
    fw_tot, q_tot, pd_tot = fw_down + fw_up, q_down + q_up, pd_down + pd_up

    # What the notes under the cards say of the others
    fu_p95 = s64["fusion"]["p95FrameMs"]
    fu_hz, fu_gap = c64["fusion"]["remoteUpdateHz"], c64["fusion"]["remoteUpdateGapAvgMs"]
    fn32, fn32s = find("fishnet", 32, 1024, "client"), find("fishnet", 32, 1024, "server")

    def lower(val, other):
        """`val` against `other`, in words: a lead isn't assumed."""
        by = pct_lower(val, other)
        return f"{by}% lower than" if by >= 0 else f"{-by}% higher than"

    def leads(role, getter):
        """Whether Cheetah's is the least at every client count, of the solutions that have the figure."""
        for c in clients:
            own = getter(find("framework", c, 1024, role))
            others = [getter(r) for r in (find(s, c, 1024, role) for s in ORDER if s != "framework") if r]
            if any(v is not None and v < own for v in others):
                return False
        return True

    led = [name for name, is_led in (
        ("client CPU", leads("client", lambda r: r.get("cpuPercent"))),
        ("server CPU", leads("server", lambda r: r.get("cpuPercent"))),
        ("measured bandwidth", leads("client", total_bw_kib)),
        ("GC", leads("client", lambda r: r.get("gcBytesPerSecond")) and leads("server", lambda r: r.get("gcBytesPerSecond"))),
    ) if is_led]
    led_text = ", ".join(led[:-1]) + " and " + led[-1] if len(led) > 1 else "".join(led)

    # 0. Single-image 2x2 scaling overview (all 5 solutions, 8 -> 64 players, 1,024 actors)
    fw_ccpu = series_metric("framework", "client", lambda r: r.get("cpuPercent"))
    q_ccpu = series_metric("quantum", "client", lambda r: r.get("cpuPercent"))
    fu_ccpu = series_metric("fusion", "client", lambda r: r.get("cpuPercent"))
    pd_ccpu = series_metric("purrdiction", "client", lambda r: r.get("cpuPercent"))
    fn_ccpu = series_metric("fishnet", "client", lambda r: r.get("cpuPercent"))

    fw_scpu = series_metric("framework", "server", lambda r: r.get("cpuPercent"))
    fu_scpu = series_metric("fusion", "server", lambda r: r.get("cpuPercent"))
    pd_scpu = series_metric("purrdiction", "server", lambda r: r.get("cpuPercent"))
    fn_scpu = series_metric("fishnet", "server", lambda r: r.get("cpuPercent"))

    fw_bw = series_metric("framework", "client", total_bw_kib)
    q_bw = series_metric("quantum", "client", total_bw_kib)
    pd_bw = series_metric("purrdiction", "client", total_bw_kib)
    fn_bw = series_metric("fishnet", "client", total_bw_kib)

    def perceived_delay_ms(r):
        if not r or r.get("inputToScreenP50Ms") is None or r.get("remoteUpdateGapAvgMs") is None:
            return None
        return r["inputToScreenP50Ms"] + r["remoteUpdateGapAvgMs"]

    fw_del = series_metric("framework", "client", perceived_delay_ms)
    q_del = series_metric("quantum", "client", perceived_delay_ms)
    fu_del = series_metric("fusion", "client", perceived_delay_ms)
    pd_del = series_metric("purrdiction", "client", perceived_delay_ms)
    fn_del = series_metric("fishnet", "client", perceived_delay_ms)

    draw_overview_scaling_card(dict(
        slug="00-cheetah-overview",
        cheetah_ver=cheetah_ver,
        title="PurrNet Cheetah: 8 to 64-player prediction scaling",
        takeaway=f"Lowest {led_text} from 8 to 64 players at 1,024 actors, with 0 ms input delay.",
        clients=clients,
        panels=[
            dict(
                title="Client CPU",
                unit="% of 1 core · lower is better",
                ymax=82, ticks=[0, 20, 40, 60, 80], tick_fmt=lambda v, _: f"{v:g}%",
                series=[
                    dict(solution="fishnet", values=fn_ccpu, timeout_last=True, end_label=f"{fn_ccpu[2]:.0f}% timeout"),
                    dict(solution="purrdiction", values=pd_ccpu, end_label=f"{pd_ccpu[-1]:.1f}%", label_dy_pts=5),
                    dict(solution="quantum", values=q_ccpu, end_label=f"{q_ccpu[-1]:.1f}%", label_dy_pts=7),
                    dict(solution="fusion", values=fu_ccpu, overloaded_last=True, end_label=f"{fu_ccpu[-1]:.1f}%*", label_dy_pts=-9),
                    dict(solution="framework", values=fw_ccpu, end_label=f"{fw_ccpu[-1]:.1f}%", label_dy_pts=-2),
                ],
                footnote=f"64p: {lower(fw_ccpu[-1], q_ccpu[-1])} Quantum, {lower(fw_ccpu[-1], fu_ccpu[-1])} Fusion*",
            ),
            dict(
                title="Authoritative server CPU",
                unit="% of 1 core · lower is better",
                ymax=132, ticks=[0, 30, 60, 90, 120], tick_fmt=lambda v, _: f"{v:g}%",
                series=[
                    dict(solution="fishnet", values=fn_scpu, timeout_last=True, end_label=f"{fn_scpu[2]:.0f}% timeout"),
                    dict(solution="purrdiction", values=pd_scpu, end_label=f"{pd_scpu[-1]:.1f}%", label_dy_pts=5),
                    dict(solution="fusion", values=fu_scpu, overloaded_last=True, end_label=f"{fu_scpu[-1]:.1f}%*", label_dy_pts=-3),
                    dict(solution="framework", values=fw_scpu, end_label=f"{fw_scpu[-1]:.1f}%", label_dy_pts=-2),
                ],
                footnote=f"Quantum: input relay (no game server) · 64p: {lower(fw_scpu[-1], fu_scpu[-1])} Fusion*",
            ),
            dict(
                title="Perceived delay (input + remote gap)",
                unit="ms · lower is better",
                ymax=340, ticks=[0, 80, 160, 240, 320], tick_fmt=lambda v, _: f"{v:g} ms",
                series=[
                    dict(solution="fusion", values=fu_del, overloaded_last=True, end_label=f"{fu_del[-1]:.0f} ms*"),
                    dict(solution="quantum", values=q_del, end_label=f"{q_del[-1]:.0f} ms", label_dy_pts=8),
                    dict(solution="framework", values=fw_del, end_label=f"{fw_del[-1]:.0f} ms", label_dy_pts=-2),
                    dict(solution="fishnet", values=fn_del, timeout_last=True, end_label=f"{fn_del[2]:.0f} ms timeout", label_dy_pts=5),
                    dict(solution="purrdiction", values=pd_del, end_label=f"{pd_del[-1]:.0f} ms", label_dy_pts=-11),
                ],
                footnote="Own input-to-screen + remote auth update interval (excludes 170 ms RTT)",
            ),
            dict(
                title="Client bandwidth (down + up)",
                unit="KiB/s · linear (broken top) · lower is better",
                ymax=35, ticks=[0, 15, 30], tick_fmt=lambda v, _: f"{v:g}",
                broken_top=dict(
                    ymin=0, ymax=4600, ticks=[500, 3500], tick_fmt=lambda v, _: f"{int(v):,}",
                    series=[
                        dict(solution="fishnet", values=fn_bw, timeout_last=True, end_label=f"{fn_bw[2]/1024:.1f} MiB/s", label_dy_pts=2),
                        dict(solution="purrdiction", values=pd_bw, end_label=f"{pd_bw[-1]:.0f} KiB/s", label_dy_pts=-1),
                    ],
                ),
                series=[
                    dict(solution="quantum", values=q_bw, end_label=f"{q_bw[-1]:.1f} KiB/s", label_dy_pts=2),
                    dict(solution="framework", values=fw_bw, end_label=f"{fw_bw[-1]:.1f} KiB/s", label_dy_pts=-2),
                ],
                footnote=f"Fusion: Photon Cloud (unmeasured) · {lower(fw_tot, q_tot)} Quantum, {round(pd_tot / fw_tot)}× lower than PurrDiction",
            ),
        ],
        note=f"* Photon Fusion server fell behind 60 fps at 64 players ({fu_p95:.1f} ms p95) and throttled remote updates to {fu_hz:.1f} Hz ({fu_gap:.0f} ms gaps). FishNet timed out at 64.",
        method=f"Arena (1,024 actors, 60 Hz, 170 ms RTT). PurrNet Cheetah {cheetah_ver}: {c64['framework']['gcBytesPerSecond'] / 1024:.1f} KiB/s of GC and a {c64['framework']['managedHeapBytes'] / 1048576:.1f} MiB heap on a client at 64. Identical arena rules across all 5 adapters.",
        footer=footer + " · purrnet.github.io/unity-netcode-benchmark/prediction/",
    ), date, args.out)

    # 1. Client CPU (64 players, 1,024 actors, all 5 solutions shown)
    rows = []
    for s in ("framework", "quantum", "fusion", "purrdiction"):
        r = c64[s]
        over = case_overloaded(s, 64, 1024)
        rows.append(dict(solution=s, label=label_for(s, over), value=r["cpuPercent"], overloaded=over))
    rows.append(dict(solution="fishnet", label="FishNet", status=f"timed out at 64 players ({fn32['cpuPercent']:.1f}% at 32p)", failed=True))
    axis_max, step = axis_range([r["value"] for r in rows if "value" in r], 35, 10)
    draw_bar_card(dict(
        slug="01-client-cpu",
        title="Client CPU at 64 players",
        takeaway=(f"PurrNet Cheetah was {lower(fw_ccpu[-1], q_ccpu[-1])} Quantum, "
                  f"{lower(fw_ccpu[-1], pd_ccpu[-1])} PurrDiction and {lower(fw_ccpu[-1], fu_ccpu[-1])} Fusion*."),
        kicker="Arena · 1,024 predicted actors · 64 players · 60 Hz · 170 ms RTT",
        subtitle="Whole-process client CPU, % of one core, lower is better",
        rows=rows, healthy_first=True, axis_max=axis_max, tick_step=step, value_format="{:.1f}%",
        note=f"* Photon Fusion: server fell behind ({fu_p95:.1f} ms frame p95) and remote actors updated at {fu_hz:.1f} Hz, PurrNet Cheetah's at {c64['framework']['remoteUpdateHz']:.0f} Hz.",
        method="Full prediction (every client simulates all 1,024 actors) validated by exact server state hash. 4 clients per 4-core runner, 15 s windows.",
        footer=footer,
    ), date, args.out)

    # 2. Authoritative Server CPU (64 players, 1,024 actors, all 5 solutions shown)
    rows = []
    for s in ("framework", "fusion", "purrdiction"):
        r = s64[s]
        over = case_overloaded(s, 64, 1024)
        rows.append(dict(solution=s, label=label_for(s, over), value=r["cpuPercent"], overloaded=over))
    rows.append(dict(solution="quantum", label="Photon Quantum", status="input relay only (no authoritative game server)", status_order=0))
    rows.append(dict(solution="fishnet", label="FishNet", status=f"timed out at 64 players ({fn32s['cpuPercent']:.1f}% at 32p)", failed=True, status_order=1))
    axis_max, step = axis_range([r["value"] for r in rows if "value" in r], 40, 10)
    draw_bar_card(dict(
        slug="02-server-cpu",
        title="Authoritative server CPU",
        takeaway=(f"PurrNet Cheetah used {pct_lower(s64['framework']['cpuPercent'], s64['fusion']['cpuPercent'])}% less server CPU "
                  f"than Photon Fusion and {pct_lower(s64['framework']['cpuPercent'], s64['purrdiction']['cpuPercent'])}% less than PurrDiction."),
        kicker="Arena · 1,024 actors · 64 players · 60 Hz · 170 ms RTT",
        subtitle="Whole-process server CPU, % of one core, lower is better",
        rows=rows, healthy_first=True, axis_max=axis_max, tick_step=step, value_format="{:.1f}%",
        note=f"* Photon Fusion: server frame p95 hit {fu_p95:.1f} ms at 64 players.",
        method="Dedicated Linux server on AWS bench-server; identical deterministic arena grid logic across all adapters.",
        footer=footer,
    ), date, args.out)

    # 3. Client Bandwidth (64 players, 1,024 actors, linear with clipped bar for PurrDiction, all 5 solutions shown)
    rows = [
        dict(solution="framework", label=label_for("framework"), value=fw_tot,
             value_text=f"{fw_tot:.1f} KiB/s  ({fw_down:.1f} down + {fw_up:.1f} up)"),
        dict(solution="quantum", label=label_for("quantum"), value=q_tot,
             value_text=f"{q_tot:.1f} KiB/s  ({q_down:.1f} down + {q_up:.1f} up)"),
        dict(solution="purrdiction", label=label_for("purrdiction"), value=pd_tot, clipped=True,
             value_text=f"{pd_tot:.0f} KiB/s  ({round(pd_tot / fw_tot)}× Cheetah)"),
        dict(solution="fusion", label="Photon Fusion*", status="Photon Cloud (wire bytes unmeasured)", status_order=0),
        dict(solution="fishnet", label="FishNet", status=f"timed out at 64 players ({total_bw_kib(fn32):,.0f} KiB/s at 32p)", failed=True, status_order=1),
    ]
    draw_bar_card(dict(
        slug="03-client-bandwidth",
        title="Client bandwidth at 64 players",
        takeaway=(f"PurrNet Cheetah used {pct_lower(fw_tot, q_tot)}% less total client bandwidth than Photon Quantum "
                  f"and {round(pd_tot / fw_tot)}× less than PurrDiction."),
        kicker="Arena · 1,024 actors · 64 players · 60 Hz · 170 ms RTT · UDP + IPv4 headers included",
        subtitle="Total client wire traffic (download + upload), KiB/s, lower is better",
        rows=rows, axis_max=45, tick_step=10, value_format="{:.1f}",
        note="* Photon Fusion routes through Photon Cloud without link byte counters and overloaded on server at 64 players.",
        method=f"PurrNet Cheetah {cheetah_ver} (Protocol 30) includes per-tick 64-bit world hashes and single-drop input redundancy.",
        footer=footer,
    ), date, args.out)

    # 4. Server GC Allocation (64 players, 1,024 actors, all 5 solutions shown)
    fw_gc = s64["framework"]["gcBytesPerSecond"] / 1024
    pd_gc = s64["purrdiction"]["gcBytesPerSecond"] / 1024
    fu_gc = s64["fusion"]["gcBytesPerSecond"] / 1024
    rows = [
        dict(solution="framework", label=label_for("framework"), value=fw_gc, overloaded=False),
        dict(solution="purrdiction", label=label_for("purrdiction"), value=pd_gc, overloaded=False),
        dict(solution="fusion", label=label_for("fusion", True), value=fu_gc, overloaded=True),
        dict(solution="quantum", label="Photon Quantum", status="input relay only (no authoritative game server)", status_order=0),
        dict(solution="fishnet", label="FishNet", status=f"timed out at 64 players (~{fn32s['gcBytesPerSecond'] / 1048576:.0f} MiB/s at 32p)", failed=True, status_order=1),
    ]
    axis_max, step = axis_range([fw_gc, pd_gc, fu_gc], 350, 100)
    draw_bar_card(dict(
        slug="04-server-gc",
        title="Server GC allocation",
        takeaway=(f"PurrNet Cheetah allocated >99% less server GC than PurrDiction ({round(pd_gc / fw_gc)}× less) "
                  f"and Photon Fusion ({round(fu_gc / fw_gc)}× less)."),
        kicker="Arena · 1,024 actors · 64 players · 60 Hz · 170 ms RTT",
        subtitle="Estimated server GC allocation rate, KiB/s, lower is better",
        rows=rows, healthy_first=True, axis_max=axis_max, tick_step=step, value_format="{:.1f}",
        note=f"* Photon Fusion: server frame p95 hit {fu_p95:.1f} ms at 64 players.",
        method=f"PurrNet Cheetah executes simulation in native compiled code: {c64['framework']['gcBytesPerSecond'] / 1024:.1f} KiB/s of managed allocation on a client, {fw_gc:.1f} on the server.",
        footer=footer,
    ), date, args.out)

    # 5. Input-to-screen delay (64 players, 1,024 actors, all 5 solutions shown)
    rows = []
    for s in ("framework", "fusion", "purrdiction", "quantum"):
        r = c64[s]
        over = case_overloaded(s, 64, 1024)
        hz_val = r.get("remoteUpdateHz")
        hz_str = f"{hz_val:.1f} Hz" if hz_val is not None and hz_val < 10 else (f"{round(hz_val)} Hz" if hz_val is not None else "")
        gap = r.get("remoteUpdateGapAvgMs")
        extra = f"  (remote auth: {gap:.0f} ms / {hz_str})" if gap is not None else ""
        rows.append(dict(
            solution=s, label=label_for(s, over), value=r["inputToScreenP50Ms"], overloaded=over,
            value_text=f"{r['inputToScreenP50Ms']:.1f} ms{extra}",
        ))
    rows.append(dict(solution="fishnet", label="FishNet", status=f"timed out at 64 players ({fn32['inputToScreenP50Ms']:.1f} ms / {fn32['remoteUpdateHz']:.0f} Hz at 32p)", failed=True))
    draw_bar_card(dict(
        slug="05-responsiveness",
        title="Input-to-screen responsiveness",
        takeaway=(f"PurrNet Cheetah reacts in {c64['framework']['inputToScreenP50Ms']:.1f} ms "
                  f"vs Photon Quantum's {c64['quantum']['inputToScreenP50Ms']:.1f} ms, and updates remote actors at {c64['framework']['remoteUpdateHz']:.0f} Hz to Fusion's {fu_hz:.1f}*."),
        kicker="Arena · 1,024 actors · 64 players · 60 Hz · 170 ms RTT",
        subtitle="Median client wall-clock delay from input poll to visible local actor reaction (ms), lower is better",
        rows=rows, healthy_first=True, axis_max=82, tick_step=10, value_format="{:.1f} ms",
        note=f"* Photon Fusion: server frame p95 hit {fu_p95:.1f} ms and remote actors only updated every {fu_gap:.0f} ms ({fu_hz:.1f} Hz).",
        method="Black-box Stopwatch measurement in LateUpdate across all adapters (same local clock, zero clock-skew). Quantum uses its default 3-tick input delay.",
        footer=footer,
    ), date, args.out)

    # 6. Server CPU scaling across 8 -> 16 -> 32 -> 64 players (1,024 actors)
    draw_scaling_card(dict(
        slug="06-server-scaling",
        title="Server CPU scaling (8 to 64 players)",
        takeaway=(f"From 8 to 64 players, PurrNet Cheetah stayed at {fw_scpu[0]:.1f}% to {fw_scpu[-1]:.1f}% of one core "
                  f"while FishNet hit {fn_scpu[2]:.0f}% at 32 players and timed out at 64."),
        kicker="Arena · 1,024 actors · 60 Hz · 170 ms RTT",
        subtitle="Whole-process server CPU, % of one core, lower is better",
        clients=clients,
        axis_max=130, tick_step=25, y_fmt="{x:g}%",
        series=[
            dict(solution="framework", values=fw_scpu, end_label=f"PurrNet Cheetah  {fw_scpu[-1]:.1f}%"),
            dict(solution="fusion", values=fu_scpu, dashed=True, end_label=f"Photon Fusion*  {fu_scpu[-1]:.1f}%", label_dy=-3.5),
            dict(solution="purrdiction", values=pd_scpu, end_label=f"PurrDiction  {pd_scpu[-1]:.1f}%", label_dy=3.5),
            dict(solution="fishnet", values=fn_scpu, timeout_at=64, end_label=f"FishNet  {fn_scpu[2]:.1f}% (timeout)"),
        ],
        note=f"* Photon Fusion server fell behind 60 fps at 64 players ({fu_p95:.1f} ms p95). Photon Quantum is input-relay only (no game server).",
        method="4 clients per GitHub runner connected over Tailscale to AWS bench-server; 15 s timed windows after 10 s warmup.",
        footer=footer,
    ), date, args.out)

    print(f"Rendered 7 PurrNet Cheetah promo graphics (PNG + SVG) to {args.out}")


if __name__ == "__main__":
    main()
