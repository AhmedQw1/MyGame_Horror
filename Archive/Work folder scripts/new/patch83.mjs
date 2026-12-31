import fs from 'fs'; const R='st2/Assets/MonsterSuit/'; const ed=(f,a,root=R)=>{let t=fs.readFileSync(root+f,'utf8'); const crlf=t.includes('\r\n'); if(crlf) t=t.replace(/\r\n/g,'\n'); for(const [x,y] of a){ const n=t.split(x).length-1; if(n!==1){console.log('NOT ONCE ('+n+')',f,x.slice(0,70)); continue} t=t.replace(x,()=>y)} fs.writeFileSync(root+f,crlf?t.replace(/\n/g,'\r\n'):t)};
ed('Scripts/HudView.cs',[[`prompt.Show(t != null); ring.Set(t != null ? me.HoldPart : on ? me.DressPart : 0f); if (t == null) return;`,`string dud = t == null && on && me.State.Value == Fate.Free && !me.OrderUp && Duds.Instance != null ? Duds.Instance.Near(me.Cam.transform) : null; prompt.Show(t != null || dud != null); cap.Show(t != null); ring.Set(t != null ? me.HoldPart : on ? me.DressPart : 0f); if (dud != null) { act.Put(dud); act.style.opacity = 0.6f; why.Show(false); } if (t == null) return;`]]);
ed('Editor/Art.cs',[[`            return box ?? new Bounds(at, Vector3.zero);
        }

        static readonly Dictionary<string, Mesh> glasses`,`            put.Add((name, box?.center ?? at)); return box ?? new Bounds(at, Vector3.zero);
        }
        /// <summary>Every model that was put somewhere, and its middle.</summary>
        public static readonly List<(string name, Vector3 at)> put = new List<(string, Vector3)>();

        static readonly Dictionary<string, Mesh> glasses`]]);
ed('Editor/Works.cs',[[`        /// <summary>The walkable floor, worked out before any door stands in the way.</summary>`,`        /// <summary>What looks as if it could be used but cannot. Whatever stands next to something that works is left out, so that no line lies.</summary>
        static void Broken()
        {
            var say = new Dictionary<string, string>
            {
                { "Television_01", "No picture. The cable is gone." }, { "vintage_microwave", "Dead. Something is still in there. Leave it." }, { "electric_stove", "Cold. Nobody has cooked here for years." }, { "vintage_electric_kettle", "The cord is cut." }, { "vintage_flashlight", "No batteries. Yours is better." }, { "CoffeeCart_01", "Out of coffee since the last night shift." },
                { "vintage_radio_transceiver", "Dead air." }, { "cassette_player", "The tape is tangled up inside." }, { "CashRegister_01", "Empty. The crew before you checked." }, { "vintage_telephone_wall_clock", "The line is dead." }, { "filmstrip_projector_8mm", "The lamp in it is burnt out." }, { "portable_generator", "No fuel." }, { "old_military_compressor", "No pressure left." },
                { "drill_press_01", "The belt is missing." }, { "old_drill_press", "The belt is missing." }, { "Drill_01", "No battery." }, { "korean_fire_extinguisher_01", "Empty since 1987." }, { "sewing", "The needle is broken." }, { "wheelchair_01", "One wheel is stuck." }, { "locker", "Rusted shut." }, { "drawer_cabinet", "The drawers are stuck." }, { "metal_tool_chest", "Rusted shut." },
                { "medical_box", "Empty. Even the plasters are gone." }, { "vintage_microscope", "The lens is cracked." }, { "portable_searchlight", "The bulb is broken." }, { "garden_hose_wall_mounted_01", "No water." }, { "utility_box_01", "Painted shut." }, { "utility_box_02", "Painted shut." }, { "power_box_01", "Painted shut." },
            };
            var works = UnityEngine.Object.FindObjectsByType<Interactable>(FindObjectsInactive.Include).Where(i => i is not PlayerAvatar && i is not Item).Select(i => { try { return i.Point; } catch (Exception) { return i.transform.position; } }).ToList(); var found = Art.put.Where(p => say.ContainsKey(p.name) && p.at.z > -60 && !works.Any(w => (w - p.at).magnitude < 1.1f)).ToList();
            var d = Art.Body("Broken things", root).gameObject.AddComponent<Duds>(); d.at = found.Select(p => p.at).ToArray(); d.text = found.Select(p => say[p.name]).ToArray(); Debug.Log("[MonsterSuit] broken things with a line: " + found.Count + " of " + Art.put.Count(p => say.ContainsKey(p.name)));
        }

        /// <summary>The walkable floor, worked out before any door stands in the way.</summary>`],[`root.GetComponentInChildren<SafeOrder>(), root.GetComponentInChildren<BurnOrder>() };
        }`,`root.GetComponentInChildren<SafeOrder>(), root.GetComponentInChildren<BurnOrder>() }; Broken();
        }`]]);
