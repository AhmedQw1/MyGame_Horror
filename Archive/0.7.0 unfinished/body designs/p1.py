s=open('body.py').read()
def r(a,b,n=1):
    global s
    assert s.count(a)>=1,a[:60]; s=s.replace(a,b)
# face: deeper eyes, less nose, no peanut
r("depth-=.030*g(.40,.10,.17,.115)*fz","depth-=.040*g(.40,.09,.20,.15)*fz")
r("depth+=.021*math.exp(-(x/.12)**2)","depth+=.010*math.exp(-(x/.13)**2)")
r("depth-=.012*math.exp(-((ax-.8)/.2)**2-((z-.42)/.22)**2)","depth-=.004*math.exp(-((ax-.8)/.2)**2-((z-.42)/.22)**2)")
r("depth-=.017*g(.62,-.32,.2,.24)*fz","depth-=.022*g(.62,-.30,.2,.26)*fz")
r("return p,x,z,front\n","dirt=max(0,min(1,1.0*g(.40,.08,.17,.13)*fz+.75*g(.62,-.32,.17,.22)*fz+.9*math.exp(-((z+.44)/.05)**2)*smooth(.72,.5,ax)*fz+.55*smooth(-.55,-.95,z)+.35*(.5+noise.noise(p*22)))); shade[i,k]=dirt\n        return p,x,z,front\n")
r("    mz=-.44;","    shade={}; mz=-.44;")
r("    parts=[o]\n    def on(","""    ca=o.data.color_attributes.new('dirt','FLOAT_COLOR','POINT')
    for (i,k,_),v in idx.items(): t=shade[i,k]; ca.data[v].color=(t,t,t,1)
    parts=[o]
    def on(""")
