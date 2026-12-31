import {edit} from './rep.mjs';
edit('Scripts/PlayerAvatar.cs',[
[`body.Move((move * speed + Vector3.up * fall) * dt); if (run`,`body.Move((move * speed + Vector3.up * fall) * dt); if (body.isGrounded && transform.position.y > -3f) stood = transform.position; else if (transform.position.y < -6f) Teleport(stood, yaw); /* whoever slips out of the building stands where they last stood */ if (run`],
[`Vector3 good; float credit`,`Vector3 good, stood; float credit`],
[`lastPos = lastServerPos = transform.position; graceUntil = Time.time + 4f;`,`lastPos = lastServerPos = stood = transform.position; graceUntil = Time.time + 4f;`],
]);
