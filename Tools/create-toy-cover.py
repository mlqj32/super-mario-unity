"""Compose the 4:3 Toy upload cover from real project gameplay captures."""
from pathlib import Path
from PIL import Image,ImageDraw,ImageFont,ImageFilter
import math

ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'Builds'
OUT.mkdir(exist_ok=True)
W,H=1200,900
im=Image.new('RGB',(W,H))
pixels=im.load()
for y in range(H):
    for x in range(W):
        violet=math.exp(-((x-1150)**2/(700**2)+(y-40)**2/(430**2)))
        teal=math.exp(-((x-30)**2/(650**2)+(y-920)**2/(450**2)))
        pixels[x,y]=(int(12+21*violet+3*teal),int(20+11*violet+18*teal),int(37+22*violet+23*teal))
draw=ImageDraw.Draw(im)
REG='C:/Windows/Fonts/msyh.ttc'
BOLD='C:/Windows/Fonts/msyhbd.ttc'
def font(size,bold=False):return ImageFont.truetype(BOLD if bold else REG,size)
def text(x,y,value,size,color='#eef4ff',bold=False):
    draw.text((x,y),value,font=font(size,bold),fill=color,anchor='lt')
def centered(x,y,value,size,color='#eef4ff',bold=False):
    draw.text((x,y),value,font=font(size,bold),fill=color,anchor='mt')
def rounded(box,r,fill,outline=None,width=1):draw.rounded_rectangle(box,radius=r,fill=fill,outline=outline,width=width)

# Quiet pixel-grid texture stays behind the title and gameplay.
for x in range(24,W,32):
    for y in range(22,H,32):
        if y<300 or y>748:draw.rectangle((x,y,x+1,y+1),fill='#29354b')
icon=Image.open(ROOT/'Assets/WebGLTemplates/MarioToy/icon-512.png').convert('RGBA').resize((48,48),Image.Resampling.NEAREST)
im.paste(icon,(58,40),icon)
text(120,49,'三部经典 · 一次集结',23,'#a8bbd4',True)
text(58,113,'超级马里奥',84,bold=True)
text(61,218,'Toy选关版',54,'#ffd18b',True)
draw.rectangle((64,292,180,297),fill='#ff83ab')
draw.rectangle((190,292,208,297),fill='#72e2e0')

# A single strong promise, separate from the screenshots.
rounded((900,72,1140,280),24,'#263044','#4e576b',2)
draw.rectangle((918,90,930,102),fill='#ffd18b')
draw.rectangle((1110,250,1122,262),fill='#ff83ab')
centered(1020,98,'68',100,'#ffd18b',True)
centered(1020,222,'关 · 自由选择',23,'#ecf3ff',True)

cards=[
    ('初代','32关','#ffd18b','Validation/PlayerFullAuditFinal/1-1-running.png','经典跳跃冒险'),
    ('日版二代','32关','#72e2e0','Validation/PlayerFullAuditFinal/J-1-1.png','挑战进阶关卡'),
    ('猫里奥','4关','#ff9bb9','Validation/PlayerSyobonFinal/syobon-stage-1.png','意想不到的陷阱'),
]
for i,(title,count,accent,source,caption) in enumerate(cards):
    x=60+i*368;y=332;cw=344;ch=409
    shadow=Image.new('RGBA',(W,H));sd=ImageDraw.Draw(shadow)
    sd.rounded_rectangle((x-2,y+10,x+cw+2,y+ch+12),radius=20,fill=(0,0,0,120))
    im=Image.alpha_composite(im.convert('RGBA'),shadow.filter(ImageFilter.GaussianBlur(12))).convert('RGB');draw=ImageDraw.Draw(im)
    rounded((x,y,x+cw,y+ch),18,'#1c2940','#45526b',1)
    rounded((x+16,y-2,x+73,y+3),2,accent)
    text(x+18,y+16,title,27,accent,True)
    draw.text((x+cw-18,y+22),count,font=font(19,True),fill='#b7c6dc',anchor='rt')
    shot=Image.open(ROOT/source).convert('RGB').resize((328,308),Image.Resampling.NEAREST)
    im.paste(shot,(x+8,y+59));draw=ImageDraw.Draw(im)
    text(x+18,y+381,caption,17,'#a8bad2')

centered(600,782,'点开即玩，选一关就出发。',33,'#edf5ff',True)
centered(600,841,'手机触控   /   电脑键盘',22,'#a7bad3')
png=OUT/'超级马里奥Toy选关版-封面.png'
jpg=OUT/'超级马里奥Toy选关版-封面.jpg'
im.save(png,optimize=True)
im.save(jpg,quality=95,subsampling=0,optimize=True)
print(f'Cover: {W}x{H} (4:3)')
for path in (png,jpg):print(f'{path.name}: {path.stat().st_size:,} bytes')
