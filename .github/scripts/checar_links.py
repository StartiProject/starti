"""Confere se todo link relativo dos arquivos Markdown aponta para um arquivo que existe neste repositório.

Links para outros repositórios (https://...) não são checados aqui: eles podem ser privados.
"""

import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
LINK = re.compile(r"\]\(([^)\s]+)\)")

broken = []
for md in ROOT.rglob("*.md"):
    if ".git" in md.parts:
        continue
    for target in LINK.findall(md.read_text(encoding="utf-8")):
        if target.startswith(("http://", "https://", "mailto:", "#")):
            continue
        path = target.split("#", 1)[0]
        if path and not (md.parent / path).resolve().exists():
            broken.append(f"{md.relative_to(ROOT)} → {target}")

print("\n".join(broken) or "Todos os links relativos estão ok.")
sys.exit(1 if broken else 0)