a=s.index("    # a mouth behind the slit"); b=s.index("    # long thin teeth")
s=s[:a]+"""    # a mouth behind the slit: it starts at the lips, so it is as open as they are
    ks=sorted([k if k<cols/2 else k-cols for (i,k,f) in idx if f==1]); up=[idx[rowz,k%cols,0] for k in ks]; lo=[idx[rowz,k%cols,1] for k in ks]; rim=up+lo[::-1]; n=len(rim); cv=[];co=[]
    for j in range(8):
        t=j/7; f=1-t**2.2*.72; bc=Vector((0,-.045+.085*t,hz*mz)); bo=Vector((0,-.045+.085*t,hz*mz-.018))
        for v in rim: a=vs[v];b=op[v]; cv.append(HC+Vector((a.x*f,lerp(a.y,bc.y,min(1,t*1.1)),bc.z+(a.z-bc.z)*f))); co.append(HC+Vector((b.x*f*1.0,lerp(b.y,bo.y,min(1,t*1.1)),bo.z+(b.z-bo.z)*f)))
    cf=[(j*n+(k+1)%n,j*n+k,(j+1)*n+k,(j+1)*n+(k+1)%n) for j in range(7) for k in range(n)]+[[7*n+k for k in range(n)]]
    c=mesh('Mouth',cv,cf,M['mouth']); c.shape_key_add(name='Basis'); s_=c.shape_key_add(name='Scream'); parts.append(c)
    for v,q in zip(s_.points,co): v.co=q
"""+s[b:]
# stitches: two halves that tear apart
a=s.index("    def stitch("); b=s.index("    for i in range(9): x=(i-4)/4*.56")
s=s[:a]+"""    def stitch(x,z,dx,dz,r=.0019,tear=0,mat='thread'):
        pts=[];ops=[]
        for j in range(9):
            u=j/8*2-1; a,b=on(x+dx*u,z+dz*u,.0005+.0042*(1-u*u)); pts.append(a); ops.append(b)
        for half in ((range(0,5),range(4,9)) if tear else (range(9),)):
            half=list(half); q=[ops[j].copy() for j in half]
            if tear: # hangs from the hole it still goes through
                top=half[-1]==8; root=ops[8] if top else ops[0]; n=len(half)
                for m,j in enumerate(half):
                    far=(n-1-m if top else m)/(n-1); q[m]=root+Vector((.006*far*sin(x*40),-.006*far-.003,(-.026 if top else -.020)*far))
            t=tube('Stitch',[pts[j] for j in half],r,M[mat],6); t.shape_key_add(name='Basis'); s=t.shape_key_add(name='Scream')
            for m,j in enumerate(half):
                for k in range(6): s.points[m*6+k].co=t.data.vertices[m*6+k].co+(q[m]-pts[j])
            parts.append(t)
"""+s[b:]
r(".0021,1 if i%2 else -1)",".0021,0 if i in (2,7) else 1)")
r("p+Vector((0,.0065,0))+Vector((cos(b)*sin(a),-cos(a),sin(b)*sin(a)))*.0125","p+Vector((0,.0075,0))+Vector((cos(b)*sin(a),-cos(a),sin(b)*sin(a)))*.0115")
r("on(s*.385,.085,0)","on(s*.40,.09,0)")
# skin with dirt
r("skin=look('Skin',(.42,.34,.26),.72,.35,45,(.2,.135,.09))","skin=look('Skin',(.36,.30,.235),.78,.55,55,(.17,.12,.085),dirt=True)")
r("weave=False,stain=None):","dirt=False):")
r("    if bump:\n","""    if dirt:
        c=N('ShaderNodeVertexColor'); c.layer_name='dirt'; mx=N('ShaderNodeMix'); mx.data_type='RGBA'; mx.blend_type='MULTIPLY'; mx.inputs[0].default_value=1; dr=N('ShaderNodeValToRGB'); dr.color_ramp.elements[0].color=(1,1,1,1); dr.color_ramp.elements[1].color=(.035,.018,.012,1); dr.color_ramp.elements[1].position=.95; L(c.outputs[0],dr.inputs[0]); src=b.inputs['Base Color'].links[0].from_socket; col_=[i for i in mx.inputs if i.type=='RGBA']; L(src,col_[0]); L(dr.outputs[0],col_[1]); L([o for o in mx.outputs if o.type=='RGBA'][0],b.inputs['Base Color'])
    if bump:
""")
# clothes
r("L=[(1.44,s*.098,.004,.108,.112),(1.2,s*.128,.004,.092,.100)","L=[(1.44,s*.070,.004,.070,.085),(1.3,s*.092,.004,.080,.095),(1.12,s*.122,.004,.080,.092)")
r("(.17,.089,2.09,.088,.080),(.25,.091,2.118,.092,.088),(.36,.091,2.14,.080,.082),(.635,.091,2.143,.060,.062),(.72,.091,2.143,.062,.064)","(.15,.089,2.085,.070,.060),(.25,.091,2.108,.072,.066),(.36,.091,2.136,.066,.066),(.635,.091,2.143,.052,.054),(.72,.091,2.143,.055,.057)")
r("A[0]=(.17,.089,2.085,.075,.07); A[1]=(.30,.091,2.125,.078,.062); A[2]=(.40,.091,2.135,.078,.076)","A[0]=(.15,.089,2.10,.06,.05); A[1]=(.28,.091,2.128,.064,.052); A[2]=(.36,.091,2.138,.064,.060)")
r("'Sleeve',A,.17,e0","'Sleeve',A,.15,e0"); r("e0,.093,2.140,.052+","e0,.093,2.140,.048+"); r(".056+d.get('sleeve',0))]",".051+d.get('sleeve',0))]")
r("cos(t)*.0725,2.143+sin(t)*.0745","cos(t)*.0635,2.143+sin(t)*.0655")
r("(1.10,.095,2.136,.026,.034),(1.15+.12,.094,2.133,.027,.040)]","(1.12,.095,2.136,.023,.030),(1.20,.094,2.133,.022,.029),(1.27,.094,2.133,.023,.031)]")
# shoes with a sole and a heel
r("    # buttons to the neck","""    for s in(-1,1):
        parts.append(loft('Shoe',[(-.362,s*.186,.012,.02,.012),(-.33,s*.184,.012,.046,.012),(-.24,s*.176,.012,.062,.012),(-.12,s*.163,.013,.054,.012),(-.02,s*.153,.018,.050,.017),(.09,s*.147,.018,.050,.017),(.122,s*.146,.018,.03,.016)],-.362,.122,24,'Y',M['shoe'],28,0,caps=(True,True),power=3.5))
        for i in range(4): y=-.05-.032*i; parts.append(tube('Shoe',[(s*(.158+.02*i/3)+u*.028,y+.008*u*(-1)**i,.147-.028*i-.012*u*u) for u in(-1,-.5,0,.5,1)],.0035,M['shirt'],6))
    if d.get('hook'):
        c0=cy(2.18)+.075; pts=[(0,c0,2.10),(0,c0+.012,2.24),(0,c0+.020,2.44),(0,c0+.022,2.60)]+[(-.058+.058*cos(t),c0+.022,2.60+.058*sin(t)+.03*(t/pi)*0) for t in [pi*1.22*i/14 for i in range(1,15)]]; parts.append(tube('Hook',pts,.0062,M['wire'],10))
        for s in(-1,1): parts.append(tube('Hook',[(0,c0,2.13),(s*.10,c0+.008,2.165),(s*.20,c0+.002,2.155),(s*.262,.115,2.150),(s*.285,.10,2.14)],.0062,M['wire'],10))
    # buttons to the neck""")
