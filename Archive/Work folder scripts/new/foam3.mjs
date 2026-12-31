import fs from 'fs'; let t=fs.readFileSync('art3/foam2.py','utf8'); const ed=(x,y)=>{const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE',n,x.slice(0,70)); return} t=t.replace(x,()=>y)};
ed(`np.concatenate([rng.uniform(.10, .19, 420), rng.uniform(.045, .10, 2600), rng.uniform(.018, .045, 9000)])`,`np.concatenate([rng.uniform(.15, .30, 210), rng.uniform(.06, .13, 800), rng.uniform(.010, .026, 15000)])`);
ed(`cap = np.sqrt(np.maximum(q, 0)) * r * rng.uniform(.5, .72);`,`cap = (np.maximum(q, 0) ** .8) * r * (.62 if r < .03 else rng.uniform(.26, .40));`);
ed(`if e < r * .9 - .06: continue`,`if e < (r * .9 - .06 if r > .03 else -.012): continue`);
ed(`body = .022 * np.sqrt(inside) + .030 * np.clip(edge, 0, .8) + L * (.35 + .65 * inside); h = np.where(edge > 0, soft(body, .006), 0);`,`mid = np.clip(soft(inside, .30) * 1.5 - .35, 0, 1); body = .016 * np.sqrt(inside) + (.030 * np.clip(edge, 0, .8) + L * (.30 + .70 * inside)) * (.40 + .60 * mid); h = np.where(edge > 0, soft(body, .008), 0);`);
ed(`C2 = np.array([.70, .735, .745], np.float32) * (.40 + .60 * cave)[..., None]`,`C2 = np.array([.76, .79, .80], np.float32) * (.58 + .42 * cave)[..., None]`);
ed(`C2 * (1 - .22 * (1 - cave)[..., None]`,`C2 * (1 - .14 * (1 - cave)[..., None]`);
ed(`.35 + .65 * cave, h * 0, .50 + .22 * cave]`,`.45 + .55 * cave, h * 0, .30 + .16 * cave]`);
// the preview shows the fine bubbles too
ed(`nt.links.new(k.outputs[0], p.inputs['Normal']);`,`uvn = nt.nodes.new('ShaderNodeUVMap'); mp = nt.nodes.new('ShaderNodeMapping'); mp.inputs['Scale'].default_value = (18, 10.7, 1); nt.links.new(uvn.outputs[0], mp.inputs[0]); b2 = nt.nodes.new('ShaderNodeTexImage'); b2.image = n8; nt.links.new(mp.outputs[0], b2.inputs[0]); k2 = nt.nodes.new('ShaderNodeNormalMap'); k2.inputs[0].default_value = .6; nt.links.new(b2.outputs[0], k2.inputs[1]); ad = nt.nodes.new('ShaderNodeVectorMath'); nt.links.new(k.outputs[0], ad.inputs[0]); nt.links.new(k2.outputs[0], ad.inputs[1]); nt.links.new(ad.outputs[0], p.inputs['Normal']);`);
fs.writeFileSync('art3/foam2.py',t);
