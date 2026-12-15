"""Extract SMB2J's two wind leaves (SimulateWind, sprite palette 1)."""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]


def main():
    chr_data = (ROOT / 'ThirdParty/SMB2JReference/SM2CHAR1.chr').read_bytes()
    # GroundPaletteData sprite palette 1: transparent, $1a, $30, $27.
    # Match the RGB palette used by the Japanese terrain importer.
    palette = [(0, 0, 0, 0), (12, 147, 0, 255), (255, 254, 255, 255), (234, 158, 34, 255)]
    changed = 0
    for tile in (0x7a, 0x7b):
        data = chr_data[tile * 16:(tile + 1) * 16]
        image = Image.new('RGBA', (8, 8))
        image.putdata([palette[((data[y] >> (7-x)) & 1) | (((data[y+8] >> (7-x)) & 1) << 1)]
                       for y in range(8) for x in range(8)])
        target = ROOT / f'Assets/Resources/Pixels/wind-leaf-{tile:02x}.png'
        if not target.exists() or Image.open(target).convert('RGBA').tobytes() != image.tobytes():
            image.save(target)
            changed += 1
    print(f'WIND_LEAF_IMPORT_PASS changed={changed}')


if __name__ == '__main__':
    main()
