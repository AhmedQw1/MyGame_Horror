import {edit} from './rep.mjs';
edit('Scripts/AutoTest.Crew.cs',[
[`            if (how == "wall") {`,`            if (how == "race") { var body = me.GetComponent<CharacterController>(); var from = me.transform.position; float ran = 0; for (float t = 0; t < 5f; t += Time.deltaTime) { float step = Time.deltaTime * 14f; var p = me.transform.position; bool back = Mathf.PingPong(ran, 16f) > Mathf.PingPong(ran + step, 16f); body.enabled = false; p.z += back ? -step : step; me.transform.position = p; body.enabled = true; ran += step; yield return null; } yield return new WaitForSeconds(2f); Log("CHEAT race: ran " + ran.ToString("0") + " m in 5 s from " + from.ToString("0.0") + " now at " + me.transform.position.ToString("0.0")); }
            if (how == "wall") {`]]);
