import fs from 'fs';
for (const f of ['draft/GameDirector.cs','proj/Assets/MonsterSuit/Scripts/GameDirector.cs']) { let s=fs.readFileSync(f,'utf8'); const r=(a,b)=>{ if(!s.includes(a)) throw new Error(f+a.slice(0,50)); s=s.replace(a,b); };
r('        public double Now => NetworkManager != null && NetworkManager.IsListening ? NetworkManager.ServerTime.Time : Time.timeAsDouble;','        /// <summary>The network clock runs on while you are alone and paused, so that time is taken off again.</summary>\n        double paused;\n        public double Now => (NetworkManager != null && NetworkManager.IsListening ? NetworkManager.ServerTime.Time : Time.timeAsDouble) - paused;');
r('        void Update()\n        {','        void Update()\n        {\n            if (Time.timeScale == 0f && IsSpawned) { paused += Time.unscaledDeltaTime; return; }');
fs.writeFileSync(f,s); }
