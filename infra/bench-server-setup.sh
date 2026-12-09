#!/usr/bin/env bash
# One-shot setup for the dedicated benchmark server (AWS EC2 c7a.2xlarge or bare metal, Ubuntu 24.04, run as root).
#
#   bash bench-server-setup.sh <runner-registration-token> [repo-url]
#
# Registration token (valid 1 hour):
#   gh api -X POST repos/PurrNet/unity-netcode-benchmark/actions/runners/registration-token -q .token
#
# Layout on an 8-core c7a.2xlarge (AMD EPYC 9R14, 1 vCPU = 1 physical core, no SMT) or 6-core bare metal:
#   CPUs 0-1  housekeeping: runner agent, tailscaled, ssm-agent, IRQs, Xvfb
#   CPUs 2-5  benchmark server player only (workflow pins it with taskset via BENCH_CPUS)
#   CPUs 6-7  unused spare cores on 8-core boxes (keeps 4-core server allocation consistent)
# Bare metal: SMT off, turbo off, governor performance. EC2 c7a: hardware no-SMT + flat 3.7 GHz clock.
# Set IDLE_SHUTDOWN_MINUTES=0 to disable auto-poweroff (default: 20 minutes idle for on-demand EC2).
# Idempotent; re-run after changing anything. Reboots at the end when the kernel line changed.
set -euo pipefail

