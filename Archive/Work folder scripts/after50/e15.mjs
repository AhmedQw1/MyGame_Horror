import {ed} from './ed.mjs'
ed('Scripts/AutoTest.Tour.cs',[['if (outside) Sight.plain = true; else','if (outside) Sight.plain = Arg("-mscontrol") == null; /* the control takes the same picture twice, to see what changes by itself */ else']])
