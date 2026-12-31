import bpy, sys, math
from mathutils import Vector
from mathutils.bvhtree import BVHTree
bpy.ops.wm.open_mainfile(filepath=sys.argv[sys.argv.index('--')+1])
o=bpy.data.objects['Body']; me=o.data; M=o.matrix_world; n=len(me.vertices); par=list(range(n))
def f(a):
    while par[a]!=a: par[a]=par[par[a]]; a=par[a]
    return a
for e in me.edges: par[f(e.vertices[0])]=f(e.vertices[1])
isl={}
for v in me.vertices: isl.setdefault(f(v.index),[]).append(v.index)
mats=[m.name for m in me.materials]; pm={}
for p in me.polygons: pm.setdefault(f(p.vertices[0]),set()).add(mats[p.material_index])
for k,vs in sorted(isl.items(), key=lambda q:-len(q[1])):
    c=[M@me.vertices[i].co for i in vs]; lo=[min(p[i] for p in c) for i in range(3)]; hi=[max(p[i] for p in c) for i in range(3)]
    if hi[2]>1.62 and lo[1]<-0.55 and hi[1]<0.6 and hi[2]-lo[2]<.5: print('ISL',k,len(vs),[round(x,3) for x in lo],[round(x,3) for x in hi],pm.get(k))
# the inner side of the roof above the front seats: cast up from the head
polys=[p.vertices[:] for p in me.polygons]; T=BVHTree.FromPolygons([M@v.co for v in me.vertices],polys)
for x in (-.75,-.6,-.45,-.3,-.15,.15,.3,.45,.6,.75):
    r=[]
    for y in (-1.55,-1.5,-1.45,-1.4,-1.35,-1.3,-1.2,-1.1,-1.0,-.9):
        h=T.ray_cast(Vector((x,y,1.55)),Vector((0,0,1)),1.0); r.append('  -  ' if h[0] is None else '%.3f%s'%(h[0].z,mats[me.polygons[h[2]].material_index][3:4] or 'V'))
    print('ROOF x',x,' '.join(r))
