import fs from 'fs';
const rep=(f,pairs)=>{let s=fs.readFileSync(f,'utf8');for(const[a,b]of pairs){if(!s.includes(a))throw new Error(f+': '+a.slice(0,70));s=s.split(a).join(b);}fs.writeFileSync(f,s);};
rep('proj/Assets/MonsterSuit/Scripts/Picture.cs',[
['UniversalRenderPipelineAsset mine; int mineFrom = -1;','UniversalRenderPipelineAsset mine, source; int mineFrom = -1;'],
['if (Instance == this) QualitySettings.renderPipeline = null; }',`if (Instance == this) GiveBack(); }
        /// <summary>The engine remembers the last pipeline it was given for a quality level, so the real one has to go back.</summary>
        void GiveBack() { if (source != null) QualitySettings.renderPipeline = source; source = null; mineFrom = -1; if (mine != null) { if (Application.isPlaying) Destroy(mine); mine = null; } }`],
['{ QualitySettings.renderPipeline = null; QualitySettings.SetQualityLevel(q, true); mineFrom = -1; }','{ GiveBack(); QualitySettings.SetQualityLevel(q, true); }'],
['QualitySettings.renderPipeline = null; if (GraphicsSettings.currentRenderPipeline is not UniversalRenderPipelineAsset source) return;\n                if (mine != null) Destroy(mine); mine = Instantiate(source);','GiveBack(); source = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset; if (source == null) return; mine = Instantiate(source);'],
['mine.shadowCascadeCount = new[] { 1, 2, 2, 4 }','mine.shadowCascadeCount = new[] { 2, 2, 2, 4 }'],
]);
rep('proj/Assets/MonsterSuit/Editor/Interface.cs',[['var r = BuildPipeline.BuildPlayer(','var watch = System.Diagnostics.Stopwatch.StartNew(); var r = BuildPipeline.BuildPlayer('],['" + r.summary.totalSize / 1048576);','" + r.summary.totalSize / 1048576 + ", seconds " + watch.ElapsedMilliseconds / 1000 + "\\n" + string.Join("\\n", r.steps.Where(q => q.duration.TotalSeconds > 4).Select(q => "  " + new string(\' \', q.depth * 2) + q.name + " " + (int)q.duration.TotalSeconds + " s")));']]);
