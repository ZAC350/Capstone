import argparse
import csv
import math
import sys
from pathlib import Path

import bpy
from mathutils import Euler, Vector


ELEMENTS = [
    ("H", "Hydrogen", [1]), ("He", "Helium", [2]),
    ("Li", "Lithium", [2, 1]), ("Be", "Beryllium", [2, 2]), ("B", "Boron", [2, 3]), ("C", "Carbon", [2, 4]), ("N", "Nitrogen", [2, 5]), ("O", "Oxygen", [2, 6]), ("F", "Fluorine", [2, 7]), ("Ne", "Neon", [2, 8]),
    ("Na", "Sodium", [2, 8, 1]), ("Mg", "Magnesium", [2, 8, 2]), ("Al", "Aluminium", [2, 8, 3]), ("Si", "Silicon", [2, 8, 4]), ("P", "Phosphorus", [2, 8, 5]), ("S", "Sulfur", [2, 8, 6]), ("Cl", "Chlorine", [2, 8, 7]), ("Ar", "Argon", [2, 8, 8]),
    ("K", "Potassium", [2, 8, 8, 1]), ("Ca", "Calcium", [2, 8, 8, 2]), ("Sc", "Scandium", [2, 8, 9, 2]), ("Ti", "Titanium", [2, 8, 10, 2]), ("V", "Vanadium", [2, 8, 11, 2]), ("Cr", "Chromium", [2, 8, 13, 1]), ("Mn", "Manganese", [2, 8, 13, 2]), ("Fe", "Iron", [2, 8, 14, 2]), ("Co", "Cobalt", [2, 8, 15, 2]), ("Ni", "Nickel", [2, 8, 16, 2]), ("Cu", "Copper", [2, 8, 18, 1]), ("Zn", "Zinc", [2, 8, 18, 2]), ("Ga", "Gallium", [2, 8, 18, 3]), ("Ge", "Germanium", [2, 8, 18, 4]), ("As", "Arsenic", [2, 8, 18, 5]), ("Se", "Selenium", [2, 8, 18, 6]), ("Br", "Bromine", [2, 8, 18, 7]), ("Kr", "Krypton", [2, 8, 18, 8]),
    ("Rb", "Rubidium", [2, 8, 18, 8, 1]), ("Sr", "Strontium", [2, 8, 18, 8, 2]), ("Y", "Yttrium", [2, 8, 18, 9, 2]), ("Zr", "Zirconium", [2, 8, 18, 10, 2]), ("Nb", "Niobium", [2, 8, 18, 12, 1]), ("Mo", "Molybdenum", [2, 8, 18, 13, 1]), ("Tc", "Technetium", [2, 8, 18, 13, 2]), ("Ru", "Ruthenium", [2, 8, 18, 15, 1]), ("Rh", "Rhodium", [2, 8, 18, 16, 1]), ("Pd", "Palladium", [2, 8, 18, 18]), ("Ag", "Silver", [2, 8, 18, 18, 1]), ("Cd", "Cadmium", [2, 8, 18, 18, 2]), ("In", "Indium", [2, 8, 18, 18, 3]), ("Sn", "Tin", [2, 8, 18, 18, 4]), ("Sb", "Antimony", [2, 8, 18, 18, 5]), ("Te", "Tellurium", [2, 8, 18, 18, 6]), ("I", "Iodine", [2, 8, 18, 18, 7]), ("Xe", "Xenon", [2, 8, 18, 18, 8]),
    ("Cs", "Cesium", [2, 8, 18, 18, 8, 1]), ("Ba", "Barium", [2, 8, 18, 18, 8, 2]), ("La", "Lanthanum", [2, 8, 18, 18, 9, 2]), ("Ce", "Cerium", [2, 8, 18, 19, 9, 2]), ("Pr", "Praseodymium", [2, 8, 18, 21, 8, 2]), ("Nd", "Neodymium", [2, 8, 18, 22, 8, 2]), ("Pm", "Promethium", [2, 8, 18, 23, 8, 2]), ("Sm", "Samarium", [2, 8, 18, 24, 8, 2]), ("Eu", "Europium", [2, 8, 18, 25, 8, 2]), ("Gd", "Gadolinium", [2, 8, 18, 25, 9, 2]), ("Tb", "Terbium", [2, 8, 18, 27, 8, 2]), ("Dy", "Dysprosium", [2, 8, 18, 28, 8, 2]), ("Ho", "Holmium", [2, 8, 18, 29, 8, 2]), ("Er", "Erbium", [2, 8, 18, 30, 8, 2]), ("Tm", "Thulium", [2, 8, 18, 31, 8, 2]), ("Yb", "Ytterbium", [2, 8, 18, 32, 8, 2]), ("Lu", "Lutetium", [2, 8, 18, 32, 9, 2]), ("Hf", "Hafnium", [2, 8, 18, 32, 10, 2]), ("Ta", "Tantalum", [2, 8, 18, 32, 11, 2]), ("W", "Tungsten", [2, 8, 18, 32, 12, 2]), ("Re", "Rhenium", [2, 8, 18, 32, 13, 2]), ("Os", "Osmium", [2, 8, 18, 32, 14, 2]), ("Ir", "Iridium", [2, 8, 18, 32, 15, 2]), ("Pt", "Platinum", [2, 8, 18, 32, 17, 1]), ("Au", "Gold", [2, 8, 18, 32, 18, 1]), ("Hg", "Mercury", [2, 8, 18, 32, 18, 2]), ("Tl", "Thallium", [2, 8, 18, 32, 18, 3]), ("Pb", "Lead", [2, 8, 18, 32, 18, 4]), ("Bi", "Bismuth", [2, 8, 18, 32, 18, 5]), ("Po", "Polonium", [2, 8, 18, 32, 18, 6]), ("At", "Astatine", [2, 8, 18, 32, 18, 7]), ("Rn", "Radon", [2, 8, 18, 32, 18, 8]),
    ("Fr", "Francium", [2, 8, 18, 32, 18, 8, 1]), ("Ra", "Radium", [2, 8, 18, 32, 18, 8, 2]), ("Ac", "Actinium", [2, 8, 18, 32, 18, 9, 2]), ("Th", "Thorium", [2, 8, 18, 32, 18, 10, 2]), ("Pa", "Protactinium", [2, 8, 18, 32, 20, 9, 2]), ("U", "Uranium", [2, 8, 18, 32, 21, 9, 2]), ("Np", "Neptunium", [2, 8, 18, 32, 22, 9, 2]), ("Pu", "Plutonium", [2, 8, 18, 32, 24, 8, 2]), ("Am", "Americium", [2, 8, 18, 32, 25, 8, 2]), ("Cm", "Curium", [2, 8, 18, 32, 25, 9, 2]), ("Bk", "Berkelium", [2, 8, 18, 32, 27, 8, 2]), ("Cf", "Californium", [2, 8, 18, 32, 28, 8, 2]), ("Es", "Einsteinium", [2, 8, 18, 32, 29, 8, 2]), ("Fm", "Fermium", [2, 8, 18, 32, 30, 8, 2]), ("Md", "Mendelevium", [2, 8, 18, 32, 31, 8, 2]), ("No", "Nobelium", [2, 8, 18, 32, 32, 8, 2]), ("Lr", "Lawrencium", [2, 8, 18, 32, 32, 8, 3]), ("Rf", "Rutherfordium", [2, 8, 18, 32, 32, 10, 2]), ("Db", "Dubnium", [2, 8, 18, 32, 32, 11, 2]), ("Sg", "Seaborgium", [2, 8, 18, 32, 32, 12, 2]), ("Bh", "Bohrium", [2, 8, 18, 32, 32, 13, 2]), ("Hs", "Hassium", [2, 8, 18, 32, 32, 14, 2]), ("Mt", "Meitnerium", [2, 8, 18, 32, 32, 15, 2]), ("Ds", "Darmstadtium", [2, 8, 18, 32, 32, 16, 2]), ("Rg", "Roentgenium", [2, 8, 18, 32, 32, 17, 2]), ("Cn", "Copernicium", [2, 8, 18, 32, 32, 18, 2]), ("Nh", "Nihonium", [2, 8, 18, 32, 32, 18, 3]), ("Fl", "Flerovium", [2, 8, 18, 32, 32, 18, 4]), ("Mc", "Moscovium", [2, 8, 18, 32, 32, 18, 5]), ("Lv", "Livermorium", [2, 8, 18, 32, 32, 18, 6]), ("Ts", "Tennessine", [2, 8, 18, 32, 32, 18, 7]), ("Og", "Oganesson", [2, 8, 18, 32, 32, 18, 8]),
]


