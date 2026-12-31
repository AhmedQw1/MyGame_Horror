import fs from 'fs';
const f='st2/Assets/MonsterSuit/Scripts/AutoTest.cs'; let t=fs.readFileSync(f,'utf8'); const a='        Controls Think()\n        {\n'; if(t.split(a).length!==2) throw 'think';
t=t.replace(a,()=>'        // The costume button has to be let go once before it works the other way round.\n        bool dressed; float letGo;\n        Controls Think() { var k = Decide(); if (me.Suit.Value != dressed) { dressed = me.Suit.Value; letGo = Time.time + 0.2f; } if (Time.time < letGo) k.suit = false; return k; }\n        Controls Decide()\n        {\n'); fs.writeFileSync(f,t);
