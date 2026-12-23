import bpy,sys,os,numpy as np
A=sys.argv[sys.argv.index('--')+1:]; out,cols=A[0],int(A[1]); fs=A[2:]
ims=[]
for f in fs:
    i=bpy.data.images.load(f); w,h=i.size; a=np.empty(w*h*4,np.float32); i.pixels.foreach_get(a); ims.append(a.reshape(h,w,4)[::2,::2])
h=max(i.shape[0] for i in ims); w=max(i.shape[1] for i in ims); rows=-(-len(ims)//cols); S=np.zeros((rows*h,cols*w,4),np.float32); S[...,3]=1
for k,i in enumerate(ims): r,c=k//cols,k%cols; y=(rows-1-r)*h; S[y:y+i.shape[0],c*w:c*w+i.shape[1]]=i
o=bpy.data.images.new('s',cols*w,rows*h); o.pixels.foreach_set(S.ravel()); o.filepath_raw=out; o.file_format='PNG'; o.save()