def make_material(name, color, emission=False, strength=0.0):
    mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = color
        bsdf.inputs["Roughness"].default_value = 0.4
        bsdf.inputs["Metallic"].default_value = 0.0
        if emission:
            bsdf.inputs["Emission Color"].default_value = color
            bsdf.inputs["Emission Strength"].default_value = strength
    return mat


def add_uv_sphere(name, location, radius, material, segments=32, rings=16):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=rings, radius=radius, location=location)
    obj = bpy.context.object
    obj.name = name
    obj.data.name = f"{name}_mesh"
    obj.data.materials.append(material)
    return obj


def add_shell_ring(name, radius, rotation, material):
    bpy.ops.mesh.primitive_torus_add(major_radius=radius, minor_radius=0.015, major_segments=160, minor_segments=8)
    obj = bpy.context.object
    obj.name = name
    obj.rotation_euler = rotation
    obj.data.materials.append(material)
    return obj


def ring_point(radius, index, count, shell_index):
    angle = (2 * math.pi * index / count) + (shell_index * math.pi / 7)
    return Vector((math.cos(angle) * radius, math.sin(angle) * radius, 0.0))


def rotate_point(point, rotation):
    matrix = rotation.to_matrix().to_4x4()
    return matrix @ point


def add_label(symbol, name, z, shells, outer_radius, material):
    bpy.ops.object.text_add(location=(-outer_radius, -outer_radius - 0.9, 0.0), rotation=(math.radians(72), 0, 0))
    text = bpy.context.object
    text.name = "element_label"
    text.data.body = f"{z} {symbol}  {name}\\nElectrons: {'-'.join(map(str, shells))}"
    text.data.align_x = "LEFT"
    text.data.align_y = "CENTER"
    text.data.size = 0.28
    text.data.materials.append(material)
    return text