r("shirt=look(","wire=look('Wire',(.30,.29,.27),.35,.2,60,(.12,.07,.04),metal=.9),shirt=look(")
# hands
r("        me=bpy.data.meshes.new('Hand')","        for v in bm.verts: k=smooth(1.24,1.34,abs(v.co.x)); q=lerp(.70,.80,k); v.co.y=.094+(v.co.y-.094)*q; v.co.z=2.133+(v.co.z-2.133)*q\n        me=bpy.data.meshes.new('Hand')")
r("v.co.x*=lerp(1,.93,smooth(1.5,2,v.co.z))","t=smooth(1.98,2.2,v.co.z); v.co.x*=lerp(1,.93,smooth(1.5,2,v.co.z))*lerp(1,.78,t); v.co.y=lerp(v.co.y,.09+(v.co.y-.09)*.86,t)")
r("'C':dict(hem=1.10,shoulder=.262,square=.97,hanger=True","'C':dict(hem=1.10,shoulder=.262,square=.97,hanger=True,hook=True")
r("flare=.05","flare=.10")
open('body.py','w').write(s)
s=open('shots.py').read()
r("if n in('Collar',)","if n in('Collar','Hook')")
r("(8 if which!='C' else -2)*g","(10 if which!='C' else -5)*g")
r("stand(); world((.2,.23,.27),.55)","scream(0); stand(); world((.2,.23,.27),.55)")
r("dw=.52; dh=2.18","dw=.56; dh=2.30")
r("190,1.2,(1,.93,.82)","300,1.2,(1,.93,.82)")
r("22,60,(1,.93,.8)","60,60,(1,.93,.8)")
r("62,.5,(1,.72,.42)","260,.6,(1,.72,.42)"); r("16,34,(1,.95,.85)","60,30,(1,.95,.85)")
r("stand(1.45,14,-8); \nrig.location.y=-.02;","stand(2.15,18,-14); rig.location.y=.30;")
r("sm=48","sm=28"); r(",64)\nscream",",36)\nscream"); r("900,900,64); scream","900,900,36); scream"); r("1200,72)","1200,40)"); r("900,900,64)","900,900,36)") if "900,900,64)" in s else 0
open('shots.py','w').write(s)
