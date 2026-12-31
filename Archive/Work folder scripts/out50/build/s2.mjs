import fs from 'fs'; const p=process.argv[2]; let t=fs.readFileSync(p,'utf8')
const K={Sign_Tickets:-1.15,Sign_Welcome:-1.14,Sign_Private:-1.15,Sign_Gasold:-1.15,Vend_Front:-1.16,Price_Gas:-1.17,Board_Show:-1.27,Sign_Ice:-1.16,Sign_Guard:-1.17,Sign_Phone:-1.17,Pump_Face:-1.19}
t=t.split('\n').map(l=>{const m=l.match(/^sign\('(\w+)'/); return m&&K[m[1]]?l.replace(/k:-?[\d.]+/,`k:${K[m[1]]}`):l}).join('\n'); fs.writeFileSync(p,t)
