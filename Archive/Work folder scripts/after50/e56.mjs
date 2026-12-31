import {ed} from './ed.mjs'
ed('Scripts/Sight.cs',[['bool jump = (eye - asked).sqrMagnitude > 9f || blocks != Behind.On;','bool jump = byHand || (eye - asked).sqrMagnitude > 9f || blocks != Behind.On;']])
