import fs from 'fs';
const {chromium}=await import('playwright').catch(()=>({}));
console.log(!!chromium);
