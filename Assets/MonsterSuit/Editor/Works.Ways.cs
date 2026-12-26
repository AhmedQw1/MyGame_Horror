using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using static MonsterSuit.EditorTools.Art;

namespace MonsterSuit.EditorTools
{
    /// <summary>The short ways through the building that move people: the slide in Merry's mouth and the lift in the stage floor.</summary>
    public static partial class Works
    {
        static void Ways()
        {
            var t = Art.Body("Slide", root); t.position = new Vector3(0, 1.1f, 3.1f); var slide = Net<Slide>(t); slide.title = "The slide"; slide.marks = new Transform[0]; Work(slide, 0, new Vector3(0, 1.15f, 3.05f), 2.3f);
            var l = Art.Body("Stage lift", root); l.position = new Vector3(0, 0, 46); var lift = Net<Lift>(l); lift.title = "The stage lift"; lift.marks = new Transform[0];
            lift.deck = Art.Body("Deck", l); lift.deck.localPosition = Vector3.up; Part("Deck plate", lift.deck, () =>
            {
                Beam("floor wood", new Vector3(0, -0.04f, 0), new Vector3(2.34f, 0.08f, 2.34f)); foreach (var s in new[] { -1f, 1f }) { Beam("yellow", new Vector3(s * 1.1f, 0.002f, 0), new Vector3(0.1f, 0.006f, 2.3f), null, 0); Beam("yellow", new Vector3(0, 0.002f, s * 1.1f), new Vector3(2.1f, 0.006f, 0.1f), null, 0); Beam("girder", new Vector3(s * 0.8f, -0.12f, 0), new Vector3(0.1f, 0.09f, 2.2f)); }
            });
            var c = lift.deck.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, -0.08f, 0); c.size = new Vector3(2.38f, 0.16f, 2.38f); var body = lift.deck.gameObject.AddComponent<Rigidbody>(); body.isKinematic = true;
            lift.post = Part("Lift post", l, () => { Tube("steel", new[] { Vector3.zero, Vector3.up }, 0.11f, 16, 0); Tube("iron", new[] { Vector3.zero, Vector3.up * 0.5f }, 0.17f, 16, 0); }); lift.post.localPosition = new Vector3(0, -3f, 0); lift.post.localScale = new Vector3(1, 3.84f, 1);
            lift.hole = l.gameObject.AddComponent<NavMeshObstacle>(); lift.hole.center = Vector3.up; lift.hole.size = new Vector3(2.4f, 0.6f, 2.4f); lift.hole.carving = true; lift.hole.enabled = false;
            // One box at the edge of the stage hole, one below, both with a red knob.
            var box = Part("Lift button", l, () => { Beam("iron", new Vector3(0, 0.55f, 0), new Vector3(0.06f, 1.1f, 0.06f)); Beam("iron", new Vector3(0, 0.012f, 0), new Vector3(0.24f, 0.024f, 0.24f)); Beam("yellow", new Vector3(0, 1.12f, 0), new Vector3(0.18f, 0.24f, 0.13f)); Tube("hazard red", new[] { new Vector3(0, 1.14f, 0.06f), new Vector3(0, 1.14f, 0.1f) }, 0.035f, 14, 0); });
            Copy(box, l, new Vector3(1.62f, 1f, 1.55f), Yaw(215)); Copy(box, l, new Vector3(1.75f, -3f, -1.6f), Yaw(150)); box.gameObject.SetActive(false); foreach (var (x, y, z) in new[] { (1.62f, 1f, 1.55f), (1.75f, -3f, -1.6f) }) Solid2(l, new Vector3(x, y + 0.6f, z), new Vector3(0.18f, 1.2f, 0.18f));
            Work(lift, 0, new Vector3(1.56f, 2.14f, 47.47f)); Work(lift, 1, new Vector3(1.8f, -1.86f, 44.32f)); var on = Work(lift, 2, Vector3.zero, 1.6f, 0.6f); on.transform.SetParent(lift.deck, false); on.transform.localPosition = new Vector3(0, 0.12f, 0);
        }
        /// <summary>Something to bump into that belongs to a working thing.</summary>
        static BoxCollider Solid2(Transform parent, Vector3 at, Vector3 size) { var t = Art.Body("Block", parent); t.localPosition = at; var c = t.gameObject.AddComponent<BoxCollider>(); c.size = size; return c; }
    }
}
