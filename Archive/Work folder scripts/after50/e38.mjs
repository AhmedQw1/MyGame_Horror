import {ed} from './ed.mjs'
ed('Editor/Grounds.cs',[
['Styles.Strip, 70, 17, 72, 0.15f, "lamp cold")','Styles.Strip, 38, 17, 72, 0.15f, "lamp cold")'],
['+ 0.045f * Mathf.Sin(u.x * 14 + u.z * 9 + k * 2.3f);','+ 0.045f * Mathf.Sin(u.x * 14 + u.z * 9 + k * 2.3f) - 0.05f * Mathf.Pow(Mathf.Abs(Mathf.Sin(u.x * 5.3f - u.z * 7.1f + k)), 9);'],
['V(R(2.5f, 3.9f), R(1.0f, 1.5f), R(1.8f, 2.8f)), 22, 12,','V(R(2.5f, 3.9f), R(1.0f, 1.5f), R(1.8f, 2.8f)), 34, 17,'],
['string[] rags = { "hessian", "cloth red", "fur brown", "cloth green", "hessian dark", "cloth blue", "fur gray", "felt green", "cloth gray", "leather", "cloth white", "merry fur" };','string[] rags = { "hessian", "cloth red", "fur brown", "cloth green", "hessian dark", "cloth blue", "fur gray", "hessian dark", "cloth gray", "leather", "fur brown", "hessian" };'],
])
ed('Editor/Outside.Living.cs',[
['const float x = -27.9f, z = 17.9f; var turn = Quaternion.Euler(-4, 118, 5);','const float x = -27.9f, z = 17.9f; var turn = Quaternion.Euler(-3, 104, 4);'],
['Lowest("Mascot_4_old", turn, 0.8f)','Lowest("Mascot_2", turn, 0.8f)'],['Mascot(4, Vector3.zero, turn, 0.8f, 14, true)','Mascot(2, Vector3.zero, turn, 0.8f)'],
])
