// the player's own hands take the light of the sky when they are outside
import fs from 'fs'; const f='st2/Assets/MonsterSuit/Scripts/Hands.cs'; let t=fs.readFileSync(f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); const k='        void LateUpdate()\n        {\n'; if(t.split(k).length!==2) throw 'LateUpdate'; t=t.replace(k,()=>`        bool? under;
        /// <summary>Under a roof the light comes from the points of bounced light in the building, outside from the sky.</summary>
        void Air() { bool roof = Sight.Roof(transform.position); if (under == roof) return; under = roof; foreach (var r in GetComponentsInChildren<Renderer>(true)) r.lightProbeUsage = roof ? UnityEngine.Rendering.LightProbeUsage.BlendProbes : UnityEngine.Rendering.LightProbeUsage.Off; }

        void LateUpdate()
        {
            Air();
`); fs.writeFileSync(f,crlf?t.replace(/\n/g,'\r\n'):t);
