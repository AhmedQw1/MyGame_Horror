// heaps get a round shape to walk on instead of boxes; the foot of a slope is as it should be
import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Editor/Art.cs',[[`        /// <summary>Dirt pressed onto a surface.`,`        /// <summary>The shape of a heap to walk over: the cap of a ball that lies deep in the ground.</summary>
        public static SphereCollider Mound(string name, Vector3 at, float radius, float height)
        {
            float r = (radius * radius + height * height) / (2 * height); var t = Body(name, level); t.localPosition = at + Vector3.up * (height - r); var c = t.gameObject.AddComponent<SphereCollider>(); c.radius = r; return c;
        }

        /// <summary>Dirt pressed onto a surface.`]]);
ed('Editor/Grounds.cs',[[`foreach (var turn in new[] { 0f, 45f }) { Block("Bricks", V(-30.9f, 0.09f, -36.8f), V(1.05f, 0.18f, 1.05f), Quaternion.Euler(0, turn, 0)); Block("Bricks", V(-28.4f, 0.11f, -35.5f), V(0.95f, 0.22f, 0.95f), Quaternion.Euler(0, turn, 0)); } Block("Bricks", V(-28.4f, 0.17f, -35.5f), V(0.5f, 0.34f, 0.5f), Quaternion.Euler(0, 20, 0)); Block("Bricks", V(-30.9f, 0.15f, -36.8f), V(0.5f, 0.3f, 0.5f), Quaternion.Euler(0, 70, 0));`,`{ var was = level; level = solids; Mound("Bricks", V(-30.9f, 0, -36.8f), 0.94f, 0.38f); Mound("Bricks", V(-28.4f, 0, -35.5f), 0.84f, 0.44f); level = was; }`]]);
ed('Editor/Furnish.cs',[[`Solid("Coal", new Vector3(22.7f, 0.25f, -14.1f), new Vector3(1.4f, 0.5f, 1.4f));`,`Mound("Coal", new Vector3(22.7f, 0, -14.1f), 0.94f, 0.54f);`]]);
ed('Editor/Check.cs',[[`("^STAND .* on Slope, floor grid above, most 0\\\\.(0\\\\d|1[01]) m", "the slope runs through the middle of the steps"),`,`("^STAND .* on Slope, floor grid (above|below), most -?0\\\\.(0\\\\d|1[01]) m", "the slope runs through the middle of the steps"), ("^STAND .* on Slope, floor \\\\w+ below, most -0\\\\.0\\\\d m", "a slope begins half a step in front of the first one"),`]]);
