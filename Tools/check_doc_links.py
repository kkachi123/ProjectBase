"""Docs 아래 Markdown의 깨진 파일 링크와 절(#) 링크를 출력한다.

사용법: python Tools/check_doc_links.py [검사할 폴더, 기본 Docs]
깨진 링크가 있으면 종료 코드 1을 돌려준다.
"""
import re
import sys
from pathlib import Path
from urllib.parse import unquote

ROOT = Path(__file__).resolve().parent.parent
LINK = re.compile(r"\[[^\]]*\]\(([^)\s]+)\)")
HEADING = re.compile(r"^#{1,6}\s+(.*)$")
FENCE = re.compile(r"^\s*(```|~~~)")
INLINE_CODE = re.compile(r"`[^`]*`")


def slug(text):
    text = text.strip().lower()
    text = re.sub(r"[^\w\s가-힣-]", "", text)
    return re.sub(r"\s", "-", text)


def body_lines(path):
    in_fence = False
    for number, line in enumerate(path.read_text(encoding="utf-8").splitlines(), 1):
        if FENCE.match(line):
            in_fence = not in_fence
            continue
        if not in_fence:
            yield number, line


def anchors(path, cache={}):
    if path not in cache:
        seen = {}
        for _, line in body_lines(path):
            match = HEADING.match(line)
            if not match:
                continue
            base = slug(match.group(1))
            count = seen.get(base, 0)
            seen[base] = count + 1
            seen.setdefault(f"{base}-{count}" if count else base, 1)
        cache[path] = set(seen)
    return cache[path]


def check(doc):
    for number, line in body_lines(doc):
        for target in LINK.findall(INLINE_CODE.sub("", line)):
            if re.match(r"^[a-z]+:", target):
                continue
            path_part, _, anchor = unquote(target).partition("#")
            resolved = (doc.parent / path_part).resolve() if path_part else doc
            if not resolved.exists():
                yield number, target, "파일 없음"
            elif anchor and resolved.suffix == ".md" and anchor not in anchors(resolved):
                yield number, target, "절 없음"


def main():
    base = ROOT / (sys.argv[1] if len(sys.argv) > 1 else "Docs")
    broken = 0
    for doc in sorted(base.rglob("*.md")):
        for number, target, reason in check(doc):
            print(f"{doc.relative_to(ROOT).as_posix()}:{number}  {reason}  {target}")
            broken += 1
    print(f"깨진 링크 {broken}건")
    return 1 if broken else 0


if __name__ == "__main__":
    sys.exit(main())
