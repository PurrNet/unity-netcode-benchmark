#!/usr/bin/env bash
# The PurrNet Framework's prediction player, inside a unityci/editor Linux IL2CPP image. Its build is three editor
# launches with the purr compiler at hand (prediction-build.py), which unity-builder's one build method can't do.
#   prediction-framework.sh <editor version> <framework or framework-search>
# framework-source/ holds the unpacked dev.purrnet.simulation release files and framework-purr/ the unpacked compiler.
set -euo pipefail
export DEBIAN_FRONTEND=noninteractive
editor=$1
apt-get update -qq
apt-get install -y -qq --no-install-recommends python3 git ca-certificates > /dev/null
git config --global --add safe.directory '*'
framework-purr/bin/purr --version
# The scripts read the editor's version from a folder named for it, as Unity Hub installs one
mkdir -p "/opt/editors/$editor"
ln -sfn /opt/unity/Editor "/opt/editors/$editor/Editor"

# game-ci's way with a Personal license: the serial in the license file, activated with the account and given back
for name in UNITY_LICENSE UNITY_EMAIL UNITY_PASSWORD; do
    if [ -z "${!name:-}" ]; then
        echo "::error::The secret $name isn't set: building a player needs UNITY_LICENSE, UNITY_EMAIL and UNITY_PASSWORD"
        exit 1
    fi
done
serial=$(python3 - <<'PY'
import base64, os, re, sys
found = re.search(r'<DeveloperData Value="([^"]+)"', os.environ['UNITY_LICENSE'])
if not found: sys.exit('UNITY_LICENSE has no serial in it: it is not a Unity license file (.ulf)')
print(base64.b64decode(found.group(1))[4:].decode('latin-1'), end='')
PY
)
echo "::add-mask::$serial"
dbus-uuidgen > /etc/machine-id && mkdir -p /var/lib/dbus && ln -sf /etc/machine-id /var/lib/dbus/machine-id
mkdir -p /tmp/BlankProject/Assets
give_back() {
    /opt/unity/Editor/Unity -batchmode -nographics -quit -logFile /dev/null -returnlicense -username "$UNITY_EMAIL" \
        -password "$UNITY_PASSWORD" -projectPath /tmp/BlankProject > /dev/null 2>&1 || true
}
active=0
for attempt in 1 2 3 4 5; do
    # Its log has the command line, credentials and all: only the licensing's lines are printed
    if /opt/unity/Editor/Unity -batchmode -nographics -quit -logFile - -serial "$serial" -username "$UNITY_EMAIL" \
        -password "$UNITY_PASSWORD" -projectPath /tmp/BlankProject > /tmp/activation.log 2>&1; then
        active=1; trap give_back EXIT; break
    fi
    echo "::warning::Unity's activation failed (attempt $attempt of 5)"
    grep -i -E 'licens|activat|error' /tmp/activation.log | grep -v -e '^-' -e "$serial" | tail -n 20 || true
    sleep $((attempt * 20))
done
[ "$active" = 1 ] || { echo "::error::Unity couldn't be activated (the lines above are its log's last)"; exit 1; }
python3 .github/scripts/prediction-build.py "$2" --editor "/opt/editors/$editor/Editor/Unity" \
    --framework-source framework-source --purr framework-purr/bin/purr --purrnet "$PURRNET_PACKAGE"
