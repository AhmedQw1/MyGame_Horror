import {edit} from './rep.mjs';
edit('Scripts/AutoTest.Crew.cs',[
[`for (float t = 0; t < 5f; t += Time.deltaTime) { float step = Time.deltaTime * 14f; var p = me.transform.position; bool back = Mathf.PingPong(ran, 16f) > Mathf.PingPong(ran + step, 16f); body.enabled = false; p.z += back ? -step : step;`,`for (float t = 0; t < 7f; t += Time.deltaTime) { float step = Time.deltaTime * to.x; var p = from; p.z += Mathf.PingPong(ran + step, to.z); body.enabled = false;`],
[`" m in 5 s from "`,`" m in 7 s from "`]]);
