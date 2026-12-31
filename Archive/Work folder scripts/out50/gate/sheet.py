import bpy,sys,numpy as np
a=sys.argv[sys.argv.index('--')+1:]; n=int(a[1]); fs=a[2:]; P=[]
for f in fs:
    i=bpy.data.images.load(f); w,h=i.size; b=np.empty(w*h*4,np.float32); i.pixels.foreach_get(b); P.append(b.reshape(h,w,4))
h,w=P[0].shape[:2]; R=-(-len(P)//n); o=np.zeros((R*h,n*w,4),np.float32); o[...,3]=1
for k,p in enumerate(P): r=R-1-k//n; o[r*h:(r+1)*h,(k%n)*w:(k%n+1)*w]=p
i=bpy.data.images.new('o',n*w,R*h); i.pixels.foreach_set(o.ravel()); i.filepath_raw=a[0]; i.file_format='JPEG'; i.save()
