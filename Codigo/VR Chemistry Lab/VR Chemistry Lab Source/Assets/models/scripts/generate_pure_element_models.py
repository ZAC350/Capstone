import argparse
import csv
import math
import sys
from pathlib import Path

import bpy
from mathutils import Euler, Vector


ELEMENTS = [
    ("H", "Hydrogen"), ("He", "Helium"), ("Li", "Lithium"), ("Be", "Beryllium"), ("B", "Boron"), ("C", "Carbon"),
    ("N", "Nitrogen"), ("O", "Oxygen"), ("F", "Fluorine"), ("Ne", "Neon"), ("Na", "Sodium"), ("Mg", "Magnesium"),
    ("Al", "Aluminium"), ("Si", "Silicon"), ("P", "Phosphorus"), ("S", "Sulfur"), ("Cl", "Chlorine"), ("Ar", "Argon"),
    ("K", "Potassium"), ("Ca", "Calcium"), ("Sc", "Scandium"), ("Ti", "Titanium"), ("V", "Vanadium"), ("Cr", "Chromium"),
    ("Mn", "Manganese"), ("Fe", "Iron"), ("Co", "Cobalt"), ("Ni", "Nickel"), ("Cu", "Copper"), ("Zn", "Zinc"),
    ("Ga", "Gallium"), ("Ge", "Germanium"), ("As", "Arsenic"), ("Se", "Selenium"), ("Br", "Bromine"), ("Kr", "Krypton"),
    ("Rb", "Rubidium"), ("Sr", "Strontium"), ("Y", "Yttrium"), ("Zr", "Zirconium"), ("Nb", "Niobium"), ("Mo", "Molybdenum"),
    ("Tc", "Technetium"), ("Ru", "Ruthenium"), ("Rh", "Rhodium"), ("Pd", "Palladium"), ("Ag", "Silver"), ("Cd", "Cadmium"),
    ("In", "Indium"), ("Sn", "Tin"), ("Sb", "Antimony"), ("Te", "Tellurium"), ("I", "Iodine"), ("Xe", "Xenon"),
    ("Cs", "Cesium"), ("Ba", "Barium"), ("La", "Lanthanum"), ("Ce", "Cerium"), ("Pr", "Praseodymium"), ("Nd", "Neodymium"),
    ("Pm", "Promethium"), ("Sm", "Samarium"), ("Eu", "Europium"), ("Gd", "Gadolinium"), ("Tb", "Terbium"), ("Dy", "Dysprosium"),
    ("Ho", "Holmium"), ("Er", "Erbium"), ("Tm", "Thulium"), ("Yb", "Ytterbium"), ("Lu", "Lutetium"), ("Hf", "Hafnium"),
    ("Ta", "Tantalum"), ("W", "Tungsten"), ("Re", "Rhenium"), ("Os", "Osmium"), ("Ir", "Iridium"), ("Pt", "Platinum"),
    ("Au", "Gold"), ("Hg", "Mercury"), ("Tl", "Thallium"), ("Pb", "Lead"), ("Bi", "Bismuth"), ("Po", "Polonium"),
    ("At", "Astatine"), ("Rn", "Radon"), ("Fr", "Francium"), ("Ra", "Radium"), ("Ac", "Actinium"), ("Th", "Thorium"),
    ("Pa", "Protactinium"), ("U", "Uranium"), ("Np", "Neptunium"), ("Pu", "Plutonium"), ("Am", "Americium"), ("Cm", "Curium"),
    ("Bk", "Berkelium"), ("Cf", "Californium"), ("Es", "Einsteinium"), ("Fm", "Fermium"), ("Md", "Mendelevium"), ("No", "Nobelium"),
    ("Lr", "Lawrencium"), ("Rf", "Rutherfordium"), ("Db", "Dubnium"), ("Sg", "Seaborgium"), ("Bh", "Bohrium"), ("Hs", "Hassium"),
    ("Mt", "Meitnerium"), ("Ds", "Darmstadtium"), ("Rg", "Roentgenium"), ("Cn", "Copernicium"), ("Nh", "Nihonium"), ("Fl", "Flerovium"),
    ("Mc", "Moscovium"), ("Lv", "Livermorium"), ("Ts", "Tennessine"), ("Og", "Oganesson"),
]


