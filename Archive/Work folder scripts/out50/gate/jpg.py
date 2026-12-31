import bpy,sys
a=sys.argv[sys.argv.index('--')+1:]
s=bpy.context.scene; s.view_settings.view_transform='Standard'; s.render.image_settings.file_format='JPEG'; s.render.image_settings.quality=88
for f in a: i=bpy.data.images.load(f); i.save_render(f.replace('/gate/','/page/g/').replace('.png','.jpg'),scene=s)
