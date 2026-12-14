#!/usr/bin/env python3
"""Создаёт воспроизводимую нагрузку. Python 3, без сторонних библиотек."""
import argparse
from pathlib import Path

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--count", type=int, default=1000000)
parser.add_argument("--output", type=Path, default=Path("artifacts/profile-input.txt"))
args = parser.parse_args()
if not 1 <= args.count <= 2000000:
    parser.error("count должен быть от 1 до 2000000")
rows = (Path(__file__).resolve().parents[1] / "examples/items.txt").read_text(encoding="utf-8").splitlines()
args.output.parent.mkdir(parents=True, exist_ok=True)
with args.output.open("w", encoding="utf-8", newline="\n") as stream:
    for i in range(args.count):
        stream.write(rows[i % len(rows)] + "\n")
print(args.output)
