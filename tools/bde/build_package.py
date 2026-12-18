"""Build the player folder from the original public 1.0 data and stock WGame.xxx.
Run 7-Zip on that folder as described in README.md. No setup binary is built.
"""
import argparse
import gzip
import hashlib
import json
from pathlib import Path
import shutil
import struct

HERE = Path(__file__).resolve().parent
SOURCES = ('Engine.cs', 'Window.cs', 'Stock.cs', 'Patch.cs')
LEGACY = 'manifest-1.0.json'


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def patch(source, stock, dest):
    # Convert WBX1 to plain, sparse XOR spans. Nothing is compressed inside WBX2.
    old = source.read_bytes()
    magic, n, m = struct.unpack_from('<4sQQ', old)
    if magic != b'WBX1' or not (0 < max(m, n) <= 67108864):
        raise ValueError(source)
    raw = gzip.decompress(old[20:])
    if len(raw) != m:
        raise ValueError(source)
    pivot = min(m, n)
    if source.name == 'WGame.wbx':
        # Only one game block grew. Re-align the original after that block.
        # Ignore any trailing padding while finding an anchor after the change.
        a = stock.read_bytes()
        if len(a) != n:
            raise ValueError(stock)
        b = bytes(x ^ y for x, y in zip(raw, a.ljust(m, b'\0')))
        shift = m - n
        pivot = next(i for i in range(0, n - 1024, 256)
                     if b[i+shift:i+shift+1024] == a[i:i+1024] != b[i:i+1024])
        ref = a[:pivot] + bytes(shift) + a[pivot:]
        raw = bytes(x ^ y for x, y in zip(b, ref))
    with dest.open('wb') as out:
        out.write(struct.pack('<4sIII', b'WBX2', n, m, pivot))
        for start in range(0, m, 4096):
            chunk = raw[start:start+4096]
            if chunk.count(0) != len(chunk):
                out.write(struct.pack('<II', start, len(chunk)))
                out.write(chunk)


def build(previous, stock, output):
    m = json.loads((HERE / LEGACY).read_bytes())
    if digest(stock) != next(p[2] for p in m['patches'] if p[0] == 'WGame.wbx'):
        raise ValueError('Supply the original WGame.xxx.')
    output.mkdir(parents=True, exist_ok=False)
    m.update(name='Big Dick Logan', version='1.0.1')
    for name, expected in m['files'].items():
        source = previous / 'Data' / name
        dest = output / 'Data' / name
        dest.parent.mkdir(parents=True, exist_ok=True)
        if digest(source) != expected:
            raise ValueError(source)
        if name.endswith('.wbx'):
            patch(source, stock, dest)
            m['files'][name] = digest(dest)
        else:
            shutil.copyfile(source, dest)
    manifest = output / 'manifest.json'
    manifest.write_bytes((json.dumps(m, indent=2) + '\n').encode())
    if json.loads((HERE / 'manifest.json').read_bytes()) != m:
        raise ValueError('Unexpected release manifest.')
    support = output / 'Setup'
    support.mkdir()
    for name in ('Install.ps1', 'Uninstall.ps1', 'Readme.txt', 'Verify.ps1', *SOURCES):
        dest = (support if name in SOURCES or name == 'Verify.ps1' else output) / name
        dest.write_bytes((HERE / name).read_text(encoding='ascii').replace('\n', '\r\n').encode())
    files = sorted(p for p in output.rglob('*') if p.is_file())
    checks = ''.join(digest(p) + '  ' + p.relative_to(output).as_posix() + '\r\n' for p in files)
    (output / 'SHA256SUMS.txt').write_bytes(checks.encode())
    for file in [manifest, *(support / n for n in SOURCES)]:
        if digest(file) not in (output / 'Install.ps1').read_text():
            raise ValueError('Confirm release checksum for ' + file.name)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    for arg in ['previous', 'stock', 'output']:
        parser.add_argument(arg, type=Path)
    args = parser.parse_args()
    build(args.previous, args.stock, args.output)
