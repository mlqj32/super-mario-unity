"""Validate Toy's upload shape and build a reproducible root-index ZIP."""
from pathlib import Path
import hashlib,json,zipfile,shutil

root=Path(__file__).resolve().parents[1]
build=root/'Builds'/'Toy'
notices=[root/'ThirdParty'/'NOTICE.md',root/'ThirdParty'/'FullScreenMario'/'LICENSE',
         root/'ThirdParty'/'SyobonActionMono'/'LICENSE',
         *sorted((root/'ThirdParty'/'FusionPixel').rglob('*.txt'))]
(build/'ThirdPartyNotices.txt').write_text('\n\n'.join(
    '===== '+p.relative_to(root).as_posix()+' =====\n'+p.read_text('utf-8') for p in notices),'utf-8')
files=sorted(p for p in build.rglob('*') if p.is_file())
assert (build/'index.html').stat().st_size<1_000_000,'index.html must be below 1 MB'
assert '{{{' not in (build/'index.html').read_text('utf-8'),'Unprocessed Unity template'
assert any(p.suffix=='.wasm' for p in files),'Missing compiled WebAssembly'
assert any(p.suffix=='.data' for p in files),'Missing Unity asset data'
assert not any(p.suffix in ('.br','.gz','.unityweb','.exe','.dll') for p in files),'Unsupported compressed or native build file'
total=sum(p.stat().st_size for p in files)
assert total<=50_000_000,f'Unpacked build exceeds conservative 50 MB limit: {total}'
destination=root/'Builds'/'超级马里奥Toy选关版.zip'
shutil.copyfile(build/'icon-512.png',root/'Builds'/'超级马里奥Toy选关版-图标.png')
with zipfile.ZipFile(destination,'w',zipfile.ZIP_DEFLATED,compresslevel=9) as archive:
    for path in files:archive.write(path,path.relative_to(build).as_posix())
with zipfile.ZipFile(destination) as archive:
    assert 'index.html' in archive.namelist()
    assert archive.testzip() is None
report={'archive':str(destination),'zipBytes':destination.stat().st_size,'unpackedBytes':total,
        'sha256':hashlib.sha256(destination.read_bytes()).hexdigest(),
        'files':[{'path':p.relative_to(build).as_posix(),'bytes':p.stat().st_size} for p in files]}
(root/'Validation'/'toy-package.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),'utf-8')
print(json.dumps(report,ensure_ascii=False,indent=2))
