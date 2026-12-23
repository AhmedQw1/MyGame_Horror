import bpy,sys,glob,os,numpy as np
for f in sorted(glob.glob(sys.argv[-1]+'/*/*_mask.png')):
    i=bpy.data.images.load(f); i.colorspace_settings.name='Non-Color'; a=np.array(i.pixels[:],dtype='f4').reshape(-1,4)[::53].mean(0)
    if a[0]>.08 or a[1]<.5 or a[3]>.6: print('MASK',os.path.basename(f),a.round(2))
    bpy.data.images.remove(i)