DIATOMIC_GASES = {"H", "N", "O", "F", "Cl"}
NOBLE_GASES = {"He", "Ne", "Ar", "Kr", "Xe", "Rn", "Og"}
LIQUIDS = {"Br", "Hg"}
NONMETAL_SOLIDS = {"C", "P", "S", "Se", "I"}
METALLOIDS = {"B", "Si", "Ge", "As", "Sb", "Te", "At"}
RADIOACTIVE_CONTAINED = {"Tc", "Pm", "Po", "At", "Rn", "Fr", "Ra", "Ac", "Th", "Pa", "U", "Np", "Pu", "Am", "Cm", "Bk", "Cf", "Es", "Fm", "Md", "No", "Lr"}
SYNTHETIC = {"Rf", "Db", "Sg", "Bh", "Hs", "Mt", "Ds", "Rg", "Cn", "Nh", "Fl", "Mc", "Lv", "Ts", "Og"}

SPECIAL_COLORS = {
    "H": (0.75, 0.94, 1.0, 1), "He": (1.0, 0.78, 0.35, 1), "C": (0.02, 0.021, 0.024, 1),
    "N": (0.36, 0.48, 1.0, 1), "O": (0.9, 0.08, 0.06, 1), "F": (0.95, 0.95, 0.25, 1),
    "Ne": (1.0, 0.18, 0.08, 1), "Na": (0.82, 0.82, 0.76, 1), "Mg": (0.68, 0.70, 0.68, 1),
    "Al": (0.86, 0.88, 0.86, 1), "Si": (0.22, 0.24, 0.30, 1), "P": (0.78, 0.2, 0.16, 1),
    "S": (1.0, 0.82, 0.05, 1), "Cl": (0.54, 0.94, 0.18, 1), "Ar": (0.52, 0.7, 1.0, 1),
    "K": (0.72, 0.72, 0.68, 1), "Ca": (0.70, 0.72, 0.70, 1), "Fe": (0.48, 0.45, 0.42, 1),
    "Cu": (0.93, 0.45, 0.18, 1), "Zn": (0.66, 0.68, 0.72, 1), "Br": (0.42, 0.08, 0.025, 1),
    "Ag": (0.92, 0.94, 0.96, 1), "I": (0.14, 0.06, 0.18, 1), "Xe": (0.55, 0.74, 1.0, 1),
    "Cs": (0.78, 0.72, 0.62, 1), "W": (0.42, 0.43, 0.45, 1), "Pt": (0.82, 0.82, 0.76, 1),
    "Au": (1.0, 0.68, 0.18, 1), "Hg": (0.76, 0.82, 0.86, 1), "Pb": (0.42, 0.46, 0.50, 1),
    "Bi": (0.78, 0.64, 0.76, 1), "U": (0.36, 0.48, 0.28, 1),
}


def material(name, color, metallic=0.0, roughness=0.35, alpha=1.0, emission=0.0):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        rgba = (color[0], color[1], color[2], alpha)
        bsdf.inputs["Base Color"].default_value = rgba
        bsdf.inputs["Alpha"].default_value = alpha
        bsdf.inputs["Metallic"].default_value = metallic
        bsdf.inputs["Roughness"].default_value = roughness
        bsdf.inputs["Emission Color"].default_value = rgba
        bsdf.inputs["Emission Strength"].default_value = emission
    if alpha < 1:
        mat.blend_method = "BLEND"
        mat.use_screen_refraction = True
        mat.show_transparent_back = True
    return mat


