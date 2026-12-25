"""Render original Starlight Companions sprite sheets with Python 3 and Pillow."""
from math import cos,sin,pi
from pathlib import Path
from PIL import Image,ImageDraw

S=4
OUT=Path(__file__).resolve().parent
counts=[6,8,8,4,5,8,6,6,6,8,8]
ink='#211d40'
milk='#fff7db'
gold='#ffcc61'
white='#fffdf3'

def render(name,row,i):
    fox=name=='Vesper'
    bun=name=='Halo'
    sun=name=='Sol'
    im=Image.new('RGBA',(192*S,208*S))
    d=ImageDraw.Draw(im)
    t=i*2*pi/counts[row]
    run=row in (1,2)
    wave=row==3
    nap=row==5
    jump=row==4
    look=row>=9
    angle=(i+8*(row-9))*pi/8
    dx,dy=(sin(angle),-cos(angle)) if look else (0,0)
    if run: dx=.94
    if row==7: dx=.72*sin(t)
    if row==8: dx=.4*sin(t);dy=.3
    if row==6: dy=-.45*sin(t/2)
    sleepy=[0,.38,.8,1,1,.8,.4,0][i] if nap else 0
    blink=(row==0 and i in (2,3)) or sleepy>.7 or (jump and i==2) or (wave and i==2)
    squash=[5,0,0,0,4][i] if jump else 0
    lift=([0,15,30,15,0][i] if jump else 8*sin(t)**2 if run else 0)
    if bun and jump: lift*=.41
    if fox and jump: lift*=.78
    sway=sin(t) if not look else 0
    tilt=(-.15*sin(t) if row in (6,8) else .055*sway if wave else .03*sway if run else 0)
    base=197-lift
    main,shade,accent,belly=('#373456','#252443','#75e9ff','#fff2df') if fox else ('#e7ddff','#ad98e5','#ff98bd','#fff8ff') if bun else ('#ffcf65','#f18a45','#ff6e58','#fff2bb')
    ox,oy,rot=96,base,0
    def point(x,y):
        return (round(S*(ox+x*cos(rot)-y*sin(rot))),round(S*(oy+x*sin(rot)+y*cos(rot))))
    def poly(pts,c,edge=None,w=3):
        q=[point(*p) for p in pts]
        d.polygon(q,c)
        if edge:d.line(q+[q[0]],edge,round(w*S),joint='curve')
    def curve(start,*segments):
        pts=[start]
        for seg in segments:
            if len(seg)==2:pts.append(seg);continue
            x,y=pts[-1];a,b,c,e,f,g=seg
            for k in range(1,21):
                u=k/20;v=1-u
                pts.append((v**3*x+3*v*v*u*a+3*v*u*u*c+u**3*f,v**3*y+3*v*v*u*b+3*v*u*u*e+u**3*g))
        return pts
    def line(pts,c=ink,w=2.4):
        q=[point(*p) for p in pts]
        d.line(q,c,round(S*w),joint='curve')
        for x,y in [q[0],q[-1]]:
            r=w*S/2;d.ellipse((x-r,y-r,x+r,y+r),c)
    def oval(x,y,rx,ry,c,edge=None,w=3,a=0):
        poly([(x+rx*cos(z)*cos(a)-ry*sin(z)*sin(a),y+rx*cos(z)*sin(a)+ry*sin(z)*cos(a)) for z in (k*pi/24 for k in range(48))],c,edge,w)
    def star(x,y,r,c,edge=None):
        poly([(x+r*cos(k*pi/4)*(.37 if k%2 else .84),y+r*sin(k*pi/4)*(.37 if k%2 else 1)) for k in range(8)],c,edge,1.7)
    def mirror(points,sign):return [(sign*x,y) for x,y in points]
    def moon(x,y,r,c):
        poly([(x+r*a,y+r*b) for a,b in curve((.38,-.95),(-1.44,-.85,-1.27,1.39,.32,.95),(.65,.85,.9,.61,.99,.29),(.14,.9,-.64,-.35,.38,-.95))],c)
    # The moving tail bases stay attached behind the pelvis.
    if fox:
        for side in [-1,1]:
            h=89+side*6*sway-10*sleepy
            def tail(pts,c,e=None):poly(mirror(pts,side),c,e)
            tail(curve((12,-19),(58,-33,33,-h+16,83,-h),(70,-h+25,112,-12,29,-8),(12,-19)),main,ink)
            tail(curve((80,-h+3),(66,-h+9,54,-h+16,51,-h+37),(63,-h+52),(63,-h+36),(74,-h+49),(75,-h+33),(82,-h+39),(82,-h+19,76,-h+16,80,-h+3)),'#4090ec')
            tail(curve((79,-h+4),(61,-h+14,59,-h+17,56,-h+29),(66,-h+23),(64,-h+36),(73,-h+25),(78,-h+32),(76,-h+18,74,-h+15,79,-h+4)),accent)
            star(side*62,-31,4,accent)
    elif bun:
        oval(-39,-28+3*sway,18,17,white,ink)
        star(-43,-30+3*sway,8,gold)
    else:
        poly(curve((-13,-15),(-48,5,-84,-17,-74,-55+7*sway),(-49,-54,-43,-33,-18,-40)),accent,ink)
        poly(curve((-19,-14),(-57,-10,-68,-33,-71,-49+7*sway),(-53,-28,-38,-32,-18,-35)),main,ink,2)
    for side in [-1,1]:
        foot=side*20+side*14*cos(t) if run else side*22
        liftfoot=max(0,side*sin(t))*10 if run else 0
        oval(foot,-10-liftfoot,16,9,shade,ink,3,side*.19-(.45*cos(t)*side if run else 0))
    oval(0,-36,37,32,shade,ink)
    oval(0,-39,34,29,main)
    oval(dx*4,-31,22,21,belly)
    for side in [-1,1]:
        if wave and side==1:continue
        if row==8 and side==1:continue
        oval(side*(30-9*cos(t)*run),-31+side*10*sway*run,10,16,main,ink,2.8,-side*(.45+(.65 if jump and i in (1,2,3) else 0)))
    # Collar and pendant.
    oval(0,-55,31,10,'#3b4282' if not fox else '#853151',ink,2.5)
    star(dx*5,-44,10,gold if not sun else white,ink)
    # Head, ears and gills share a pivot while the body stays planted.
    ox+=dx*5
    oy-= (90 if bun else 99 if fox else 92)+2*sway+6*(row==6)*sin(t/2)-sleepy*14-squash-dy*5
    rot=tilt
    if bun:
        for side in [-1,1]:
            a=side*(.18+.055*sway*side+.99*sleepy+.30*jump+.12*run)+.12*dx
            x=side*19+sin(a)*23;y=-26-cos(a)*23
            oval(x,y,15,40,main,ink,3.2,a)
            oval(x,y,8,31,'#b69ce4',None,0,a)
            oval(x,y+1,6,26,'#ffbad6',None,0,a)
            oval(x-3+sin(a)*18,y-18*cos(a),2,5,white,None,0,a)
    if fox:
        for side in [-1,1]:
            h=68+side*3*sway-24*sleepy
            poly(mirror(curve((11,-32),(21,-48,36,-h,49,-h),(55,-h+20,52,-25,44,-10)),side),main,ink,3.6)
            poly(mirror(curve((22,-32),(29,-44,40,-h+8,45,-h+8),(48,-h+23,47,-30,41,-18)),side),'#b17498')
            poly(mirror([(27,-31),(37,-42),(36,-33),(44,-37),(39,-20)],side),belly)
    if sun:
        for side in [-1,1]:
            for k in range(3):
                a=(-.83+k*.83)+.09*sway+.35*sleepy
                x=side*(46+19*cos(a));y=-5+31*sin(a)
                oval(x,y,20,10,'#eb5455',ink,3,side*a)
                oval(x,y-2,17,7,'#ff8462',None,0,side*a)
                oval(x+side*7*cos(a),y+7*sin(a)-2,5,3.5,'#ffe689',None,0,side*a)
    if fox:
        head=curve((0,-46),(32,-46,45,-28,50,-10),(57,-4),(51,-2),(61,8),(51,10),(55,15),(41,37,15,39,0,43))
        poly(head+mirror(head[::-1],-1),main,ink,3.6)
        for side in [-1,1]:
            poly(mirror([(15,-40),(40,-23),(31,-25),(44,-12),(25,-20)],side),'#514b74')
    else:
        oval(0,1,54 if bun else 58,44,shade,ink,3.5)
        oval(0,-2,52 if bun else 56,40,main)
        oval(-14,-24,20,10,'#f5edff' if bun else '#ffe895',None,0,-.23)
    if bun:
        oval(-40,-30,11,10,'#6555a3',ink,2)
        moon(-40,-30,8,gold)
        star(-29,-37,5,white,ink)
    fx=dx*19;fy=dy*15+sleepy*5
    if fox:
        for side in [-1,1]:
            poly([(fx*.6*(1-abs(x)/55)+side*x,y+fy*.64) for x,y in curve((0,11),(17,5,29,8,50,3),(47,9),(54,10),(39,28,19,33,0,40))],belly)
        oval(fx*.62,fy*.72+21,19,13,belly)
        moon(fx*.62,fy*.57-24,9,'#ff546b')
        star(fx*.62+4,fy*.57-27,3.5,'#ffbc80')
    elif sun:
        for k in range(8):
            a=k*pi/4
            line([(fx*.55+cos(a)*9,fy*.58-23+sin(a)*9),(fx*.55+cos(a)*12,fy*.58-23+sin(a)*12)],'#de602e',2.2)
        oval(fx*.55,fy*.58-23,6,6,white,'#e97232',1.7)
    else:
        star(fx*.55,fy*.58-21,7,white)
    for side in [-1,1]:
        x=fx+side*(22-4*abs(dx));y=fy+3
        scale=1-.27*max(0,dx*side)
        oval(x+side*6,y+12,7*scale,3.4,'#ef8891' if sun else '#f59cac')
        if blink:
            h=5 if sleepy else -6
            line(curve((x-8,y),(x-4,y+h,x+4,y+h,x+8,y)),ink,3.4)
        else:
            iris=gold if fox else '#7864ce' if bun else '#ad443e'
            oval(x,y,10*scale,12,ink)
            oval(x+dx*1.6,y+dy*2+1,8*scale,9,iris)
            oval(x+dx*2,y+dy*2-1,4.9*scale,7,ink)
            oval(x-3*scale+dx,y-4+dy,3*scale,3,white)
            oval(x+3,y+5,1.5,1.5,white)
            if fox:line([(x+side*7*scale,y-5),(x+side*12*scale,y-9)],ink,2.5)
        if sun:
            for k in range(3):oval(x+side*(10+3*k),y+5-(k%2)*3,1.3,1.3,milk)
    y=fy+11
    if not sun:poly([(fx-4,y-3),(fx+4,y-3),(fx,y+1)],ink)
    if (wave or jump) and i in (1,2):
        oval(fx,y+4,6,6,ink);oval(fx,y+6,4,2.6,'#fa7488')
    elif sun:line(curve((fx-8,y+1),(fx-6,y+6,fx+6,y+6,fx+8,y+1)),ink,2.5)
    else:line(curve((fx-7,y+2),(fx-5,y+5,fx-2,y+4,fx,y+1),(fx+2,y+4,fx+5,y+5,fx+7,y+2)),ink,2.2)
    ox,oy,rot=96,base,0
    if wave:
        x=[38,51,39,48][i];y=[-38,-61,-68,-50][i]
        line([(28,-39),(x,y)],ink,21);line([(28,-39),(x,y)],main,15)
        oval(x,y,12,13,main,ink,2.5)
        oval(x,y+2,5,4,'#f599aa')
        for j in [-1,0,1]:oval(x+j*5,y-5+abs(j)*2,1.8,2,'#f599aa')
    if row==8:oval(13+4*sway,-53-5*sin(t/2),11,13,main,ink,2.5,.5)
    if row==2:im=im.transpose(Image.Transpose.FLIP_LEFT_RIGHT)
    return im.resize((192,208),Image.Resampling.LANCZOS)

if __name__=='__main__':
    for name in ['Vesper','Sol','Halo']:
        sheet=Image.new('RGBA',(1536,2288))
        for row,n in enumerate(counts):
            for i in range(n):
                a=render(name,row,i)
                box=a.getchannel('A').point(lambda x:255 if x>20 else 0).getbbox()
                if min(box[0],box[1],192-box[2],208-box[3])<2:print(name,row,i,box)
                sheet.paste(a,(192*i,208*row))
        sheet.paste(render(name,0,0),(1152,0))
        sheet.paste((0,0,0,0),(0,0,*sheet.size),sheet.getchannel('A').point(lambda a:255 if a==0 else 0))
        sheet.save(OUT/(name+'.png'))

