import struct,zlib,pathlib
def chunk(t,d): return struct.pack('!I',len(d))+t+d+struct.pack('!I',zlib.crc32(t+d)&0xffffffff)
for n in (192,512):
 rows=[]
 for y in range(n):
  row=bytearray()
  for x in range(n):
   u,v=x/n,y/n
   mark=.24<v<.76 and (abs(u-(.29+.40*(v-.24)/.52))<.055 or abs(u-(.71-.40*(v-.24)/.52))<.055) and v<.51
   mark=mark or (.49<v<.77 and abs(u-.5)<.055)
   row.extend((245,250,247) if mark else (24,59,54))
  rows.append(b'\0'+row)
 data=b'\x89PNG\r\n\x1a\n'+chunk(b'IHDR',struct.pack('!2I5B',n,n,8,2,0,0,0))+chunk(b'IDAT',zlib.compress(b''.join(rows)))+chunk(b'IEND',b'')
 pathlib.Path(__file__).with_name('wwwroot').joinpath(f'icon-{n}.png').write_bytes(data)
