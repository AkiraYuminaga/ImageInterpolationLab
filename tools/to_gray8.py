"""Convert images to 8-bit grayscale BMP.

Usage:
    python to_gray8.py <image> [<image> ...] [-o OUTPUT_DIR] [--tif]

Each input is saved as <name>_gray.bmp (or .tif with --tif) next to the
input file, or in OUTPUT_DIR when -o is given.
"""
import argparse
import sys
from pathlib import Path

from PIL import Image, ImageOps


def to_gray8(src: Path, out_dir: Path | None, ext: str) -> Path:
    img = Image.open(src)
    img = ImageOps.exif_transpose(img)  # Respect phone camera rotation

    # Transparent images: put them on a white background first
    if img.mode in ("RGBA", "LA") or (img.mode == "P" and "transparency" in img.info):
        img = img.convert("RGBA")
        background = Image.new("RGBA", img.size, (255, 255, 255, 255))
        img = Image.alpha_composite(background, img)

    gray = img.convert("L")  # 8-bit gray: L = 0.299 R + 0.587 G + 0.114 B

    dst_dir = out_dir if out_dir else src.parent
    dst_dir.mkdir(parents=True, exist_ok=True)
    dst = dst_dir / f"{src.stem}_gray{ext}"
    gray.save(dst)
    return dst


def main() -> int:
    parser = argparse.ArgumentParser(description="Convert images to 8-bit grayscale.")
    parser.add_argument("images", nargs="+", type=Path, help="input image files")
    parser.add_argument("-o", "--output", type=Path, help="output folder")
    parser.add_argument("--tif", action="store_true", help="save as .tif instead of .bmp")
    args = parser.parse_args()

    ext = ".tif" if args.tif else ".bmp"
    failed = 0
    for src in args.images:
        try:
            dst = to_gray8(src, args.output, ext)
            with Image.open(dst) as check:
                print(f"{src} -> {dst}  ({check.width} x {check.height}, mode {check.mode})")
        except Exception as e:
            print(f"{src}: failed ({e})", file=sys.stderr)
            failed += 1
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
