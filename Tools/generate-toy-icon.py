"""One pixel-grid design shared by the header, browser icon and Unity product icon."""
from pathlib import Path
from PIL import Image, ImageDraw

root=Path(__file__).resolve().parents[1]
template=root/'Assets/WebGLTemplates/MarioToy'
branding=root/'Assets/Branding'
branding.mkdir(exist_ok=True)
image=Image.new('RGBA',(32,32),(0,0,0,0))
draw=ImageDraw.Draw(image)
svg=['<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 32 32" shape-rendering="crispEdges"><title>像素游戏手柄</title>']
def rect(x,y,w,h,color):
    draw.rectangle((x,y,x+w-1,y+h-1),fill=color)
    svg.append(f'<rect x="{x}" y="{y}" width="{w}" height="{h}" fill="{color}"/>')
def polygon(points,color):
    # Rasterize through scanlines so integer SVG edges and PNG pixels match.
    for y in range(32):
        hits=[]
        for (x1,y1),(x2,y2) in zip(points,points[1:]+points[:1]):
            if min(y1,y2)<=y+.5<max(y1,y2):hits.append(x1+(y+.5-y1)*(x2-x1)/(y2-y1))
        hits.sort()
        for start,end in zip(hits[::2],hits[1::2]):
            for x in range(32):
                if start<=x+.5<end:image.putpixel((x,y),tuple(bytes.fromhex(color[1:]))+(255,))
    svg.append('<polygon points="'+' '.join(f'{x},{y}' for x,y in points)+f'" fill="{color}"/>')
polygon([(4,0),(28,0),(28,2),(30,2),(30,4),(32,4),(32,28),(30,28),(30,30),(28,30),(28,32),(4,32),(4,30),(2,30),(2,28),(0,28),(0,4),(2,4),(2,2),(4,2)],'#172237')
rect(5,2,22,1,'#293b56')
polygon([(8,8),(24,8),(24,9),(27,9),(27,11),(28,11),(28,14),(29,14),(29,24),(27,24),(27,25),(23,25),(23,23),(21,23),(21,21),(11,21),(11,23),(9,23),(9,25),(5,25),(5,24),(3,24),(3,14),(4,14),(4,11),(5,11),(5,9),(8,9)],'#7187a9')
polygon([(8,9),(24,9),(24,10),(26,10),(26,12),(27,12),(27,15),(28,15),(28,22),(26,22),(26,23),(24,23),(24,21),(22,21),(22,19),(10,19),(10,21),(8,21),(8,23),(6,23),(6,22),(4,22),(4,15),(5,15),(5,12),(6,12),(6,10),(8,10)],'#dce8f5')
rect(8,9,16,1,'#ffffff');rect(5,16,2,5,'#b2c6de');rect(25,18,2,3,'#b2c6de')
rect(8,12,3,8,'#20324c');rect(6,14,7,3,'#20324c')
rect(9,13,1,2,'#72e2e0');rect(7,15,2,1,'#72e2e0')
rect(23,11,3,3,'#a74068');rect(23,11,3,2,'#ff83ab')
rect(19,14,3,3,'#a96e34');rect(19,14,3,2,'#ffd181')
rect(14,17,2,1,'#536982');rect(17,17,2,1,'#536982')
svg.append('</svg>')
(template/'gamepad.svg').write_text('\n'.join(svg),'utf-8')
for size,name in [(32,'favicon.png'),(180,'apple-touch-icon.png'),(512,'icon-512.png')]:
    image.resize((size,size),Image.Resampling.NEAREST).save(template/name)
image.resize((512,512),Image.Resampling.NEAREST).save(branding/'ToyGamepad.png')
print('Generated pixel gamepad SVG and 32/180/512px icons')
