#!/usr/bin/env python3
"""Pull request checks that need no Unity license: broken references, half resolved merges and leaked secrets."""
import json
import re
import subprocess
import sys
from pathlib import Path, PurePosixPath

MAX_MEGABYTES = 50  # GitHub warns from 50 MB and refuses 100 MB
SECRETS = {
    "private key": rb"-----BEGIN [A-Z ]*PRIVATE KEY-----",
    "GitHub token": rb"\b(?:gh[pousr]_[A-Za-z0-9]{36}|github_pat_[A-Za-z0-9_]{60,})",
    "AWS access key": rb"\b(?:AKIA|ASIA)[A-Z0-9]{16}\b",
    "Google API key": rb"\bAIza[A-Za-z0-9_\-]{35}\b",
    "Slack token": rb"\bxox[abprs]-[A-Za-z0-9-]{20,}",
    "Stripe live key": rb"\b[sr]k_live_[A-Za-z0-9]{20,}",
    "Unity license": rb"<SerialMaskedValue|<DeveloperData Value=",
}
SECRET_FILES = {".keystore", ".jks", ".p12", ".pfx", ".pem", ".ulf", ".alf"}
TEXT = {".cs", ".unity", ".prefab", ".asset", ".meta", ".json", ".asmdef", ".mat", ".controller", ".anim", ".inputactions", ".yml", ".md", ".py"}

root = Path(sys.argv[1] if len(sys.argv) > 1 else ".").resolve()
files = subprocess.run(["git", "ls-files", "-z"], cwd=root, check=True, capture_output=True).stdout.decode().split("\0")[:-1]
problems = []

# Unity finds assets by the id in their .meta file. A missing or doubled one breaks references for everybody else.
assets = {f for f in files if f.startswith("Assets/")}
folders = {str(parent) for f in assets for parent in PurePosixPath(f).parents if str(parent) not in (".", "Assets")}
hidden = lambda f: any(part.startswith(".") or part.endswith("~") for part in PurePosixPath(f).parts)
guids = {}
for name in sorted(assets | folders):
    if hidden(name):
        continue
    if not name.endswith(".meta"):
        if name + ".meta" not in assets:
            problems.append(f"{name}: its .meta file is not committed")
        continue
    if name[:-5] not in assets and name[:-5] not in folders:
        # Git does not keep empty folders, their .meta is harmless
        if "folderAsset: yes" not in (root / name).read_text(errors="replace"):
            problems.append(f"{name}: the asset it belongs to is missing")
    match = re.search(r"^guid: ([0-9a-f]{32})$", (root / name).read_text(errors="replace"), re.M)
    if not match:
        problems.append(f"{name}: has no guid")
    elif match[1] in guids:
        problems.append(f"{name}: has the same guid as {guids[match[1]]}")
    else:
        guids[match[1]] = name

for name in files:
    path = root / name
    if path.is_symlink() or not path.is_file():
        continue
    if path.suffix.lower() in SECRET_FILES:
        problems.append(f"{name}: key and license files do not belong in a public repository")
    if path.stat().st_size > MAX_MEGABYTES * 1024 * 1024:
        problems.append(f"{name}: larger than {MAX_MEGABYTES} MB, use Git LFS")
        continue
    content = path.read_bytes()
    if path.suffix.lower() in TEXT and re.search(rb"^(?:<{7} |>{7} )", content, re.M):
        problems.append(f"{name}: has unresolved merge conflicts")
    for kind, pattern in SECRETS.items():
        # The value itself is never printed, these logs are public
        if name != ".github/scripts/check_project.py" and re.search(pattern, content):
            problems.append(f"{name}: looks like it contains a {kind}")

manifest = json.loads((root / "Packages/manifest.json").read_text())["dependencies"]
lock = json.loads((root / "Packages/packages-lock.json").read_text())["dependencies"]
for package, version in manifest.items():
    if package not in lock:
        problems.append(f"Packages/packages-lock.json: {package} is missing, open the project in Unity and commit the file")
    elif lock[package]["version"] != version and lock[package]["source"] != "builtin":
        problems.append(f"Packages/packages-lock.json: {package} is {lock[package]['version']}, the manifest asks for {version}")

build = (root / "ProjectSettings/EditorBuildSettings.asset").read_text()
for scene, guid in re.findall(r"path: (Assets/.+)\n\s+guid: ([0-9a-f]{32})", build):
    if scene not in assets:
        problems.append(f"{scene}: is in the build list but not committed")
    elif guids.get(guid) != scene + ".meta":
        problems.append(f"{scene}: the build list has a different guid for it")

# A scene built before the entrance door existed has a lockdown that players can walk out of
for name in files:
    if not str(name).endswith(".unity"):
        continue
    for script in re.split(r"^--- ", Path(name).read_text(errors="replace"), flags=re.M):
        if "Assembly-CSharp::LockdownTerminal" in script and not re.search(r"^  entrance: \{fileID: [1-9]", script, re.M):
            problems.append(f"{name}: the lockdown has no entrance door, run its Build menu item again")

for problem in problems:
    print(f"::error::{problem}")
print(f"Checked {len(files)} files, {len(problems)} problems")
sys.exit(1 if problems else 0)