def clear_scene():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    for collection in (bpy.data.meshes, bpy.data.curves, bpy.data.materials):
        for item in list(collection):
            if item.users == 0:
                collection.remove(item)


def shade(obj):
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.shade_smooth()
    obj.select_set(False)
    return obj


def add_cube(name, loc, scale, mat):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    obj = bpy.context.object
    obj.name = name
    obj.dimensions = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(mat)
    return obj


def add_sphere(name, loc, radius, mat, segments=32):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=max(8, segments // 2), radius=radius, location=loc)
    obj = bpy.context.object
    obj.name = name
    obj.data.materials.append(mat)
    return shade(obj)


def add_cylinder(name, loc, radius, depth, mat, vertices=64):
    bpy.ops.mesh.primitive_cylinder_add(vertices=vertices, radius=radius, depth=depth, location=loc)
    obj = bpy.context.object
    obj.name = name
    obj.data.materials.append(mat)
    return shade(obj)


def add_plinth(symbol, name, z, category):
    base_mat = material("matte_black_plinth", (0.025, 0.026, 0.03, 1), roughness=0.72)
    add_cube("display_plinth", (0, 0, -0.12), (3.8, 2.4, 0.24), base_mat)
    label_mat = material("engraved_label_white", (0.9, 0.94, 1.0, 1), emission=0.4)
    bpy.ops.object.text_add(location=(-1.65, -1.05, 0.04), rotation=(math.radians(75), 0, 0))
    text = bpy.context.object
    text.name = "element_sample_label"
    text.data.body = f"{z:03d}  {symbol}  {name}\\nPure element: {category}"
    text.data.align_x = "LEFT"
    text.data.size = 0.18
    text.data.materials.append(label_mat)


def add_glass_capsule(height=2.1, radius=0.72):
    glass = material("clear_glass_capsule", (0.78, 0.92, 1.0, 1), roughness=0.03, alpha=0.24)
    add_cylinder("transparent_sample_capsule", (0, 0, height / 2), radius, height, glass, 96)
    add_sphere("capsule_top", (0, 0, height), radius, glass, 64)
    add_sphere("capsule_bottom", (0, 0, 0), radius, glass, 64)


def make_metal(symbol, color):
    mat = material(f"{symbol}_polished_metal", color, metallic=1.0, roughness=0.24)
    ingot = add_cube("pure_metal_ingot", (0, 0, 0.36), (2.1, 1.0, 0.55), mat)
    bevel = ingot.modifiers.new("soft_cast_edges", "BEVEL")
    bevel.width = 0.12
    bevel.segments = 5
    ingot.modifiers.new("weighted_ingot_normals", "WEIGHTED_NORMAL")
    for i, x in enumerate([-0.65, 0.0, 0.65]):
        add_sphere(f"metal_grain_{i + 1}", (x, 0.18 * math.sin(i), 0.78 + i * 0.015), 0.18, mat, 24)


def make_crystals(symbol, color, dark_core=False):
    mat = material(f"{symbol}_crystal_material", color, metallic=0.0 if dark_core else 0.15, roughness=0.28, emission=0.12 if symbol in {"S", "Se"} else 0)
    for i in range(9):
        angle = i * math.tau / 9
        radius = 0.18 + (i % 3) * 0.09
        bpy.ops.mesh.primitive_cone_add(vertices=6, radius1=radius, radius2=radius * 0.35, depth=0.95 + (i % 4) * 0.22, location=(math.cos(angle) * 0.55, math.sin(angle) * 0.35, 0.55))
        crystal = bpy.context.object
        crystal.name = f"pure_crystal_{i + 1:02d}"
        crystal.rotation_euler = Euler((math.radians(12 + i * 7), math.radians(18 - i * 3), angle))
        crystal.data.materials.append(mat)
        shade(crystal)


def make_carbon():
    graphite = material("graphite_black", (0.018, 0.018, 0.02, 1), metallic=0.15, roughness=0.48)
    diamond = material("diamond_clear", (0.82, 0.96, 1.0, 1), roughness=0.02, alpha=0.46)
    for i in range(5):
        slab = add_cube(f"graphite_layer_{i + 1}", (-0.55, 0, 0.22 + i * 0.08), (1.25, 0.9, 0.035), graphite)
        slab.rotation_euler.z = math.radians(i * 5)
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=0.54, location=(0.75, 0, 0.65))
    obj = bpy.context.object
    obj.name = "diamond_allotrope_crystal"
    obj.scale.z = 1.28
    obj.data.materials.append(diamond)
    shade(obj)


