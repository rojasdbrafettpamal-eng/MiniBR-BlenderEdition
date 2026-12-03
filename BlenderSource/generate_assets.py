import bpy, math, os
from mathutils import Vector
ROOT=os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
OUT=os.path.join(ROOT, 'Assets', 'Models')
os.makedirs(OUT, exist_ok=True)
# Start clean
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
for m in list(bpy.data.materials): bpy.data.materials.remove(m)
def mat(name, color, rough=0.8):
    m=bpy.data.materials.new(name); m.diffuse_color=color; m.use_nodes=True
    bs=m.node_tree.nodes.get('Principled BSDF') if m.node_tree else None
    if bs and 'Base Color' in bs.inputs: bs.inputs['Base Color'].default_value=(*color,1); bs.inputs['Roughness'].default_value=rough
    return m
skin=mat('Skin',(0.76,0.48,0.29)); armor=mat('Armor',(0.2,0.39,0.53)); pants=mat('Pants',(0.13,0.18,0.23)); metal=mat('Metal',(0.09,0.12,0.14),.45); trim=mat('Trim',(0.86,0.54,0.15)); wood=mat('Bark',(0.25,0.12,0.055)); leaf=mat('Foliage',(0.12,0.34,0.11)); leaf2=mat('FoliageLight',(0.19,0.43,0.14))
# utilities
def setmat(obj, material):
    obj.data.materials.clear(); obj.data.materials.append(material); return obj
def cube(name, loc, scale, material, bevel=0):
    bpy.ops.mesh.primitive_cube_add(radius=1, location=loc); o=bpy.context.object; o.name=name; o.dimensions=scale; bpy.ops.object.transform_apply(location=False, rotation=False, scale=True); setmat(o,material)
    if bevel:
        mod=o.modifiers.new('soft low-poly edges','BEVEL'); mod.width=bevel; mod.segments=1
    return o
def sphere(name, loc, scale, material, segments=12, rings=8):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, size=1, location=loc); o=bpy.context.object; o.name=name; o.scale=scale; bpy.ops.object.transform_apply(location=False, rotation=False, scale=True); setmat(o,material); return o
def cyl(name, loc, radius, depth, material, verts=8, radius2=None):
    if radius2 is None: bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=radius, depth=depth, location=loc)
    else: bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=radius, radius2=radius2, depth=depth, location=loc)
    o=bpy.context.object; o.name=name; setmat(o,material); return o
def join_by_mat(objs, name):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select=True
    bpy.context.scene.objects.active=objs[0]; bpy.ops.object.join(); objs[0].name=name; return objs[0]
# stylized grounded human survivor, 1.8m high, facing +Y
fighter=[]
fighter += [cube('Torso', (0,1.13,0),(.57,.64,.31),armor,.07)]
fighter += [sphere('Head',(0,1.68,0),(.21,.24,.20),skin)]
fighter += [cube('Chest rig',(0,1.18,-.19),(.42,.33,.06),metal,.025)]
fighter += [cube('Chest plate',(0,1.27,-.229),(.31,.12,.035),trim,.018)]
# stylized arms with shoulder pads and hands
for x in (-.39,.39):
    fighter += [sphere('Shoulder',(x,1.35,0),(.15,.17,.16),armor)]
    fighter += [cube('Upper arm',(x*1.05,1.12,0),(.17,.39,.18),armor,.04)]
    fighter += [sphere('Hand',(x*1.05,.90,.03),(.10,.11,.10),skin)]
# legs, knee guards, boots
for x in (-.16,.16):
    fighter += [cube('Trouser leg',(x,.55,0),(.21,.64,.24),pants,.035)]
    fighter += [cube('Knee pad',(x,.55,-.135),(.16,.13,.045),metal,.02)]
    fighter += [cube('Boot',(x,.14,.035),(.25,.25,.36),metal,.035)]
