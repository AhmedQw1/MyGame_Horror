import fs from 'fs';
const S='C:/Users/build/AppData/Local/Temp/claude/s/373043961764/scratchpad/',R=S+'st2/Assets/MonsterSuit/';
const all=[];const ed=(p,l)=>{let t=fs.readFileSync(p,'utf8');for(const[a,b,n]of l){const c=t.split(a).length-1;if(c!==(n||1))throw p+' '+c+' '+a;t=t.split(a).join(b)}all.push([p,t])};
ed(R+'Scripts/LostOrder.cs',[
['        void Update()\n','        /// <summary>The coat this one can hand in, or else any other they carry. Whoever took a wrong one as well still gets rid of the right one.</summary>\n        Item CoatOf(PlayerAvatar who) { Item other = null; foreach (var c in coats) if (c.Holder.Value == who.NetworkObjectId) { if (Bit(Asked, c.variant) && !Bit(Given, c.variant)) return c; other = c; } return other; }\n        void Update()\n'],
['me != null ? me.Has(ItemKind.Coat) : null','me != null ? CoatOf(me) : null'],
['var c = who.Has(ItemKind.Coat);','var c = CoatOf(who);',2],
['"Nobody asked for " + Names[c.variant] : null','"Nobody asked for " + Names[c.variant] + ". " + Keys.Show(Keys.Drop) + " puts it down" : null']]);
ed(R+'Scripts/Item.cs',[
['Collider[] solid; Renderer[] looks;','/// <summary>When somebody took it.</summary>\n        public float Since { get; private set; }\n        Collider[] solid; Renderer[] looks;'],
['Holder.OnValueChanged += (_, h) => { if (h != ulong.MaxValue) Sfx','Holder.OnValueChanged += (_, h) => { if (h != ulong.MaxValue) Since = Time.time; if (h != ulong.MaxValue) Sfx'],
['"Your pockets are full";','"Your pockets are full. " + Keys.Show(Keys.Drop) + " puts one thing down";'],
['spot = hit.point; return !Physics','spot = hit.point; return Floor.Rests(spot) && !Physics'],
['if (!Under(near, out var at) && !Under(feet, out at)) at = feet;','if (!Under(near, out var at) && !Under(feet, out at)) { if (!Floor.Rests(at) && NavMesh.SamplePosition(feet, out var side, 2f, NavMesh.AllAreas)) return side.position; at = feet; } // on a chair: next to it, not in the air above it']]);
ed(R+'Scripts/PlayerAvatar.cs',[
['        public Item Has(ItemKind kind','        /// <summary>What was put into a pocket last. It comes out first.</summary>\n        public Item Spare { get { Item last = null; foreach (var i in Item.All) if (!i.big && i.Holder.Value == NetworkObjectId && (last == null || i.Since > last.Since)) last = i; return last; } }\n        public Item Has(ItemKind kind'],
['if (c.drop && Big != null) DropRpc();','if (c.drop && (Big != null || Spare != null)) DropRpc();'],
['void DropRpc() { var it = Load != null ? Load : Worn;','void DropRpc() { var it = Load != null ? Load : Worn != null ? Worn : Spare;']]);
ed(R+'Scripts/Floor.cs',[
['        public static string Sound(Kind k)',`        /// <summary>The middle height each layer is looked at from, and the deepest point it writes down.</summary>
        public static float From(int layer) => layer == 0 ? -2.4f : layer == 1 ? 1.2f : 4.6f; public const float Under = 1.95f;
        /// <summary>Is something really there at this height, or only the box around a chair? A thing somebody puts down must not hang in the air.</summary>
        public static bool Rests(Vector3 at)
        {
            At(at); if (kinds == null || kinds.Length < 2 * Wide * Deep * Layers || at.z < Z0 + 0.5f) return true; var r = Map.At(at + Vector3.up * 0.4f); if (Mathf.Abs(at.y - (r != null ? r.y : 0f)) < 0.2f) return true;
            int i = Index(at); if (i < 0) return true; int h = kinds[Wide * Deep * Layers + i]; return h == 0 || Mathf.Abs(From(Layer(at.y)) - Under + (h - 1) * 0.01f - at.y) < 0.08f;
        }
        public static string Sound(Kind k)`]]);
ed(R+'Editor/Floors.cs',[
['var data = new byte[n];','var data = new byte[2 * n];'],
['data[i] = Floor.Pack(A, B);','data[i] = Floor.Pack(A, B); float tip = float.IsNaN(high) ? low : high; data[n + i] = float.IsNaN(tip) ? (byte)0 : (byte)Mathf.Clamp(Mathf.RoundToInt((tip - Floor.From(i / (Floor.Wide * Floor.Deep)) + Floor.Under) * 100f) + 1, 1, 255);'],
['l == 0 ? -2.4f : l == 1 ? 1.2f : 4.6f','Floor.From(l)']]);
ed(R+'Scripts/AutoTest.cs',[
['{ doing += " (no way)"; return; }','{ doing += " (no way)"; if (NavMesh.SamplePosition(pos, out var off, 3f, NavMesh.AllAreas)) Straight(off.position); return; }']]);
for(const[p,t]of all)fs.writeFileSync(p,t);console.log('ok');