def make_liquid(symbol, color):
    liquid_mat = material(f"{symbol}_liquid", color, metallic=1.0 if symbol == "Hg" else 0.0, roughness=0.08, alpha=0.82)
    add_glass_capsule(1.8, 0.62)
    add_cylinder("liquid_pool", (0, 0, 0.35), 0.58, 0.38, liquid_mat, 96)
    for i, x in enumerate([-0.28, 0.12, 0.32]):
        add_sphere(f"liquid_droplet_{i + 1}", (x, -0.07 * i, 0.65 + 0.08 * i), 0.16 - i * 0.025, liquid_mat, 48)


def make_diatomic_gas(symbol, color):
    gas_mat = material(f"{symbol}_gas_molecule", color, roughness=0.22, alpha=0.72, emission=0.25)
    bond_mat = material(f"{symbol}_bond", (0.84, 0.9, 1.0, 1), roughness=0.18, alpha=0.65, emission=0.12)
    add_glass_capsule(2.1, 0.72)
    for i in range(8):
        angle = i * math.tau / 8
        center = Vector((math.cos(angle) * 0.38, math.sin(angle * 1.7) * 0.25, 0.45 + (i % 5) * 0.32))
        direction = Vector((math.cos(angle + 0.8), math.sin(angle + 0.8), 0.25)).normalized()
        p1 = center - direction * 0.12
        p2 = center + direction * 0.12
        add_sphere(f"{symbol}_atom_pair_{i + 1}_a", p1, 0.09, gas_mat, 24)
        add_sphere(f"{symbol}_atom_pair_{i + 1}_b", p2, 0.09, gas_mat, 24)
        bond = add_cylinder(f"{symbol}_diatomic_bond_{i + 1}", center, 0.025, 0.24, bond_mat, 16)
        bond.rotation_euler = direction.to_track_quat("Z", "Y").to_euler()


def make_noble_gas(symbol, color):
    tube_mat = material(f"{symbol}_glow", color, alpha=0.58, emission=1.6)
    add_glass_capsule(2.2, 0.68)
    for i in range(16):
        angle = i * math.tau / 16
        add_sphere(f"{symbol}_glowing_atom_{i + 1:02d}", (math.cos(angle) * 0.42, math.sin(angle * 2.0) * 0.32, 0.35 + (i % 8) * 0.24), 0.055, tube_mat, 20)
    add_cylinder("glowing_gas_column", (0, 0, 1.08), 0.18, 1.75, tube_mat, 48)


def make_contained_sample(symbol, color, synthetic=False):
    sample_mat = material(f"{symbol}_contained_sample", color, metallic=0.8, roughness=0.2, emission=0.15 if synthetic else 0.04)
    shield_mat = material("dark_lead_shielding", (0.1, 0.11, 0.12, 1), metallic=0.85, roughness=0.32)
    add_cube("lead_sample_tray", (0, 0, 0.22), (1.65, 1.0, 0.26), shield_mat)
    add_glass_capsule(1.65, 0.5)
    add_cylinder("sealed_pure_sample_disk", (0, 0, 0.42), 0.38, 0.16, sample_mat, 64)
    for i in range(6 if synthetic else 3):
        angle = i * math.tau / (6 if synthetic else 3)
        add_sphere(f"small_sample_fragment_{i + 1}", (math.cos(angle) * 0.2, math.sin(angle) * 0.17, 0.6 + 0.03 * i), 0.065, sample_mat, 20)