TOKEN=${1:?usage: $0 <runner-registration-token> [repo-url]}
REPO=${2:-https://github.com/PurrNet/unity-netcode-benchmark}
HOUSEKEEPING=0-1
BENCH=2-5
RUNNER_USER=runner
RUNNER_DIR=/opt/actions-runner
HOOK_DIR=/opt/runner-hooks
RUNNER_NAME=bench-server
IDLE_SHUTDOWN_MINUTES=${IDLE_SHUTDOWN_MINUTES:-20}

[ "$(id -u)" -eq 0 ] || { echo "run as root"; exit 1; }

echo "== hostname"
hostnamectl set-hostname "$RUNNER_NAME"
grep -q "$RUNNER_NAME" /etc/hosts || echo "127.0.1.1 $RUNNER_NAME" >> /etc/hosts

echo "== packages"
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq
apt-get install -y -qq curl jq git msr-tools \
  xvfb xauth libgl1 libglu1-mesa libxcursor1 libxrandr2 libxi6 libxinerama1 libxss1 libasound2t64 >/dev/null
if ! command -v tailscale >/dev/null; then
  curl -fsSL https://tailscale.com/install.sh | sh
fi
systemctl enable --now tailscaled >/dev/null

echo "== disable noisy background services and swap"
swapoff -a 2>/dev/null || true
for unit in irqbalance.service unattended-upgrades.service \
  apt-daily.timer apt-daily-upgrade.timer man-db.timer fstrim.timer \
  fwupd-refresh.timer dpkg-db-backup.timer motd-news.timer; do
  if systemctl list-unit-files "$unit" >/dev/null 2>&1; then
    systemctl disable --now "$unit" >/dev/null 2>&1 || true
  fi
done

echo "== pin housekeeping daemons to CPUs $HOUSEKEEPING"
for svc in tailscaled.service snap.amazon-ssm-agent.amazon-ssm-agent.service; do
  if systemctl list-unit-files "$svc" >/dev/null 2>&1; then
    mkdir -p "/etc/systemd/system/$svc.d"
    cat > "/etc/systemd/system/$svc.d/cpus.conf" <<CONF
[Service]
CPUAffinity=$HOUSEKEEPING
CONF
  fi
done
systemctl daemon-reload
# Restart tailscaled now; ssm-agent picks up its drop-in on reboot (restarting it kills an active SSM session).
if systemctl is-active --quiet tailscaled.service 2>/dev/null; then
  systemctl restart tailscaled.service >/dev/null 2>&1 || true
fi

echo "== cpu tuning script"
cat > /usr/local/sbin/bench-cpu-tune.sh <<'TUNE'
#!/usr/bin/env bash
# Flat clocks for the benchmark: SMT off, turbo off, performance governor. Safe to run repeatedly.
set -u
[ -w /sys/devices/system/cpu/smt/control ] && echo off > /sys/devices/system/cpu/smt/control 2>/dev/null
for g in /sys/devices/system/cpu/cpu*/cpufreq/scaling_governor; do
  [ -w "$g" ] && echo performance > "$g" 2>/dev/null
done
BOOST_DONE=0
if [ -w /sys/devices/system/cpu/cpufreq/boost ]; then
  echo 0 > /sys/devices/system/cpu/cpufreq/boost && BOOST_DONE=1
fi
for b in /sys/devices/system/cpu/cpu*/cpufreq/boost; do
  [ -w "$b" ] && echo 0 > "$b" 2>/dev/null && BOOST_DONE=1
done
if [ "$BOOST_DONE" -eq 0 ] && command -v wrmsr >/dev/null; then
  # AMD core performance boost disable: MSR 0xC0010015 bit 25 (CpbDis), per core.
  modprobe msr 2>/dev/null || true
  for c in $(seq 0 $(( $(nproc --all) - 1 ))); do
    [ -e "/dev/cpu/$c/msr" ] || continue
    v=$(rdmsr -p "$c" 0xc0010015 2>/dev/null) || continue
    wrmsr -p "$c" 0xc0010015 $(( 0x$v | (1 << 25) )) 2>/dev/null && BOOST_DONE=1
  done
fi
echo "smt=$(cat /sys/devices/system/cpu/smt/control 2>/dev/null || echo n/a) boost_disabled=$BOOST_DONE governor=$(cat /sys/devices/system/cpu/cpu0/cpufreq/scaling_governor 2>/dev/null || echo n/a) online_cpus=$(nproc --all)"
TUNE
chmod +x /usr/local/sbin/bench-cpu-tune.sh

cat > /etc/systemd/system/bench-cpu-tune.service <<'UNIT'
[Unit]
Description=Benchmark CPU tuning (SMT off, turbo off, performance governor)
After=multi-user.target

[Service]
Type=oneshot
ExecStart=/usr/local/sbin/bench-cpu-tune.sh

[Install]
WantedBy=multi-user.target
UNIT
systemctl daemon-reload
systemctl enable bench-cpu-tune.service >/dev/null
/usr/local/sbin/bench-cpu-tune.sh

echo "== kernel line"
# Appended via a grub.d drop-in: Hetzner's image sets GRUB_CMDLINE_LINUX_DEFAULT in its own drop-in,
# which is sourced after /etc/default/grub and would override a direct edit. Drop-ins are sourced in
# name order, so this one must sort after hetzner.cfg (digits sort before letters).
NEED_REBOOT=0
DROPIN=/etc/default/grub.d/zz-bench.cfg
WANT="GRUB_CMDLINE_LINUX_DEFAULT=\"\$GRUB_CMDLINE_LINUX_DEFAULT nosmt irqaffinity=$HOUSEKEEPING\""
if [ ! -f "$DROPIN" ] || [ "$(cat "$DROPIN")" != "$WANT" ]; then
  mkdir -p /etc/default/grub.d
  echo "$WANT" > "$DROPIN"
  update-grub >/dev/null 2>&1
fi
case " $(cat /proc/cmdline) " in
  *" nosmt "*" irqaffinity=$HOUSEKEEPING "*) ;;
  *) NEED_REBOOT=1; echo "kernel line needs a reboot to pick up: nosmt irqaffinity=$HOUSEKEEPING";;
esac

echo "== runner user"
if ! id "$RUNNER_USER" >/dev/null 2>&1; then
  useradd -m -s /bin/bash "$RUNNER_USER"
fi
echo "$RUNNER_USER ALL=(ALL) NOPASSWD:ALL" > /etc/sudoers.d/90-runner
chmod 440 /etc/sudoers.d/90-runner

