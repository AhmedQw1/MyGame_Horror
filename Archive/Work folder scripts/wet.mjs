import fs from 'fs'; import crypto from 'crypto'
const src=process.argv[2], out=process.argv[3]
// A shader graph file is a row of JSON objects.
const objs=[];{const t=fs.readFileSync(src,'utf8');let d=0,s=-1,q=false;for(let i=0;i<t.length;i++){const c=t[i];if(q){if(c=='\\')i++;else if(c=='"')q=false;continue}if(c=='"')q=true;else if(c=='{'){if(!d++)s=i}else if(c=='}'){if(!--d)objs.push(JSON.parse(t.slice(s,i+1)))}}}
const id=()=>crypto.randomBytes(16).toString('hex'), G=objs.find(o=>o.m_Type?.endsWith('GraphData')), by=n=>objs.find(o=>o.m_ObjectId===n)
if(process.argv[4]==='show'){console.log(Object.keys(G));console.log(JSON.stringify(G.m_FragmentContext),JSON.stringify(G.m_Edges.slice(0,20)));for(const o of objs)console.log(o.m_Type,o.m_ObjectId,o.m_Name??'',o.m_DisplayName??'',o.m_Id??'',JSON.stringify(o.m_Slots??'').slice(0,160))}
const alpha=objs.find(o=>o.m_SerializedDescriptor==='SurfaceDescription.Alpha'), edge=G.m_Edges.find(e=>e.m_InputSlot.m_Node.m_Id===alpha.m_ObjectId)
const block=(name,ref,val,wire)=>{const n=structuredClone(alpha), s=structuredClone(by(alpha.m_Slots[0].m_Id));n.m_ObjectId=id();s.m_ObjectId=id();n.m_Name=n.m_SerializedDescriptor='SurfaceDescription.'+name;n.m_Slots=[{m_Id:s.m_ObjectId}];s.m_DisplayName=ref;s.m_ShaderOutputName=name;s.m_Value=s.m_DefaultValue=val;objs.push(n,s);G.m_Nodes.push({m_Id:n.m_ObjectId});G.m_FragmentContext.m_Blocks.push({m_Id:n.m_ObjectId});if(wire){const e=structuredClone(edge);e.m_InputSlot.m_Node.m_Id=n.m_ObjectId;G.m_Edges.push(e)}}
block('Metallic','Metallic',0);block('Occlusion','Ambient Occlusion',1);block('Smoothness','Smoothness',.95);block('MAOSAlpha','MAOS Alpha',1,true)
for(const o of objs)if(o.m_DecalData)o.m_DecalData.affectsMAOS=true
fs.writeFileSync(out,objs.map(o=>JSON.stringify(o,null,4)).join('\n\n'));console.log('wet graph',objs.length,'objects')
