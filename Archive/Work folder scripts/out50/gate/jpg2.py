import bpy,sys,os
H="C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/out50/"
s=bpy.context.scene; s.view_settings.view_transform='Standard'; s.render.image_settings.file_format='JPEG'; s.render.image_settings.quality=88
G={'1':'2','2':'3','3':'1'}   # look -> gate scene
for n in '123':
    for src,dst in [(f'T{n}_{k}',f'{n}_t{k}') for k in('car','near','side')]+[(f'G{G[n]}_{k}',f'{n}_g{k}') for k in('car','left','right','door')]:
        p=H+'gate/'+src+'.png'
        if os.path.exists(p): bpy.data.images.load(p).save_render(H+'page/g/'+dst+'.jpg',scene=s)
        else: print('NO',src)