def setup_scene(symbol, name, z, category):
    add_plinth(symbol, name, z, category)
    bpy.ops.object.light_add(type="AREA", location=(0, -4.5, 5.0))
    bpy.context.object.name = "large_softbox"
    bpy.context.object.data.energy = 520
    bpy.context.object.data.size = 4.5
    bpy.ops.object.light_add(type="POINT", location=(-2.6, 2.1, 2.8))
    bpy.context.object.name = "cool_rim_light"
    bpy.context.object.data.energy = 90
    bpy.ops.object.camera_add(location=(0, -5.2, 2.7), rotation=(math.radians(63), 0, 0))
    bpy.context.scene.camera = bpy.context.object
    bpy.context.scene.render.engine = "CYCLES"
    bpy.context.scene.cycles.samples = 64
    bpy.context.scene.view_settings.view_transform = "Filmic"
    bpy.context.scene.world.color = (0.012, 0.013, 0.017)


def classify(symbol):
    if symbol in LIQUIDS:
        return "liquid"
    if symbol in DIATOMIC_GASES:
        return "diatomic gas"
    if symbol in NOBLE_GASES:
        return "noble gas"
    if symbol == "C":
        return "solid allotropes"
    if symbol in SYNTHETIC:
        return "synthetic contained sample"
    if symbol in RADIOACTIVE_CONTAINED:
        return "radioactive contained sample"
    if symbol in NONMETAL_SOLIDS:
        return "solid nonmetal crystals"
    if symbol in METALLOIDS:
        return "metalloid crystals"
    return "metallic solid"


def color_for(symbol, z):
    if symbol in SPECIAL_COLORS:
        return SPECIAL_COLORS[symbol]
    drift = (math.sin(z * 1.7) + 1) * 0.07
    return (0.58 + drift, 0.60 + drift * 0.6, 0.62 + drift * 0.35, 1)


def build_element(symbol, name, z):
    clear_scene()
    category = classify(symbol)
    color = color_for(symbol, z)
    if category == "liquid":
        make_liquid(symbol, color)
    elif category == "diatomic gas":
        make_diatomic_gas(symbol, color)
    elif category == "noble gas":
        make_noble_gas(symbol, color)
    elif category == "solid allotropes":
        make_carbon()
    elif category == "synthetic contained sample":
        make_contained_sample(symbol, color, True)
    elif category == "radioactive contained sample":
        make_contained_sample(symbol, color, False)
    elif "crystals" in category:
        make_crystals(symbol, color, symbol in {"B", "Si", "Ge", "As", "Sb", "Te", "I"})
    else:
        make_metal(symbol, color)
    setup_scene(symbol, name, z, category)
    return category


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--output-dir", required=True)
    parser.add_argument("--only", default="")
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    args = parser.parse_args(argv)

    output_dir = Path(args.output_dir)
    output_dir.mkdir(parents=True, exist_ok=True)
    wanted = {item.strip().lower() for item in args.only.split(",") if item.strip()}
    rows = []

    for z, (symbol, name) in enumerate(ELEMENTS, start=1):
        if wanted and symbol.lower() not in wanted and name.lower() not in wanted:
            continue
        category = build_element(symbol, name, z)
        file_name = f"{z:03d}_{symbol}_{name.replace(' ', '_')}_pure_form.blend"
        bpy.ops.wm.save_as_mainfile(filepath=str(output_dir / file_name))
        rows.append({"atomic_number": z, "symbol": symbol, "name": name, "pure_form_visual": category, "file": file_name})

    with (output_dir / "manifest.csv").open("w", newline="", encoding="utf-8") as handle:
        writer = csv.DictWriter(handle, fieldnames=["atomic_number", "symbol", "name", "pure_form_visual", "file"])
        writer.writeheader()
        writer.writerows(rows)


if __name__ == "__main__":
    main()
