using UnityEngine;
using UnityEngine.UIElements;

namespace MonsterSuit
{
    /// <summary>The factory map on the wall of the break room. A real sheet in the world: the room of the job turns red on it for everybody.</summary>
    public class WallMap : MonoBehaviour
    {
        public Renderer paper; UIDocument doc; FactoryMap map; Label job, where; RenderTexture page, shown; float tick; string drawn; bool busy; readonly Todo step = new Todo();
        void Start()
        {
            if (AutoTest.Silent || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-msnomap") >= 0) { enabled = false; return; } page = new RenderTexture(1200, 1080, 0, RenderTextureFormat.ARGB32) { name = "Factory map, being drawn" }; shown = new RenderTexture(1200, 1080, 0, RenderTextureFormat.ARGB32) { name = "Factory map", useMipMap = true, autoGenerateMips = false, anisoLevel = 8, filterMode = FilterMode.Trilinear }; shown.Create();
            var p = ScriptableObject.CreateInstance<PanelSettings>(); p.themeStyleSheet = Resources.Load<ThemeStyleSheet>("Theme"); p.targetTexture = page; p.scaleMode = PanelScaleMode.ConstantPixelSize; p.scale = 1; p.clearColor = true; p.colorClearValue = new Color(0.81f, 0.76f, 0.65f); doc = gameObject.AddComponent<UIDocument>(); doc.panelSettings = p; doc.enabled = false; var m = paper.material; m.mainTexture = shown; if (m.HasProperty("_EmissionMap")) { m.EnableKeyword("_EMISSION"); m.SetTexture("_EmissionMap", shown); m.SetColor("_EmissionColor", Color.white * 0.05f); }
        }
        void Update()
        {
            if (Time.time < tick) return; tick = Time.time + 0.5f; var g = GameDirector.Instance; var me = PlayerAvatar.Local; if (g == null || me == null || !g.IsSpawned || busy) return; bool near = Camera.main != null && (Camera.main.transform.position - transform.position).sqrMagnitude < 200f; if (!near && drawn != null) return;
            step.Clear(); var o = g.Order; if (o != null && g.State.Value != Phase.Lobby) o.Next(me.InPlay ? me : me.Watched != null ? me.Watched : me, step); var hooks = System.Linq.Enumerable.ToList(BoardView.Hooks()); string now = step.Text + "|" + step.Where + "|" + step.Way + "|" + string.Join(",", step.rooms) + "|" + string.Join(",", hooks); if (now == drawn) return; drawn = now; StartCoroutine(Draw(hooks));
        }
        /// <summary>A page that is drawn in every frame costs time everywhere in the factory. So it is drawn when something on it changes, and then it is only a picture.</summary>
        System.Collections.IEnumerator Draw(System.Collections.Generic.List<string> hooks)
        {
            busy = true; doc.enabled = true; var r = doc.rootVisualElement; r.Clear(); r.styleSheets.Add(Resources.Load<StyleSheet>("Style")); var b = Ui.Box(r, "all root board wall");
            Ui.Text(b, "FACTORY MAP", "walltitle"); map = new FactoryMap(980, true); map.style.marginLeft = 110; b.Add(map); var foot = Ui.Box(b, "wallfoot"); Ui.Text(foot, "Upstairs: 10 foreman's office, 11 records, 19 projection.  Downstairs: 21 under the stage.", "wallfloors"); job = Ui.Text(foot, "", "walljob"); where = Ui.Text(foot, "", "wallwhere");
            map.Set(step.rooms, hooks, transform.position, transform.eulerAngles.y + 180f); job.Put(step.Empty ? "The numbers are on the signs over the doors" : step.Text); where.Put(step.Empty ? "The room of your job turns red here when the shift starts" : step.rooms.Count > 1 ? "One of these rooms:  " + step.Where : step.Where + (step.Way.Length > 0 ? ".  " + step.Way : ""));
            for (int i = 0; i < 5; i++) yield return null; Graphics.CopyTexture(page, 0, 0, shown, 0, 0); shown.GenerateMips(); doc.enabled = false; busy = false;
        }
        void OnDestroy() { foreach (var q in new[] { page, shown }) if (q != null) { q.Release(); Destroy(q); } }
    }
}
