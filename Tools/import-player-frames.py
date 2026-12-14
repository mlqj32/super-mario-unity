"""Rebuild Mario's poses from SMB1 CHR tiles; keep catalog palettes and anchors.

Tile order: PlayerGraphicsTable in the bundled SMB disassembly (also present
in SMB2JReference/sm2main.asm). Repeated right tiles in standing/crouch/death
are mirrored by ChkForPlayerAttrib, not duplicated without flipping.
"""
from pathlib import Path
import json
from PIL import Image, ImageOps

ROOT = Path(__file__).resolve().parent.parent
CHR = (ROOT / 'ThirdParty/SMB1Reference/smb1.chr').read_bytes()
CATALOG = json.loads((ROOT / 'Assets/Resources/SpriteCatalog.json').read_text())

def pose(tiles, mirror=()):
    image = Image.new('L', (16, len(tiles) * 4))
    for i, t in enumerate(tiles):
        tile = Image.new('L', (8, 8))
        tile.putdata([((CHR[t*16+y] >> (7-x)) & 1) |
                      (((CHR[t*16+y+8] >> (7-x)) & 1) << 1)
                      for y in range(8) for x in range(8)])
        if i in mirror:
            tile = ImageOps.mirror(tile)
        image.paste(tile, (i % 2 * 8, i // 2 * 8))
    return image

BIG_STAND = pose([0, 1, 0x4c, 0x4d, 0x4a, 0x4a, 0x4b, 0x4b], (5, 7))

def style(words):
    return ('fiery' in words, next((s for s in ('star2', 'star3', 'star4') if s in words), 'normal'))

def main():
    entries = [e for e in CATALOG['entries'] if e['key'].startswith('Character Player ') and 'shrooming' not in e['key']]
    palettes = {}
    red=(216,40,0,255); skin=(252,152,56,255); brown=(136,112,0,255)
    tan=(252,216,168,255); white=(255,255,255,255)
    filters={
        'normal':{},
        'star2':{skin:(0,0,0,255),red:tan,brown:(200,76,12,255)},
        'star3':{skin:white,red:skin,brown:red},
        'star4':{skin:white,red:skin,brown:(0,168,0,255)},
    }
    for fiery in (False,True):
        for variant,mapping in filters.items():
            base=[tan,skin,red] if fiery else [red,skin,brown]
            palettes[(fiery,variant)]=[(0,0,0,0)]+[mapping.get(c,c) for c in base]
    changed = 0
    for e in entries:
        words = e['key'].split(); p = e['parts'][0]
        big = 'large' in words or 'fiery' in words
        mirror = ()
        if 'dead' in words:
            tiles = [0x9e, 0x9e, 0x9f, 0x9f]; mirror = (1, 3)
        elif 'crouching' in words:
            tiles = [8, 9, 0x58, 0x59, 0x5a, 0x5a]; mirror = (5,)
        elif 'climbing' in words:
            two = 'two' in words
            tiles = ([8, 9, 10, 11, 12, 13, 0x5e, 0x5f] if two else [8, 9, 0x28, 0x29, 0x2a, 0x2b, 0x5c, 0x5d]) if big else ([0x3a, 0x37, 0x92, 0x93] if two else [0x32, 0x33, 0x90, 0x91])
        elif 'jumping' in words:
            tiles = list(range(0x20, 0x28)) if big else [0x32, 0x41, 0x42, 0x43]
        elif 'running' in words:
            frame = 1 if 'two' in words else 2 if 'three' in words else 0
            if 'skidding' in words:
                tiles = list(range(0x18, 0x20)) if big else [0x3d, 0x3e, 0x3f, 0x40]
            else:
                tiles = list(range(frame*8, frame*8+8)) if big else [[0x32,0x33,0x34,0x35],[0x36,0x37,0x38,0x39],[0x3a,0x37,0x3b,0x3c]][frame]
        elif 'paddling' in words:
            frame = 1 if 'paddle1' in words else 2 if 'paddle2' in words else 0
            tiles = [[8,9,0x28,0x29,0x2a,0x2b,0x2c,0x2d],[8,9,10,11,12,0x30,0x2c,0x2d],[8,9,10,11,0x2e,0x2f,0x2c,0x2d]][frame] if big else [[0x32,0x33,0x44,0x45],[0x32,0x33,0x44,0x47],[0x32,0x33,0x48,0x49]][frame]
            if 'swim2' in words and (big or tiles[-2] != 0x48):
                # PlayerGfxHandler replaces sprite 7 (left foot), except the
                # small player's third paddle pose (SwimTileRepOffset).
                tiles[-2] = 0x31 if big else 0x46
        elif 'firing' in words and big:
            tiles = [8,9,0x28,0x29,0x2a,0x2b,0x0e,0x0f]
        elif big:
            tiles = [0,1,0x4c,0x4d,0x4a,0x4a,0x4b,0x4b]; mirror = (5,7)
        else:
            tiles = [0x3a,0x37,0x4f,0x4f]; mirror = (3,)
        indices = pose(tiles, mirror)
        # Preserve existing feet anchors/collision-independent sprite sizes.
        indices = indices.crop((0, indices.height-p['height'], p['width'], indices.height))
        image = Image.new('RGBA', indices.size)
        image.putdata([palettes[style(words)][v] for v in indices.get_flattened_data()])
        path = ROOT / ('Assets/Resources/' + p['file'] + '.png')
        if Image.open(path).tobytes() != image.tobytes():
            image.save(path); changed += 1
    print(f'MARIO_PLAYER_CHR_PASS poses={len(entries)} changed={changed}')

if __name__ == '__main__':
    main()
