// the 0.6.1 scenes, added to the crew runner
const cap=s=>s[0].toUpperCase()+s.slice(1);
const H=(rest,o={})=>({id:'host',name:'Hana',color:0,do:rest,...o}), F=(id,rest,o={})=>({id,name:cap(id),color:1,do:rest,...o});
let k=0; const S=(about,copies,o={})=>({about,copies,port:7900+(k)*2,lan:47900+(k++)*2,limit:190,same:0.8,...o});
const go=(n,x='')=>`open lan cap 4; wait players ${n}; inside; start; wait night; wait all; ${x}`;
const esc='clockin; safe; skip 4; wait 1; expect phase Escape; gate; still; wait 1; ';
export const all={
  r1back:S('host is out, the last friend loses the line and comes back: the night goes on',[
    H(go(2)+'safe; clockin; skip 1; wait 1; out 0; wait 2; expect phase Night; mark go; until 40 state 1 gone; wait 2; expect phase Night; expect holding yes; expect words The_night_waits; until 60 state 1 Free; wait 3; expect phase Night; expect holding no; leave'),
    F('ali','join; ready; wait night; still; wait file go; crash',{dies:true}),F('ali2','return; wait night; still; wait ending',{card:'ali',name:'Ali',when:'go',after:28})]),
  r1gone:S('the same, but nobody comes back: it ends after about 75 seconds',[
    H(go(2)+'safe; clockin; skip 1; wait 1; out 0; wait 2; mark go; until 40 state 1 gone; wait 60; expect phase Night; until 30 phase Lost; leave'),F('ali','join; ready; wait night; still; wait file go; crash',{dies:true})]),
  r1left:S('the last friend leaves on purpose: nobody waits',[
    H(go(2)+'safe; clockin; skip 1; wait 1; out 0; wait 2; expect phase Night; mark go; until 12 phase Lost; leave'),F('ali','join; ready; wait night; still; wait file go; leave')]),
  r2foot:S('walking out does not count before the car has left, and does after that. Whoever stays behind reads it',[
    H(go(3)+esc+'put 1 -9 0.1 -49 180; wait 4; expect state 1 Free; seat 0 0; wait 2; mark drives; walk 180; until 25 gear Leave; until 5 state 1 Safe; expect state 0 Safe; expect state 2 Free; mark left; wait file read; put 2 -9 0.1 -40 180; until 30 phase Won; leave'),
    F('ali','join; ready; wait night; still; wait file left; wait 1; expect state 1 Safe; wait ending'),F('bea','join; ready; wait night; still; wait file left; wait 12; expect words Run_out_of_the_gate; expect words !Get_into_the_car; mark read; walk 180; wait ending')],{limit:150}),
  r3lone:S('the only driver drops out on the way: the car is parked again, somebody else drives it out',[
    H(go(2)+esc+'put 0 -4 0.1 -27 0; seat 1 0; wait 2; mark drive; until 25 gear Drive; wait 0.4; mark crash; until 40 state 1 gone; until 5 gear Parked; wait 2; expect phase Escape; expect words Get_into_the_car; seat 0 0; wait 2; walk 180; until 25 gear Leave; leave'),
    F('ali','join; ready; wait night; still; wait file drive; walk 180; wait file crash; crash',{dies:true})]),
  r4clock:S('clocking in while a friend is in the lesson: the clock says who, the second hold starts, only the right ones are taught',[
    H('newcomer; '+go(3)+'still; until 10 learning 1 yes; expect learning 2 no; put 0 -20.3 0.1 -6.35 270; wait 1; clock; wait 2.5; expect phase Lobby; expect taught no; mark asked; wait 3; clock; until 5 phase Night; expect taught yes; mark on; wait crew 4; wait all; wait 8; leave'),
    F('ali','newcomer; join; ready; wait night; still; wait file asked; expect words They_want_to_start; wait file on; wait 3; expect taught no; wait ending'),
    F('bea','join; ready; wait night; still; wait file asked; expect words Still_in_the_first_lesson; wait ending',{after:2}),
    F('cem','newcomer; wait file on; join; wait night; still; wait 5; expect taught no; wait ending')]),
  r5bow:S('the bow at the end of the show, in the suit, and the others see it',[
    H(go(2)+'safe; clockin; skip 1; still; wait 1; put 0 -3 1.1 43 180; put 1 3 1.1 43 180; suit 0; suit 1; wait 2; show; showat 22; wait 2; showat 68.5; duck; wait 3; expect bent 0 yes; expect bent 1 yes; mark bows; until 8 show End_good; wait file seen; leave'),
    F('ali','join; ready; wait night; still; wait 6; duck; wait file bows; expect bent 0 yes; expect bent 1 yes; until 8 show End_good; mark seen; wait ending')]),
  r6door:S('somebody stands in the staff door: after a while they are moved in and the night can begin',[
    H('open lan cap 2; wait players 2; start; wait night; wait all; wait 16; jump; wait yard 60; still; wait 1; geared; wait 2; put 0 -21 0.1 -17 0; put 1 -21 0.1 -21 0; wait 6; expect trip Out; until 30 trip Done; expect inside 1 yes; leave',{players:2,args:['-msarrive','1']}),
    F('ali','join; ready; wait night; still; wait yard 100; still; wait ending',{players:2,args:['-msarrive','1']})]),
  r7hunt:S('he hunts during the show: he stopped it, it comes once more, and not a third time',[
    H(go(2)+'safe; clockin; skip 1; still; wait 1; show; showat 22; wait 1; put 1 -9 0.1 1 0; stand -9 6 0; safe 0; hunt 1; until 5 show End_stopped; until 20 words Mr._Hush_stopped_the_show; mark stopped; safe; home; until 95 show Call; showat 22; wait 1; put 1 -9 0.1 1 0; stand -9 6 0; safe 0; hunt 1; until 6 show End_stopped; safe; home; until 15 show Over_stopped; leave'),
    F('ali','join; ready; wait night; still; wait file stopped; wait 2; expect words !The_show_failed; wait ending 170')]),
  r8words:S('what he thinks of you: two times on Normal, always on Easy',[
    H('newcomer; '+go(1)+'clockin; skip 1; still; safe; wait 9; inspect 0; expect words HE_CHECKS_YOU; wait 5; inspect 0; expect words HE_CHECKS_YOU; wait 5; inspect 0; expect words !HE_CHECKS_YOU; wait 1; expect words !HE_BELIEVES; set level 0; wait 5; inspect 0; expect words HE_CHECKS_YOU; leave')]),
  r9run:S('he hears you run at 11 m, and not when you walk there',[
    H(go(1)+'clockin; skip 1; still; wait 1; put 0 2 0.1 -6 0; stand -9 -4 270; wait 1; walk 0; wait 1.5; expect hush Patrol; still; put 0 2 0.1 -6 0; stand -9 -4 270; wait 1; walk 0 run; until 2 hush Check; safe; home; put 0 0 0.1 -12 0; until 40 words He_hears_you_run; leave')]),
  xstuck:S('can a person walk down from the place where the automatic player stood',[H(go(1)+'clockin; skip 1; safe; still; wait 1; put 0 24.8 1 27.1 0; still; wait 1.5; walk 0; wait 2.5; still; wait 1; put 0 24.8 1 27.1 0; still; wait 1.5; walk 90; wait 2.5; still; wait 1; put 0 24.8 1 27.1 0; still; wait 1.5; walk 180; wait 2.5; still; wait 1; put 0 24.8 1 27.1 0; still; wait 1.5; walk 270; wait 2.5; still; wait 1; put 0 25.6 0.1 26.6 0; wait 1; walk 280; wait 3; still; wait 1; leave')]),
};
