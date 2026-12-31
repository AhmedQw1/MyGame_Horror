import {ed} from '../after50/ed.mjs'
ed('Scripts/HudView.cs',[[`e.style.scale = new Scale(new Vector2(size, size)); job.style`,`e.style.scale = new Scale(new Vector2(size, size)); job.style.width = Mathf.Min(640f, 730f / size); job.style`],
[`            if (Chased) { if (tipUntil > 0) { tipUntil = 0; teach.Show(false); } return; } if`,`            if (Chased || senseLoud && Time.time < senseUntil) { if (tipUntil > 0) { if (tipUntil - Time.time > 2f) tips.Enqueue((teachTitle.text, teachText.text)); tipUntil = 0; teach.Show(false); } return; } if`]])
ed('Scripts/PlayerAvatar.cs',[[`breath = Sfx.Endless(gameObject, "breath_suit", 0f, IsOwner ? 0f : 9f); if (!IsOwner) return;`,`breath = Sfx.Endless(gameObject, "breath_suit", 0f, IsOwner ? 0f : 9f); if (!IsOwner) { if (Local != null) Local.StartCoroutine(Local.TellAgain()); return; }`],
[`        /// <summary>Carried along the rail, then stuck`,`        /// <summary>Whoever joins late may have caught me halfway through a step. If I do not move, nobody would ever tell them the end of it.</summary>
        System.Collections.IEnumerator TellAgain()
        {
            for (int i = 0; i < 2; i++) { yield return new WaitForSeconds(1.5f); if (IsSpawned && !Riding && !Moving) GetComponent<NetworkTransform>().Teleport(transform.position, transform.rotation, transform.localScale); }
        }
        bool Moving => State.Value == Fate.Rail || State.Value == Fate.Free && body.velocity.sqrMagnitude > 0.05f;

        /// <summary>Carried along the rail, then stuck`]])
