import fs from 'fs';
const f=n=>+n.toFixed(4);
const box=(name,[x,y,z],pos,mat,rot=0)=>{const c=Math.cos(rot),s=Math.sin(rot);return [
`[sub_resource type="BoxMesh" id="${name}Mesh"]
material = SubResource("${mat}")
size = Vector3(${f(x)}, ${f(y)}, ${f(z)})

[sub_resource type="BoxShape3D" id="${name}Shape"]
size = Vector3(${f(x)}, ${f(y)}, ${f(z)})

`,`[node name="${name}" type="StaticBody3D" parent="."]
transform = Transform3D(1, 0, 0, 0, ${c.toFixed(6)}, ${(-s).toFixed(6)}, 0, ${s.toFixed(6)}, ${c.toFixed(6)}, ${pos.map(f).join(', ')})

[node name="MeshInstance3D" type="MeshInstance3D" parent="${name}"]
mesh = SubResource("${name}Mesh")

[node name="CollisionShape3D" type="CollisionShape3D" parent="${name}"]
shape = SubResource("${name}Shape")

`]};
// Ramp: top surface starts at floor level (z=-3) and ends level with the high platform.
const a=20*Math.PI/180,L=4,T=.3,rise=L*Math.sin(a),run=L*Math.cos(a),z0=-3;
const items=[box('Platform',[24,1,24],[0,-.5,0],'GridMaterial'),
 box('Block',[1,1,1],[-3,.5,-3],'BlockMaterial'),
 box('Ramp',[2.5,T,L],[5,rise/2-T/2*Math.cos(a),z0-run/2-T/2*Math.sin(a)],'RampMaterial',a),
 box('HighPlatform',[4,rise,3],[5,rise/2,z0-run-1.5],'RampMaterial'),
 box('Step1',[2,.5,2],[-5,.25,-6],'RampMaterial'),box('Step2',[2,1.2,2],[-5,.6,-8.5],'RampMaterial')];
fs.writeFileSync(process.argv[2],`[gd_scene load_steps=22 format=3]

[ext_resource type="PackedScene" path="res://characters/hero/player.tscn" id="1"]

[sub_resource type="ProceduralSkyMaterial" id="SkyMaterial"]
sky_top_color = Color(0.2, 0.36, 0.62, 1)
sky_horizon_color = Color(0.66, 0.74, 0.82, 1)
ground_horizon_color = Color(0.66, 0.74, 0.82, 1)

[sub_resource type="Sky" id="Sky"]
sky_material = SubResource("SkyMaterial")

[sub_resource type="Environment" id="Environment"]
background_mode = 2
sky = SubResource("Sky")
tonemap_mode = 2
glow_enabled = true

[sub_resource type="Shader" id="GridShader"]
code = "shader_type spatial;
varying vec3 world_pos;

void vertex() {
	world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	// One-metre checkerboard, so movement is easy to see.
	float checker = mod(floor(world_pos.x) + floor(world_pos.z), 2.0);
	ALBEDO = mix(vec3(0.20, 0.23, 0.28), vec3(0.27, 0.31, 0.37), checker);
	ROUGHNESS = 0.9;
}
"

[sub_resource type="ShaderMaterial" id="GridMaterial"]
shader = SubResource("GridShader")

[sub_resource type="StandardMaterial3D" id="BlockMaterial"]
albedo_color = Color(0.9, 0.45, 0.15, 1)

[sub_resource type="StandardMaterial3D" id="RampMaterial"]
albedo_color = Color(0.25, 0.5, 0.55, 1)
roughness = 0.9

${items.map(i=>i[0]).join('')}[node name="Main" type="Node3D"]

[node name="WorldEnvironment" type="WorldEnvironment" parent="."]
environment = SubResource("Environment")

[node name="DirectionalLight3D" type="DirectionalLight3D" parent="."]
transform = Transform3D(0.8662, -0.3998, 0.3, 0, 0.6003, 0.8, -0.4997, -0.693, 0.52, 0, 4, 0)
shadow_enabled = true

${items.map(i=>i[1]).join('')}[node name="Player" parent="." instance=ExtResource("1")]
transform = Transform3D(1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0.05, 3)
`);