def clear_scene():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    for datablock in (bpy.data.meshes, bpy.data.curves, bpy.data.materials):
        for item in list(datablock):
            if item.users == 0:
                datablock.remove(item)


def build_atom(symbol, name, z, shells):
    clear_scene()

    proton_mat = make_material("proton_red", (0.95, 0.12, 0.10, 1))
    neutron_mat = make_material("neutron_blue", (0.12, 0.28, 0.95, 1))
    electron_mat = make_material("electron_cyan_glow", (0.1, 0.85, 1.0, 1), True, 1.8)
    shell_mat = make_material("orbit_soft_white", (0.82, 0.92, 1.0, 0.45), True, 0.45)
    label_mat = make_material("label_white", (0.92, 0.96, 1.0, 1), True, 0.6)

    nucleus_radius = 0.42 + math.sqrt(z) * 0.045
    add_uv_sphere("nucleus_proton_mass", (-nucleus_radius * 0.16, 0, 0), nucleus_radius, proton_mat, 48, 24)
    add_uv_sphere("nucleus_neutron_mass", (nucleus_radius * 0.16, 0, 0), nucleus_radius * 0.96, neutron_mat, 48, 24)

    rotations = [
        Euler((0, 0, 0)),
        Euler((math.radians(64), 0, math.radians(18))),
        Euler((math.radians(-62), math.radians(22), math.radians(48))),
        Euler((math.radians(25), math.radians(70), math.radians(10))),
        Euler((math.radians(-35), math.radians(42), math.radians(86))),
        Euler((math.radians(78), math.radians(12), math.radians(-24))),
        Euler((math.radians(-78), math.radians(54), math.radians(36))),
    ]

    outer_radius = 0
    for shell_index, count in enumerate(shells):
        radius = 1.25 + shell_index * 0.82
        outer_radius = radius
        rotation = rotations[shell_index % len(rotations)]
        add_shell_ring(f"shell_{shell_index + 1:02d}_{count}_electrons", radius, rotation, shell_mat)
        electron_radius = max(0.07, 0.14 - shell_index * 0.008)
        for i in range(count):
            point = rotate_point(ring_point(radius, i, count, shell_index), rotation)
            add_uv_sphere(f"electron_{shell_index + 1:02d}_{i + 1:02d}", point, electron_radius, electron_mat, 24, 12)

    add_label(symbol, name, z, shells, outer_radius, label_mat)

    bpy.ops.object.light_add(type="AREA", location=(0, -5.5, 4.5))
    bpy.context.object.name = "large_softbox"
    bpy.context.object.data.energy = 450
    bpy.context.object.data.size = 5

    bpy.ops.object.camera_add(location=(0, -8.5, 4.2), rotation=(math.radians(63), 0, 0))
    bpy.context.scene.camera = bpy.context.object

    bpy.context.scene.render.engine = "CYCLES"
    bpy.context.scene.cycles.samples = 64
    bpy.context.scene.view_settings.view_transform = "Filmic"
    bpy.context.scene.world.color = (0.012, 0.014, 0.02)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--output-dir", required=True)
    parser.add_argument("--only", default="")
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    args = parser.parse_args(argv)

    output_dir = Path(args.output_dir)
    output_dir.mkdir(parents=True, exist_ok=True)
    wanted = {s.strip().lower() for s in args.only.split(",") if s.strip()}
    manifest_rows = []

    for z, (symbol, name, shells) in enumerate(ELEMENTS, start=1):
        if wanted and symbol.lower() not in wanted and name.lower() not in wanted:
            continue
        assert sum(shells) == z, f"{symbol} shell count sums to {sum(shells)}, expected {z}"
        build_atom(symbol, name, z, shells)
        file_name = f"{z:03d}_{symbol}_{name.replace(' ', '_')}.blend"
        out_path = output_dir / file_name
        bpy.ops.wm.save_as_mainfile(filepath=str(out_path))
        manifest_rows.append({
            "atomic_number": z,
            "symbol": symbol,
            "name": name,
            "shells": "-".join(map(str, shells)),
            "file": file_name,
        })

    manifest = output_dir / "manifest.csv"
    with manifest.open("w", newline="", encoding="utf-8") as handle:
        writer = csv.DictWriter(handle, fieldnames=["atomic_number", "symbol", "name", "shells", "file"])
        writer.writeheader()
        writer.writerows(manifest_rows)


if __name__ == "__main__":
    main()