# helmet cap, brim, visor, face details
fighter += [sphere('Helmet',(0,1.82,0),(.235,.17,.225),armor)]
fighter += [cube('Visor',(0,1.69,-.17),(.23,.09,.035),metal,.015)]
fighter += [cube('Face visor highlight',(0,1.71,-.191),(.12,.022,.012),trim,.006)]
# back pack and side belt pouch
fighter += [cube('Pack',(0,1.18,.22),(.34,.42,.19),metal,.045)]
fighter += [cube('Pack panel',(0,1.21,.322),(.22,.20,.022),trim,.01)]
fighter += [cube('Hip pouch',(.29,.97,-.035),(.14,.20,.18),trim,.02)]
# compact stylized rifle, angled forward along -Z as character faces +Y? model front is -Y
fighter += [cube('Rifle stock',(.34,1.13,-.05),(.12,.15,.24),metal,.02)]
fighter += [cube('Rifle body',(.34,1.22,-.24),(.13,.14,.46),metal,.025)]
fighter += [cube('Rifle handguard',(.34,1.22,-.43),(.15,.13,.20),armor,.02)]
fighter += [cyl('Rifle barrel',(.34,1.22,-.59),.025,.28,metal,8)]
# all fighter forms face along -Y; rotate rifle barrel horizontal and forward
# Cylinder default vertical Z (Blender cylinder axis Z); point along -Y
bar=next(o for o in fighter if o.name.startswith('Rifle barrel')); bar.rotation_euler[0]=math.pi/2
# join same material preserving material assignments
for material in (skin,armor,pants,metal,trim):
    group=[o for o in fighter if any(m.name == material.name for m in o.data.materials)]
    if group: join_by_mat(group,'BR_Fighter_'+material.name)
# environment tree, trunk tapered and layered faceted foliage, origin ground center
trunk=cyl('Tree trunk',(0,1.5,0),.30,3.0,wood,8,.20)
fol=[]
fol.append(cyl('Lower canopy',(0,3.35,0),1.45,2.4,leaf,8,.05))
fol.append(cyl('Mid canopy',(0,4.25,0),1.12,2.0,leaf2,8,.04))
fol.append(cyl('Top canopy',(0,5.1,0),.72,1.5,leaf,8,.02))
for i, o in enumerate(fol):
    o.data.materials.clear(); o.data.materials.append(leaf if i!=1 else leaf2)
# Blender's primitive cylinders/cones point along Z; rotate them so this asset uses Y-up.
for o in [trunk] + fol: o.rotation_euler[0]=math.pi/2
# low-poly balls add foliage clusters around canopy for richer silhouette
clusters=[]
for i,(x,y,z,s) in enumerate([(-.65,3.5,.25,.72),(.62,3.75,-.3,.74),(.25,4.55,.44,.62),(-.4,4.75,-.35,.58)]):
    clusters.append(sphere('Canopy cluster',(x,y,z),(s,s*.78,s),leaf2 if i%2==0 else leaf,8,5))
# join tree parts by material
join_by_mat([trunk],'BR_Tree_Bark')
join_by_mat([o for o in fol+clusters if any(m.name == leaf.name for m in o.data.materials)],'BR_Tree_Foliage')
join_by_mat([o for o in fol+clusters if any(m.name == leaf2.name for m in o.data.materials)],'BR_Tree_FoliageLight')
# export visible selected objects only to target FBXs
def export_selected(path, objects):
    bpy.ops.object.select_all(action='DESELECT')
    for o in objects: o.select=True
    bpy.context.scene.objects.active=objects[0]
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', object_types={'MESH'}, bake_space_transform=False, add_leaf_bones=False, path_mode='AUTO')
# collections groups
fighter_objs=[o for o in bpy.context.scene.objects if o.name.startswith('BR_Fighter_')]
tree_objs=[o for o in bpy.context.scene.objects if o.name.startswith('BR_Tree_')]
export_selected(os.path.join(OUT,'Resources/Fighters/BR_Fighter.fbx'),fighter_objs)
export_selected(os.path.join(OUT,'Resources/Environment/BR_Tree.fbx'),tree_objs)
# scene units and save editable source
bpy.ops.object.select_all(action='DESELECT')
for o in bpy.context.scene.objects: o.select=True
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(ROOT,'BlenderSource','MiniBR_Original_Assets.blend'))
print('ASSET_RESULT',len(fighter_objs),len(tree_objs),[o.name for o in fighter_objs],[o.name for o in tree_objs])
