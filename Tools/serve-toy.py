"""Local-only HTTP preview. /mobile/index.html simulates mobile detection for layout QA."""
from http.server import ThreadingHTTPServer,SimpleHTTPRequestHandler
from pathlib import Path
import argparse
import webbrowser

parser=argparse.ArgumentParser()
parser.add_argument('--port',type=int,default=18765)
parser.add_argument('--open',action='store_true',help='Open the local game in the default browser')
args=parser.parse_args()
root=Path(__file__).resolve().parents[1]/'Builds'/'Toy'

class Handler(SimpleHTTPRequestHandler):
    extensions_map={**SimpleHTTPRequestHandler.extensions_map,'.wasm':'application/wasm','.data':'application/octet-stream','.js':'application/javascript'}
    def __init__(self,*a,**kw):super().__init__(*a,directory=str(root),**kw)
    def end_headers(self):
        self.send_header('Cache-Control','no-store')
        super().end_headers()
    def do_GET(self):
        mobile=self.path.startswith('/mobile/')
        if mobile:self.path=self.path[len('/mobile'):]
        if mobile and self.path.split('?')[0]=='/index.html':
            source=(root/'index.html').read_text('utf-8')
            source=source.replace('<head>','<head><script>Object.defineProperty(navigator,"userAgent",{value:"Android Mobile Toy Layout QA"});</script>',1)
            data=source.encode('utf-8');self.send_response(200)
            self.send_header('Content-Type','text/html; charset=utf-8');self.send_header('Content-Length',str(len(data)))
            self.end_headers();self.wfile.write(data)
        else:super().do_GET()

server=ThreadingHTTPServer(('127.0.0.1',args.port),Handler)
url=f'http://127.0.0.1:{server.server_port}/index.html'
print(f'Toy preview: {url}',flush=True)
if args.open:webbrowser.open(url)
try:server.serve_forever()
except KeyboardInterrupt:pass
finally:server.server_close()
