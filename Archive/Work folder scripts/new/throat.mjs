// the profile of the throat in the y-z plane: top and bottom line from behind the lips into the pipe
const way=[[0,.55,3.1],[0,.38,3.95],[0,-1.9,5.6],[.25,-2.42,7.6],[1.6,-2.52,13]];
const P=[]; for(let i=0;i+1<way.length;i++){const a=way[Math.max(i-1,0)],b=way[i],c=way[i+1],d=way[Math.min(i+2,way.length-1)]; for(let k=0;k<10;k++){const t=k/10; P.push([0,1,2].map(j=>.5*(2*b[j]+(c[j]-a[j])*t+(2*a[j]-5*b[j]+4*c[j]-d[j])*t*t+(3*b[j]-a[j]-3*c[j]+d[j])*t*t*t)));}}
const al=[0]; for(let i=1;i<P.length;i++) al[i]=al[i-1]+Math.hypot(...[0,1,2].map(j=>P[i][j]-P[i-1][j]));
const at=d=>{let i=0; while(i<P.length-2&&al[i+1]<d)i++; const t=(d-al[i])/(al[i+1]-al[i]); return [0,1,2].map(j=>P[i][j]+(P[i+1][j]-P[i][j])*t)};
for(let d=0;d<4;d+=.25){const p=at(d),a=at(Math.max(0,d-.2)),b=at(d+.2); let dy=b[1]-a[1],dz=b[2]-a[2],l=Math.hypot(dy,dz); dy/=l;dz/=l; const cy=p[1]+.8,cz=p[2],r=.86; console.log(d.toFixed(2),'feet',p[1].toFixed(2),p[2].toFixed(2),'down',(Math.atan2(-dy,dz)*57.3).toFixed(0),'top',(cy+dz*r).toFixed(2),(cz-dy*r).toFixed(2),'bottom',(cy-dz*r).toFixed(2),(cz+dy*r).toFixed(2));}
