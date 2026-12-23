import bpy,glob,os,numpy as np
A=os.path.dirname(os.path.abspath(__file__))
for f in glob.glob(A+'/tex/*_arm.jpg'):
    i=bpy.data.images.load(f); i.colorspace_settings.name='Non-Color'; w,h=i.size; a=np.empty(w*h*4,np.float32); i.pixels.foreach_get(a); a=a.reshape(h,w,4)[::2,::2]
    o=np.zeros_like(a); o[...,0]=a[...,2]; o[...,1]=a[...,0]; o[...,3]=1-a[...,1]; h,w=o.shape[:2]
    # alpha 0 would be fine, but colour under it must survive saving
    m=bpy.data.images.new('m',w,h,alpha=True); m.colorspace_settings.name='Non-Color'; m.alpha_mode='CHANNEL_PACKED'; m.pixels.foreach_set(o.ravel()); m.filepath_raw=f.replace('_arm.jpg','_mask.png'); m.file_format='PNG'; m.save()
