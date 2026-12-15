"""Add the SMB2J green spring palette to the existing spring artwork.

SMB2J EnemyGfxHandler selects sprite palette 1 in worlds 2/3/7,
otherwise palette 2. GroundPaletteData differs only at $1a vs $16;
the shared white/orange coil and background pedestal stay unchanged.
"""
from pathlib import Path
import json
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
RESOURCES = ROOT / 'Assets/Resources'


def main():
    catalog_path = RESOURCES / 'SpriteCatalog.json'
    catalog = json.loads(catalog_path.read_text(encoding='utf-8'))
    source = next(e for e in catalog['entries'] if e['key'] == 'Solid Springboard normal')
    entry = json.loads(json.dumps(source))
    entry['key'] = 'Solid Springboard green'
    changed = 0
    for part in entry['parts']:
        if part['name'] == 'middle':
            continue
        image = Image.open(RESOURCES / (part['file'] + '.png')).convert('RGBA')
        pixels = list(image.get_flattened_data())
        assert (216, 40, 0, 255) in pixels, 'Missing source red spring palette'
        image.putdata([(0, 168, 0, 255) if p == (216, 40, 0, 255) else p for p in pixels])
        part['file'] = 'Pixels/spring-green-' + part['name']
        target = RESOURCES / (part['file'] + '.png')
        if not target.exists() or Image.open(target).convert('RGBA').tobytes() != image.tobytes():
            image.save(target)
            changed += 1
    catalog['entries'] = [e for e in catalog['entries'] if e['key'] != entry['key']] + [entry]
    text = json.dumps(catalog, ensure_ascii=False, separators=(',', ':'))
    if catalog_path.read_text(encoding='utf-8') != text:
        catalog_path.write_text(text, encoding='utf-8')
    print(f'SPRING_PALETTE_PASS changed={changed}')


if __name__ == '__main__':
    main()
