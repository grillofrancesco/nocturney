"""Zip the Web export for Combo and check it against Combo's rules.

Usage (from the project folder):
    python Tools/make_combo_zip.py [Builds/Web] [Builds/Nocturney-web.zip]

Rules: https://combo.onionrings.dev/publishing.md
"""
import os
import re
import sys
import zipfile

MIB = 1024 * 1024
LIMITS = {"zip": 32 * MIB, "extracted": 128 * MIB, "file": 64 * MIB, "entries": 2000, "depth": 10, "path": 512}
DEVICE_NAMES = re.compile(r"^(con|prn|aux|nul|com[0-9]|lpt[0-9])(\..*)?$", re.I)
JUNK = {".DS_Store", "Thumbs.db", "desktop.ini"}


def build_zip(src, dst):
    os.makedirs(os.path.dirname(os.path.abspath(dst)), exist_ok=True)
    if os.path.exists(dst):
        os.remove(dst)
    with zipfile.ZipFile(dst, "w", zipfile.ZIP_DEFLATED, compresslevel=9) as z:
        for root, dirs, files in os.walk(src):
            dirs.sort()
            for name in sorted(files):
                if name in JUNK:
                    continue
                full = os.path.join(root, name)
                if os.path.islink(full):
                    sys.exit(f"Symbolic link not allowed: {full}")
                arc = os.path.relpath(full, src).replace(os.sep, "/")
                # Unity's .br files are already compressed: Store them
                method = zipfile.ZIP_STORED if name.endswith((".br", ".gz")) else zipfile.ZIP_DEFLATED
                z.write(full, arc, compress_type=method)


def check_zip(path):
    problems = []
    zip_size = os.path.getsize(path)
    with zipfile.ZipFile(path) as z:
        infos = z.infolist()
        names = [i.filename for i in infos]
        folders = {"/".join(n.split("/")[:k]) for n in names for k in range(1, n.count("/") + 1)}
        entries = len(names) + len(folders)
        total = sum(i.file_size for i in infos)
        if z.testzip() is not None:
            problems.append("ZIP is damaged")

    if zip_size > LIMITS["zip"]:
        problems.append(f"ZIP too large: {zip_size / MIB:.2f} MiB > 32 MiB")
    if total > LIMITS["extracted"]:
        problems.append(f"Extracted size too large: {total / MIB:.2f} MiB")
    if entries > LIMITS["entries"]:
        problems.append(f"Too many files and folders: {entries}")
    for i in infos:
        n = i.filename
        if i.compress_type not in (zipfile.ZIP_STORED, zipfile.ZIP_DEFLATED):
            problems.append(f"Unsupported compression: {n}")
        if i.flag_bits & 0x1:
            problems.append(f"Encrypted: {n}")
        if i.file_size > LIMITS["file"]:
            problems.append(f"File over 64 MiB: {n}")
        parts = n.rstrip("/").split("/")
        if len(parts) > LIMITS["depth"] or len(n) > LIMITS["path"]:
            problems.append(f"Path too deep or long: {n}")
        if n.startswith("/") or "\\" in n or ":" in n or ".." in parts:
            problems.append(f"Invalid path: {n}")
        for p in parts:
            if p.endswith((".", " ")) or DEVICE_NAMES.match(p) or p in JUNK or p == "__MACOSX":
                problems.append(f"Invalid name: {n}")
    lowered = [n.lower() for n in names]
    if len(set(lowered)) != len(lowered):
        problems.append("Names that differ only by case")
    index_depths = sorted(n.count("/") for n in names if n.split("/")[-1] == "index.html")
    if not index_depths:
        problems.append("No index.html")
    elif len(index_depths) > 1 and index_depths[0] == index_depths[1]:
        problems.append("More than one index.html at the shallowest depth")

    print(f"ZIP:        {path}")
    print(f"ZIP size:   {zip_size / MIB:.2f} MiB (limit 32)")
    print(f"Extracted:  {total / MIB:.2f} MiB (limit 128)")
    print(f"Largest:    {max(infos, key=lambda i: i.file_size).filename} {max(i.file_size for i in infos) / MIB:.2f} MiB (limit 64)")
    print(f"Entries:    {entries} (limit 2000), max depth {max(n.count('/') + 1 for n in names)} (limit 10)")
    print(f"index.html: {'top level' if index_depths and index_depths[0] == 0 else index_depths}")
    print("Result:     " + ("OK" if not problems else "PROBLEMS"))
    for p in problems:
        print("  - " + p)
    return not problems


if __name__ == "__main__":
    src = sys.argv[1] if len(sys.argv) > 1 else "Builds/Web"
    dst = sys.argv[2] if len(sys.argv) > 2 else "Builds/Nocturney-web.zip"
    if not os.path.isfile(os.path.join(src, "index.html")):
        sys.exit(f"No index.html in {src}: build first (Tools > Build for Combo (Web))")
    build_zip(src, dst)
    sys.exit(0 if check_zip(dst) else 1)
