#!/usr/bin/env python3
"""Audit alpha occupancy and connected artwork components in layered pedal PNGs."""
from __future__ import annotations
import collections, pathlib, struct, sys, zlib

ROOT = pathlib.Path(__file__).resolve().parents[2] / "data/assets/pedals/layered-preview"

def decode(path):
    data = path.read_bytes()
    if data[:8] != b"\x89PNG\r\n\x1a\n":
        raise ValueError(f"{path}: invalid PNG signature")
    pos, w, h, depth, color, interlace = 8, 0, 0, 0, 0, 0
    chunks = []
    while pos < len(data):
        n = struct.unpack(">I", data[pos:pos+4])[0]; pos += 4
        kind = data[pos:pos+4]; pos += 4
        chunk = data[pos:pos+n]; pos += n
        pos += 4
        if kind == b"IHDR":
            w,h,depth,color,_,_,interlace = struct.unpack(">IIBBBBB", chunk)
        elif kind == b"IDAT": chunks.append(chunk)
        elif kind == b"IEND": break
    if depth != 8 or interlace != 0 or color not in (2, 6):
        raise ValueError(f"{path}: unsupported PNG depth/color/interlace {depth}/{color}/{interlace}")
    bpp = 4 if color == 6 else 3
    raw = zlib.decompress(b"".join(chunks))
    stride = w*bpp
    rows=[]; prior=bytearray(stride); offset=0
    for _ in range(h):
        filt=raw[offset]; offset+=1
        row=bytearray(raw[offset:offset+stride]); offset+=stride
        for i in range(stride):
            a=row[i-bpp] if i>=bpp else 0
            b=prior[i]
            c=prior[i-bpp] if i>=bpp else 0
            if filt==1: row[i]=(row[i]+a)&255
            elif filt==2: row[i]=(row[i]+b)&255
            elif filt==3: row[i]=(row[i]+((a+b)//2))&255
            elif filt==4:
                p=a+b-c; pa=abs(p-a); pb=abs(p-b); pc=abs(p-c)
                pr=a if pa<=pb and pa<=pc else (b if pb<=pc else c)
                row[i]=(row[i]+pr)&255
            elif filt!=0: raise ValueError(f"unknown PNG filter {filt}")
        rows.append(row); prior=row
    alpha = bytearray(w*h)
    if color == 6:
        for y,row in enumerate(rows):
            for x in range(w): alpha[y*w+x]=row[x*4+3]
    else:
        alpha[:] = b"\xff"*(w*h)
    return w,h,alpha

def bounds(mask,w,h):
    xs=[]; ys=[]
    for idx,v in enumerate(mask):
        if v:
            ys.append(idx//w); xs.append(idx%w)
    return None if not xs else (min(xs),min(ys),max(xs)+1,max(ys)+1)

def components(alpha,w,h,threshold=250):
    seen=bytearray(w*h); found=[]
    for start,a in enumerate(alpha):
        if a<threshold or seen[start]: continue
        stack=[start]; seen[start]=1; minx=maxx=start%w; miny=maxy=start//w; count=0
        while stack:
            p=stack.pop(); x=p%w; y=p//w; count+=1
            minx=min(minx,x); maxx=max(maxx,x); miny=min(miny,y); maxy=max(maxy,y)
            for yy in range(max(0,y-1),min(h,y+2)):
                for xx in range(max(0,x-1),min(w,x+2)):
                    q=yy*w+xx
                    if not seen[q] and alpha[q]>=threshold:
                        seen[q]=1; stack.append(q)
        if count>=25: found.append((count,minx,miny,maxx+1,maxy+1))
    return sorted(found,reverse=True)[:5]

def main():
    if not ROOT.exists(): raise SystemExit(f"Missing asset directory: {ROOT}")
    for folder in sorted(p for p in ROOT.iterdir() if p.is_dir()):
        print(f"\n[{folder.name}]")
        pair={}
        for name in ("base.png","top.png"):
            path=folder/name
            if not path.exists(): print(f"  MISSING {name}"); continue
            w,h,a=decode(path); pair[name]=(w,h,a)
            hist=collections.Counter(a)
            opaque=bounds([v>=250 for v in a],w,h)
            nonzero=bounds([v>0 for v in a],w,h)
            mid=bounds([v>=128 for v in a],w,h)
            print(f"  {name}: {w}x{h}, alpha0={hist[0]}, alpha1-254={sum(v for k,v in hist.items() if 0<k<255)}, alpha255={hist[255]}")
            print(f"    bbox alpha>0={nonzero}; alpha>=128={mid}; alpha>=250={opaque}")
            print(f"    largest opaque components (pixels,x0,y0,x1,y1)={components(a,w,h)}")
        if "base.png" in pair and "top.png" in pair:
            bw,bh,ba=pair["base.png"]; tw,th,ta=pair["top.png"]
            if (bw,bh)!=(tw,th): print("  ERROR: canvas dimensions differ")
            else:
                bb=bounds([v>=250 for v in ba],bw,bh); tb=bounds([v>=250 for v in ta],tw,th)
                if bb and tb:
                    br=(bb[2]-bb[0])/(bb[3]-bb[1]); tr=(tb[2]-tb[0])/(tb[3]-tb[1])
                    print(f"  opaque bbox size ratio top/base: width={(tb[2]-tb[0])/(bb[2]-bb[0]):.3f}, height={(tb[3]-tb[1])/(bb[3]-bb[1]):.3f}, aspect base={br:.3f}, top={tr:.3f}")
if __name__=="__main__": main()
