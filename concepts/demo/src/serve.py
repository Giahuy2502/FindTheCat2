# mở demo tại http://localhost:5179 ; hàng chờ lớn để tải dồn nhiều ảnh không bị từ chối
import os,functools
from http.server import ThreadingHTTPServer,SimpleHTTPRequestHandler as H
class S(ThreadingHTTPServer): request_queue_size=512;daemon_threads=True
class Q(H):
    protocol_version='HTTP/1.1'
    def log_message(self,*a): pass
    def end_headers(self): self.send_header('Cache-Control','no-cache');super().end_headers()
S(('127.0.0.1',5179),functools.partial(Q,directory=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'))).serve_forever()