echo "== job hooks"
mkdir -p "$HOOK_DIR"
cat > "$HOOK_DIR/job-started.sh" <<'HOOK'
#!/usr/bin/env bash
# Runs before every job on this runner. Leaves the tailnet so the workflow's ephemeral auth key
# can join fresh, kills anything left over from a previous run, and re-applies the CPU tuning.
sudo touch /run/bench-last-active >/dev/null 2>&1 || true
sudo tailscale logout >/dev/null 2>&1 || true
pkill -f NetBench >/dev/null 2>&1 || true
pkill -f "python3 -m http.server" >/dev/null 2>&1 || true
sudo /usr/local/sbin/bench-cpu-tune.sh
echo "bench-server: runner on CPUs ${RUNNER_CPUS:-?}, benchmark on CPUs ${BENCH_CPUS:-?}"
HOOK
cat > "$HOOK_DIR/job-completed.sh" <<'HOOK'
#!/usr/bin/env bash
# Runs after every job. Drops the ephemeral tailnet node right away instead of waiting for it to expire.
pkill -f NetBench >/dev/null 2>&1 || true
sudo tailscale logout >/dev/null 2>&1 || true
sudo touch /run/bench-last-active >/dev/null 2>&1 || true
HOOK
chmod +x "$HOOK_DIR"/*.sh

echo "== github actions runner"
mkdir -p "$RUNNER_DIR"
chown "$RUNNER_USER:$RUNNER_USER" "$RUNNER_DIR"
if [ -x "$RUNNER_DIR/svc.sh" ] && [ -f "$RUNNER_DIR/.runner" ]; then
  "$RUNNER_DIR/svc.sh" stop >/dev/null 2>&1 || true
  "$RUNNER_DIR/svc.sh" uninstall >/dev/null 2>&1 || true
  sudo -u "$RUNNER_USER" "$RUNNER_DIR/config.sh" remove --token "$TOKEN" >/dev/null 2>&1 || true
fi
if [ ! -x "$RUNNER_DIR/config.sh" ]; then
  VER=$(curl -fsSL https://api.github.com/repos/actions/runner/releases/latest | jq -r .tag_name | sed 's/^v//')
  curl -fsSL -o /tmp/runner.tgz "https://github.com/actions/runner/releases/download/v$VER/actions-runner-linux-x64-$VER.tar.gz"
  sudo -u "$RUNNER_USER" tar -xzf /tmp/runner.tgz -C "$RUNNER_DIR"
  rm -f /tmp/runner.tgz
  "$RUNNER_DIR/bin/installdependencies.sh" >/dev/null
fi
sudo -u "$RUNNER_USER" "$RUNNER_DIR/config.sh" --unattended --replace \
  --url "$REPO" --token "$TOKEN" \
  --name "$RUNNER_NAME" --labels "$RUNNER_NAME" --work _work
cat > "$RUNNER_DIR/.env" <<ENV
BENCH_CPUS=$BENCH
RUNNER_CPUS=$HOUSEKEEPING
ACTIONS_RUNNER_HOOK_JOB_STARTED=$HOOK_DIR/job-started.sh
ACTIONS_RUNNER_HOOK_JOB_COMPLETED=$HOOK_DIR/job-completed.sh
ENV
chown "$RUNNER_USER:$RUNNER_USER" "$RUNNER_DIR/.env"
(cd "$RUNNER_DIR" && ./svc.sh install "$RUNNER_USER" >/dev/null)
SVC=$(cat "$RUNNER_DIR/.service")
mkdir -p "/etc/systemd/system/$SVC.d"
# The runner and everything it spawns inherit CPUs 0-1; the workflow moves the player to BENCH_CPUS with taskset.
# MemoryMax caps the runner agent and anything else it spawns. The benchmark server player is not
# under it: bench_resources.py moves each server case into its own root-level cgroup with an 8 GiB
# ceiling, which is the limit that actually stops a runaway (NGO reached 50 GB at 60 Hz before it).
# This backstop leaves 4 GiB for the OS/kernel (e.g. 11-12G on a 16 GiB box, 60G on a 64 GiB box).
MEM_TOTAL_G=$(awk '/MemTotal/ {print int($2/1024/1024)}' /proc/meminfo)
RUNNER_MEM_MAX_G=$(( MEM_TOTAL_G > 8 ? MEM_TOTAL_G - 4 : 4 ))
cat > "/etc/systemd/system/$SVC.d/cpus.conf" <<CONF
[Service]
CPUAffinity=$HOUSEKEEPING
MemoryMax=${RUNNER_MEM_MAX_G}G
CONF
systemctl daemon-reload
(cd "$RUNNER_DIR" && ./svc.sh start >/dev/null)

echo "== idle auto-shutdown safety net (${IDLE_SHUTDOWN_MINUTES}m)"
cat > /usr/local/sbin/bench-idle-shutdown.sh <<'IDLE'
#!/usr/bin/env bash
set -eu
MINUTES="${IDLE_SHUTDOWN_MINUTES:-20}"
[ "$MINUTES" -gt 0 ] || exit 0
[ ! -e /run/bench-keepalive ] || exit 0
if pgrep -x Runner.Worker >/dev/null 2>&1; then
  touch /run/bench-last-active
  exit 0
fi
THRESHOLD=$(( MINUTES * 60 ))
UPTIME=$(awk '{print int($1)}' /proc/uptime)
[ "$UPTIME" -ge "$THRESHOLD" ] || exit 0
if [ -e /run/bench-last-active ]; then
  AGE=$(( $(date +%s) - $(stat -c %Y /run/bench-last-active) ))
  [ "$AGE" -ge "$THRESHOLD" ] || exit 0
fi
logger -t bench-idle-shutdown "No benchmark job active for >= ${MINUTES}m; powering off"
exec systemctl poweroff
IDLE
chmod +x /usr/local/sbin/bench-idle-shutdown.sh

cat > /etc/systemd/system/bench-idle-shutdown.service <<UNIT
[Unit]
Description=Power off on-demand benchmark server when idle

[Service]
Type=oneshot
Environment=IDLE_SHUTDOWN_MINUTES=$IDLE_SHUTDOWN_MINUTES
ExecStart=/usr/local/sbin/bench-idle-shutdown.sh
UNIT

cat > /etc/systemd/system/bench-idle-shutdown.timer <<'TIMER'
[Unit]
Description=Check every 2 minutes whether benchmark server is idle

[Timer]
OnBootSec=5min
OnUnitActiveSec=2min

[Install]
WantedBy=timers.target
TIMER
systemctl daemon-reload
if [ "$IDLE_SHUTDOWN_MINUTES" -gt 0 ]; then
  systemctl enable --now bench-idle-shutdown.timer >/dev/null
else
  systemctl disable --now bench-idle-shutdown.timer >/dev/null 2>&1 || true
fi

echo "== verify cgroup v2 memory guard prerequisites"
if ! grep -qw memory /sys/fs/cgroup/cgroup.subtree_control 2>/dev/null; then
  echo "WARNING: cgroup v2 memory controller is not enabled in /sys/fs/cgroup/cgroup.subtree_control" >&2
fi

echo
echo "== done"
echo "runner:   $RUNNER_NAME  label=$RUNNER_NAME  service=$SVC  cpus=$HOUSEKEEPING  memmax=${RUNNER_MEM_MAX_G}G"
echo "player:   taskset -c $BENCH (BENCH_CPUS in $RUNNER_DIR/.env)"
echo "idle-off: ${IDLE_SHUTDOWN_MINUTES}m (touch /run/bench-keepalive to pause)"
echo "cpu:      $(grep -m1 'model name' /proc/cpuinfo | cut -d: -f2- | xargs) online=$(nproc)"
if [ "$NEED_REBOOT" -eq 1 ]; then
  echo "kernel line changed (nosmt, irqaffinity). Scheduling reboot in 10 s; the runner service comes back on its own."
  systemd-run --on-active=10s /sbin/reboot >/dev/null 2>&1 || (sleep 10 && reboot) &
fi
