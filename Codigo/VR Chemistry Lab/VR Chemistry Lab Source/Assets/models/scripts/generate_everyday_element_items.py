import argparse
import csv
import math
import sys
from pathlib import Path

import bpy
from mathutils import Euler, Vector


ELEMENT_ITEMS = [
    ("H", "Hydrogen", "water droplet", "Hydrogen is part of water."),
    ("He", "Helium", "party balloon", "Helium fills floating balloons."),
    ("Li", "Lithium", "phone battery", "Lithium-ion batteries power phones."),
    ("Be", "Beryllium", "speaker cone", "Beryllium is used in premium speaker tweeters."),
    ("B", "Boron", "borosilicate glass cup", "Boron is used in heat-resistant glass."),
    ("C", "Carbon", "pencil graphite", "Graphite pencil cores are carbon."),
    ("N", "Nitrogen", "snack bag", "Nitrogen keeps packaged food fresh."),
    ("O", "Oxygen", "breathing mask", "Oxygen is used for breathing support."),
    ("F", "Fluorine", "toothpaste tube", "Fluoride compounds help protect teeth."),
    ("Ne", "Neon", "neon sign", "Neon glows in illuminated signs."),
    ("Na", "Sodium", "salt shaker", "Table salt contains sodium."),
    ("Mg", "Magnesium", "fire starter", "Magnesium burns brightly in fire starters."),
    ("Al", "Aluminium", "soda can", "Aluminium is used for beverage cans."),
    ("Si", "Silicon", "computer chip", "Silicon is the base of microchips."),
    ("P", "Phosphorus", "matchbox", "Phosphorus compounds are used in matches."),
    ("S", "Sulfur", "garden fertilizer bag", "Sulfur is a plant nutrient and soil additive."),
    ("Cl", "Chlorine", "pool tablet", "Chlorine disinfects pools."),
    ("Ar", "Argon", "light bulb", "Argon fills many light bulbs."),
    ("K", "Potassium", "banana", "Bananas are known for potassium content."),
    ("Ca", "Calcium", "milk carton", "Milk is associated with calcium."),
    ("Sc", "Scandium", "bike frame", "Scandium alloys appear in lightweight sports gear."),
    ("Ti", "Titanium", "eyeglass frame", "Titanium is used in strong light frames."),
    ("V", "Vanadium", "wrench", "Vanadium strengthens tool steel."),
    ("Cr", "Chromium", "chrome faucet", "Chromium gives chrome plating its shine."),
    ("Mn", "Manganese", "alkaline battery", "Manganese dioxide is used in alkaline batteries."),
    ("Fe", "Iron", "iron skillet", "Cast iron cookware is mostly iron."),
    ("Co", "Cobalt", "blue glass bead", "Cobalt compounds make vivid blue glass."),
    ("Ni", "Nickel", "rechargeable battery", "Nickel appears in rechargeable batteries."),
    ("Cu", "Copper", "copper wire", "Copper wiring is common in electronics."),
    ("Zn", "Zinc", "galvanized nail", "Zinc coats galvanized steel."),
    ("Ga", "Gallium", "LED chip", "Gallium compounds are used in LEDs."),
    ("Ge", "Germanium", "camera lens", "Germanium is used in infrared optics."),
    ("As", "Arsenic", "sealed wood sample", "Arsenic compounds were used in treated wood."),
    ("Se", "Selenium", "solar cell", "Selenium appears in some photovoltaic materials."),
    ("Br", "Bromine", "photo film roll", "Silver bromide is used in photographic film."),
    ("Kr", "Krypton", "flashlight bulb", "Krypton can fill high-performance bulbs."),
    ("Rb", "Rubidium", "atomic clock", "Rubidium vapor is used in compact atomic clocks."),
    ("Sr", "Strontium", "red firework", "Strontium salts make red fireworks."),
    ("Y", "Yttrium", "red screen pixel", "Yttrium compounds help make red phosphors."),
    ("Zr", "Zirconium", "ceramic knife", "Zirconia ceramics are used in knives."),
    ("Nb", "Niobium", "superconducting magnet", "Niobium alloys are used in superconducting magnets."),
    ("Mo", "Molybdenum", "drill bit", "Molybdenum strengthens high-speed steel."),
    ("Tc", "Technetium", "medical scan vial", "Technetium-99m is used in medical imaging."),
    ("Ru", "Ruthenium", "hard drive disk", "Ruthenium is used in data storage layers."),
    ("Rh", "Rhodium", "car catalytic converter", "Rhodium is used in catalytic converters."),
    ("Pd", "Palladium", "car catalytic converter", "Palladium is used in catalytic converters."),
    ("Ag", "Silver", "silver spoon", "Silver is used in tableware and jewelry."),
    ("Cd", "Cadmium", "old rechargeable battery", "Cadmium was used in NiCd batteries."),
    ("In", "Indium", "touchscreen glass", "Indium tin oxide coats touchscreens."),
    ("Sn", "Tin", "tin can", "Tin plating protects cans."),
    ("Sb", "Antimony", "flame retardant plastic", "Antimony compounds are used in flame retardants."),
    ("Te", "Tellurium", "solar panel", "Cadmium telluride is used in solar panels."),
    ("I", "Iodine", "iodized salt", "Iodine is added to table salt."),
    ("Xe", "Xenon", "camera flash", "Xenon tubes produce bright flashes."),
    ("Cs", "Cesium", "atomic clock", "Cesium defines atomic time standards."),
    ("Ba", "Barium", "x-ray contrast cup", "Barium sulfate is used for medical contrast imaging."),
    ("La", "Lanthanum", "camera lens", "Lanthanum glass is used in optical lenses."),
    ("Ce", "Cerium", "lighter flint", "Cerium-rich mischmetal sparks in lighter flints."),
    ("Pr", "Praseodymium", "green glass", "Praseodymium colors glass and ceramics."),
    ("Nd", "Neodymium", "strong magnet", "Neodymium magnets are common powerful magnets."),
    ("Pm", "Promethium", "glow gauge", "Promethium has been used in luminous gauges."),
    ("Sm", "Samarium", "small magnet", "Samarium-cobalt magnets are heat resistant."),
    ("Eu", "Europium", "red display pixel", "Europium phosphors make red display colors."),
    ("Gd", "Gadolinium", "MRI contrast vial", "Gadolinium compounds are used in MRI contrast agents."),
    ("Tb", "Terbium", "green display pixel", "Terbium phosphors make green display colors."),
    ("Dy", "Dysprosium", "hard drive magnet", "Dysprosium improves high-temperature magnets."),
    ("Ho", "Holmium", "laser tool", "Holmium lasers are used in medical tools."),
    ("Er", "Erbium", "fiber optic amplifier", "Erbium-doped fibers amplify optical signals."),
    ("Tm", "Thulium", "portable x-ray source", "Thulium can be used in compact radiation sources."),
    ("Yb", "Ytterbium", "fiber laser", "Ytterbium is used in fiber lasers."),
    ("Lu", "Lutetium", "PET scanner crystal", "Lutetium compounds are used in detector crystals."),
    ("Hf", "Hafnium", "computer chip gate", "Hafnium oxide appears in modern chips."),
    ("Ta", "Tantalum", "tiny capacitor", "Tantalum capacitors are used in electronics."),
    ("W", "Tungsten", "light bulb filament", "Tungsten makes durable filaments."),
    ("Re", "Rhenium", "jet turbine blade", "Rhenium improves superalloys."),
    ("Os", "Osmium", "fountain pen tip", "Osmium alloys were used for hard pen tips."),
    ("Ir", "Iridium", "spark plug", "Iridium makes durable spark plug tips."),
    ("Pt", "Platinum", "platinum ring", "Platinum is used in jewelry."),
    ("Au", "Gold", "gold ring", "Gold is used in jewelry."),
    ("Hg", "Mercury", "thermometer", "Mercury was used in thermometers."),
    ("Tl", "Thallium", "infrared detector", "Thallium compounds are used in specialized detectors."),
    ("Pb", "Lead", "car battery", "Lead-acid batteries are common in cars."),
    ("Bi", "Bismuth", "pepto bottle", "Bismuth compounds are used in stomach medicine."),
    ("Po", "Polonium", "anti-static brush", "Polonium was used in anti-static devices."),
    ("At", "Astatine", "research vial", "Astatine is mainly a research isotope."),
    ("Rn", "Radon", "home radon detector", "Radon is detected in homes for safety."),
    ("Fr", "Francium", "research vial", "Francium has no ordinary use; it is represented as a research sample."),
    ("Ra", "Radium", "vintage clock dial", "Radium paint was used on old luminous dials."),
    ("Ac", "Actinium", "research vial", "Actinium is used in research and targeted therapies."),
    ("Th", "Thorium", "gas lantern mantle", "Thorium was used in lantern mantles."),
    ("Pa", "Protactinium", "research vial", "Protactinium is mostly a research element."),
    ("U", "Uranium", "ceramic glaze tile", "Uranium compounds were used in colored glass and glazes."),
    ("Np", "Neptunium", "research vial", "Neptunium is mostly a research material."),
    ("Pu", "Plutonium", "space battery", "Plutonium-238 powers some space probes."),
    ("Am", "Americium", "smoke detector", "Americium-241 is used in ionization smoke detectors."),
    ("Cm", "Curium", "research vial", "Curium is used in research and alpha sources."),
    ("Bk", "Berkelium", "research vial", "Berkelium is a laboratory research element."),
    ("Cf", "Californium", "neutron source case", "Californium is used in neutron sources."),
    ("Es", "Einsteinium", "research vial", "Einsteinium is a laboratory research element."),
    ("Fm", "Fermium", "research vial", "Fermium is a laboratory research element."),
    ("Md", "Mendelevium", "research vial", "Mendelevium is a laboratory research element."),
    ("No", "Nobelium", "research vial", "Nobelium is a laboratory research element."),
    ("Lr", "Lawrencium", "research vial", "Lawrencium is a laboratory research element."),
    ("Rf", "Rutherfordium", "research vial", "Rutherfordium is synthetic and research-only."),
    ("Db", "Dubnium", "research vial", "Dubnium is synthetic and research-only."),
    ("Sg", "Seaborgium", "research vial", "Seaborgium is synthetic and research-only."),
    ("Bh", "Bohrium", "research vial", "Bohrium is synthetic and research-only."),
    ("Hs", "Hassium", "research vial", "Hassium is synthetic and research-only."),
    ("Mt", "Meitnerium", "research vial", "Meitnerium is synthetic and research-only."),
    ("Ds", "Darmstadtium", "research vial", "Darmstadtium is synthetic and research-only."),
    ("Rg", "Roentgenium", "research vial", "Roentgenium is synthetic and research-only."),
    ("Cn", "Copernicium", "research vial", "Copernicium is synthetic and research-only."),
    ("Nh", "Nihonium", "research vial", "Nihonium is synthetic and research-only."),
    ("Fl", "Flerovium", "research vial", "Flerovium is synthetic and research-only."),
    ("Mc", "Moscovium", "research vial", "Moscovium is synthetic and research-only."),
    ("Lv", "Livermorium", "research vial", "Livermorium is synthetic and research-only."),
    ("Ts", "Tennessine", "research vial", "Tennessine is synthetic and research-only."),
    ("Og", "Oganesson", "research vial", "Oganesson is synthetic and research-only."),
]


COLORS = {
    "red": (0.95, 0.08, 0.06, 1), "orange": (1.0, 0.42, 0.05, 1), "yellow": (1.0, 0.82, 0.06, 1),
    "green": (0.15, 0.74, 0.25, 1), "blue": (0.08, 0.35, 0.95, 1), "cyan": (0.05, 0.75, 1.0, 1),
    "purple": (0.48, 0.16, 0.86, 1), "black": (0.015, 0.016, 0.018, 1), "white": (0.92, 0.94, 0.94, 1),
    "glass": (0.72, 0.88, 1.0, 1), "steel": (0.62, 0.64, 0.66, 1), "copper": (0.92, 0.43, 0.18, 1),
    "gold": (1.0, 0.67, 0.14, 1), "wood": (0.46, 0.25, 0.11, 1), "cream": (0.92, 0.86, 0.66, 1),
    "darkred": (0.36, 0.02, 0.015, 1), "medicine": (0.95, 0.42, 0.62, 1),
}


def clear_scene():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    for collection in (bpy.data.meshes, bpy.data.curves, bpy.data.materials):
        for item in list(collection):
            if item.users == 0:
                collection.remove(item)


def mat(name, color, metallic=0.0, roughness=0.4, alpha=1.0, emission=0.0):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        rgba = (color[0], color[1], color[2], alpha)
        bsdf.inputs["Base Color"].default_value = rgba
        bsdf.inputs["Alpha"].default_value = alpha
        bsdf.inputs["Metallic"].default_value = metallic
        bsdf.inputs["Roughness"].default_value = roughness
        bsdf.inputs["Emission Color"].default_value = rgba
        bsdf.inputs["Emission Strength"].default_value = emission
    if alpha < 1:
        m.blend_method = "BLEND"
        m.use_screen_refraction = True
    return m


def shade(obj):
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    bpy.ops.object.shade_smooth()
    obj.select_set(False)
    return obj


def cube(name, loc, scale, material):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    o = bpy.context.object
    o.name = name
    o.dimensions = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.data.materials.append(material)
    return o


def cyl(name, loc, radius, depth, material, vertices=64):
    bpy.ops.mesh.primitive_cylinder_add(vertices=vertices, radius=radius, depth=depth, location=loc)
    o = bpy.context.object
    o.name = name
    o.data.materials.append(material)
    return shade(o)


def sphere(name, loc, radius, material, segments=32):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segments, ring_count=max(8, segments // 2), radius=radius, location=loc)
    o = bpy.context.object
    o.name = name
    o.data.materials.append(material)
    return shade(o)


def torus(name, loc, major, minor, material):
    bpy.ops.mesh.primitive_torus_add(major_radius=major, minor_radius=minor, major_segments=96, minor_segments=12, location=loc)
    o = bpy.context.object
    o.name = name
    o.data.materials.append(material)
    return shade(o)


def bevel(obj, amount=0.08, segments=4):
    mod = obj.modifiers.new("rounded_edges", "BEVEL")
    mod.width = amount
    mod.segments = segments
    obj.modifiers.new("weighted_normals", "WEIGHTED_NORMAL")


def label(symbol, name, z, item, reason):
    base = mat("matte_display_base", (0.025, 0.026, 0.03, 1), roughness=0.75)
    cube("display_base", (0, 0, -0.11), (4.3, 2.6, 0.22), base)
    text_mat = mat("label_text", COLORS["white"], emission=0.35)
    bpy.ops.object.text_add(location=(-1.95, -1.15, 0.04), rotation=(math.radians(75), 0, 0))
    t = bpy.context.object
    t.name = "object_label"
    t.data.body = f"{z:03d} {symbol} {name}\\n{item}\\n{reason}"
    t.data.align_x = "LEFT"
    t.data.size = 0.15
    t.data.materials.append(text_mat)


def glass_capsule(name="glass_capsule", radius=0.52, height=1.8):
    glass = mat("transparent_glass", COLORS["glass"], roughness=0.03, alpha=0.24)
    cyl(name, (0, 0, height / 2), radius, height, glass, 96)
    sphere(f"{name}_top", (0, 0, height), radius, glass, 64)
    sphere(f"{name}_bottom", (0, 0, 0), radius, glass, 64)


def make_water_droplet():
    water = mat("water_blue", COLORS["cyan"], roughness=0.02, alpha=0.55)
    sphere("water_drop_body", (0, 0, 0.65), 0.55, water, 64)
    bpy.ops.mesh.primitive_cone_add(vertices=48, radius1=0.36, radius2=0.02, depth=0.8, location=(0, 0, 1.15))
    bpy.context.object.name = "water_drop_tip"
    bpy.context.object.data.materials.append(water)
    shade(bpy.context.object)


def make_balloon():
    rubber = mat("balloon_rubber", (0.95, 0.18, 0.42, 1), roughness=0.22)
    sphere("helium_balloon", (0, 0, 1.25), 0.72, rubber, 64)
    cyl("balloon_string", (0, 0, 0.55), 0.015, 1.1, mat("string", COLORS["white"]))


def make_battery(phone=False):
    body = mat("battery_body", (0.04, 0.05, 0.055, 1), roughness=0.45)
    accent = mat("battery_accent", COLORS["green"], emission=0.2)
    block = cube("battery_pack" if not phone else "phone_battery", (0, 0, 0.55), (1.7, 0.9, 0.45), body)
    bevel(block)
    cube("charge_bar", (0, -0.47, 0.58), (1.15, 0.035, 0.16), accent)
    cube("battery_terminal_positive", (0.55, 0.48, 0.65), (0.28, 0.08, 0.12), accent)
    cube("battery_terminal_negative", (-0.55, 0.48, 0.65), (0.28, 0.08, 0.12), accent)


def make_cup():
    glass = mat("borosilicate_glass", COLORS["glass"], roughness=0.02, alpha=0.32)
    cyl("clear_glass_cup", (0, 0, 0.72), 0.62, 1.25, glass, 96)
    torus("cup_rim", (0, 0, 1.35), 0.62, 0.025, glass)
    torus("cup_handle", (0.65, 0, 0.82), 0.26, 0.035, glass).rotation_euler.y = math.radians(90)


def make_pencil():
    wood = mat("pencil_wood", COLORS["wood"])
    graphite = mat("graphite_core", COLORS["black"], metallic=0.1)
    cyl("wood_pencil", (0, 0, 0.65), 0.22, 1.9, wood, 6).rotation_euler.y = math.radians(90)
    cyl("graphite_tip", (1.02, 0, 0.65), 0.08, 0.22, graphite, 32).rotation_euler.y = math.radians(90)


def make_sign():
    glow = mat("glowing_tube", COLORS["red"], alpha=0.8, emission=2.4)
    for i, x in enumerate([-0.65, 0, 0.65]):
        tube = cyl(f"neon_tube_{i}", (x, 0, 0.8), 0.035, 1.1, glow, 24)
        tube.rotation_euler.x = math.radians(90)
    frame = mat("sign_frame", COLORS["black"], metallic=0.3)
    bevel(cube("sign_backplate", (0, 0.05, 0.8), (1.8, 0.08, 1.05), frame), 0.04)


def make_salt_shaker():
    glass = mat("shaker_glass", COLORS["glass"], alpha=0.36, roughness=0.04)
    metal = mat("shaker_cap", COLORS["steel"], metallic=1)
    cyl("salt_shaker_glass", (0, 0, 0.55), 0.4, 0.9, glass, 64)
    cyl("metal_cap", (0, 0, 1.05), 0.42, 0.18, metal, 64)
    for x in [-0.14, 0, 0.14]:
        sphere("salt_hole", (x, 0, 1.16), 0.025, mat("dark_holes", COLORS["black"]), 12)
    for i in range(20):
        sphere(f"salt_grain_{i}", ((i % 5 - 2) * 0.08, (i // 5 - 2) * 0.06, 0.28 + (i % 3) * 0.04), 0.025, mat("salt_white", COLORS["white"]), 12)


def make_can():
    aluminum = mat("brushed_aluminium", COLORS["steel"], metallic=1, roughness=0.18)
    cyl("soda_can", (0, 0, 0.75), 0.48, 1.25, aluminum, 96)
    torus("can_top_rim", (0, 0, 1.38), 0.42, 0.025, aluminum)
    cube("pull_tab", (0.1, -0.05, 1.46), (0.45, 0.16, 0.03), aluminum)


def make_chip():
    board = mat("chip_board", (0.03, 0.32, 0.18, 1), roughness=0.5)
    metal = mat("contacts", COLORS["gold"], metallic=1, roughness=0.2)
    bevel(cube("computer_chip", (0, 0, 0.55), (1.4, 1.1, 0.16), board), 0.03)
    for i in range(8):
        cube(f"gold_contact_{i}", (-0.7 + i * 0.2, -0.62, 0.58), (0.07, 0.18, 0.025), metal)
        cube(f"gold_contact_back_{i}", (-0.7 + i * 0.2, 0.62, 0.58), (0.07, 0.18, 0.025), metal)
    bevel(cube("silicon_die", (0, 0, 0.66), (0.65, 0.48, 0.06), mat("silicon_die_dark", (0.08, 0.09, 0.13, 1), metallic=0.3)), 0.02)


def make_matchbox():
    box = mat("matchbox_card", COLORS["cream"])
    red = mat("match_heads", COLORS["red"])
    bevel(cube("matchbox", (0, 0, 0.45), (1.5, 0.75, 0.22), box), 0.03)
    for i in range(5):
        cyl(f"match_stick_{i}", (-0.55 + i * 0.27, 0.05, 0.72), 0.025, 0.9, mat("match_wood", COLORS["wood"]), 12).rotation_euler.y = math.radians(90)
        sphere(f"match_head_{i}", (-0.1 + i * 0.27, 0.05, 0.72), 0.07, red, 16)


def make_banana():
    yellow = mat("banana_yellow", COLORS["yellow"], roughness=0.55)
    for i in range(8):
        angle = -0.55 + i * 0.16
        sphere(f"banana_segment_{i}", (math.sin(angle) * 0.85, 0, 0.72 + math.cos(angle) * 0.25), 0.17, yellow, 24)


def make_carton(label_text="milk"):
    carton = mat("carton", COLORS["white"])
    accent = mat("carton_accent", COLORS["blue"], emission=0.1)
    bevel(cube(f"{label_text}_carton", (0, 0, 0.65), (0.85, 0.55, 1.1), carton), 0.035)
    bpy.ops.mesh.primitive_cone_add(vertices=4, radius1=0.55, radius2=0.18, depth=0.45, location=(0, 0, 1.38), rotation=(0, 0, math.radians(45)))
    bpy.context.object.name = "folded_carton_top"
    bpy.context.object.data.materials.append(carton)
    cube("carton_color_panel", (0, -0.285, 0.65), (0.62, 0.025, 0.55), accent)


def make_wire():
    copper = mat("copper_wire", COLORS["copper"], metallic=1, roughness=0.19)
    rubber = mat("wire_insulation", COLORS["blue"], roughness=0.48)
    torus("coiled_copper_wire", (0, 0, 0.62), 0.58, 0.035, copper)
    cyl("blue_insulated_wire", (0, 0, 0.95), 0.07, 1.4, rubber, 32).rotation_euler.y = math.radians(90)


def make_ring(gold=False, platinum=False):
    material = mat("ring_material", COLORS["gold"] if gold else (0.78, 0.78, 0.72, 1), metallic=1, roughness=0.14)
    r = torus("jewelry_ring", (0, 0, 0.75), 0.46, 0.075, material)
    r.rotation_euler.x = math.radians(90)


def make_thermometer():
    glass_capsule("thermometer_glass", 0.16, 1.75)
    mercury = mat("silver_mercury", COLORS["steel"], metallic=1, roughness=0.04)
    cyl("mercury_column", (0, 0, 0.7), 0.045, 1.05, mercury, 32)
    sphere("mercury_bulb", (0, 0, 0.12), 0.17, mercury, 32)


def make_smoke_detector():
    plastic = mat("white_plastic", COLORS["white"], roughness=0.55)
    cyl("smoke_detector_body", (0, 0, 0.55), 0.72, 0.28, plastic, 96)
    for i in range(12):
        angle = i * math.tau / 12
        cube(f"air_slot_{i}", (math.cos(angle) * 0.48, math.sin(angle) * 0.48, 0.72), (0.18, 0.035, 0.035), mat("slot_dark", COLORS["black"]))


def make_vial(name="research_vial", glow=False):
    glass_capsule(name, 0.44, 1.55)
    sample = mat("sealed_sample", COLORS["green"] if glow else COLORS["steel"], metallic=0.4, roughness=0.25, emission=0.4 if glow else 0.05)
    cyl("sample_pellet", (0, 0, 0.3), 0.25, 0.15, sample, 48)
    for i in range(4):
        sphere(f"sample_fragment_{i}", ((i - 1.5) * 0.1, math.sin(i) * 0.08, 0.48 + i * 0.035), 0.055, sample, 16)


def make_generic(object_name, symbol):
    lower = object_name.lower()
    if "water" in lower:
        make_water_droplet()
    elif "balloon" in lower:
        make_balloon()
    elif "battery" in lower:
        make_battery("phone" in lower)
    elif "speaker" in lower:
        cyl("speaker_body", (0, 0, 0.55), 0.75, 0.22, mat("speaker_black", COLORS["black"]), 96)
        bpy.context.object.rotation_euler.x = math.radians(90)
        bpy.ops.mesh.primitive_cone_add(vertices=64, radius1=0.65, radius2=0.18, depth=0.5, location=(0, -0.12, 0.55), rotation=(math.radians(90), 0, 0))
        bpy.context.object.name = "speaker_cone"
        bpy.context.object.data.materials.append(mat("beryllium_cone", COLORS["steel"], metallic=1, roughness=0.17))
    elif "glass cup" in lower:
        make_cup()
    elif "pencil" in lower:
        make_pencil()
    elif "snack bag" in lower:
        bag = cube("puffy_snack_bag", (0, 0, 0.65), (1.25, 0.28, 1.0), mat("snack_bag_foil", COLORS["orange"], metallic=0.4))
        bevel(bag, 0.16, 8)
    elif "mask" in lower:
        cyl("oxygen_mask_cup", (0, 0, 0.72), 0.48, 0.32, mat("clear_mask", COLORS["glass"], alpha=0.35), 64).rotation_euler.x = math.radians(90)
        cyl("oxygen_tube", (0.7, 0, 0.52), 0.055, 1.3, mat("green_tube", COLORS["green"]), 32).rotation_euler.y = math.radians(90)
    elif "toothpaste" in lower:
        cyl("toothpaste_tube", (0, 0, 0.62), 0.22, 1.55, mat("toothpaste_tube", COLORS["white"]), 48).rotation_euler.y = math.radians(90)
        cube("blue_stripe", (0, -0.21, 0.62), (1.0, 0.02, 0.08), mat("toothpaste_blue", COLORS["blue"]))
    elif "sign" in lower:
        make_sign()
    elif "salt" in lower:
        make_salt_shaker()
    elif "fire starter" in lower or "lighter flint" in lower:
        cyl("spark_rod", (0, 0, 0.62), 0.08, 1.25, mat("spark_metal", COLORS["steel"], metallic=1), 32).rotation_euler.y = math.radians(90)
        for i in range(8):
            cyl(f"spark_{i}", (0.55 + math.cos(i) * 0.15, math.sin(i) * 0.12, 0.65 + math.sin(i * 2) * 0.12), 0.01, 0.35, mat("spark_glow", COLORS["yellow"], emission=1.5), 8).rotation_euler.z = i
    elif "can" in lower:
        make_can()
    elif "chip" in lower or "touchscreen" in lower or "display" in lower or "screen" in lower or "pixel" in lower:
        make_chip()
    elif "match" in lower:
        make_matchbox()
    elif "fertilizer" in lower:
        make_carton("fertilizer")
        sphere("sulfur_granules", (0.7, 0, 0.35), 0.16, mat("yellow_granules", COLORS["yellow"]), 24)
    elif "pool" in lower:
        cyl("pool_tablet", (0, 0, 0.55), 0.52, 0.18, mat("chlorine_tablet", COLORS["white"]), 64)
        sphere("chlorine_glow", (0, 0, 0.77), 0.18, mat("chlorine_green", COLORS["green"], alpha=0.45, emission=0.7), 32)
    elif "bulb" in lower or "flash" in lower:
        sphere("glass_bulb", (0, 0, 0.85), 0.55, mat("bulb_glass", COLORS["glass"], alpha=0.28), 64)
        cyl("filament", (0, 0, 0.85), 0.025, 0.8, mat("filament_glow", COLORS["yellow"], emission=1.2), 16).rotation_euler.y = math.radians(90)
        cyl("metal_screw_base", (0, 0, 0.24), 0.27, 0.32, mat("screw_metal", COLORS["steel"], metallic=1), 64)
    elif "banana" in lower:
        make_banana()
    elif "milk" in lower:
        make_carton("milk")
    elif "bike" in lower or "frame" in lower:
        torus("bike_wheel_front", (-0.55, 0, 0.55), 0.32, 0.025, mat("bike_metal", COLORS["steel"], metallic=1))
        torus("bike_wheel_back", (0.55, 0, 0.55), 0.32, 0.025, mat("bike_metal", COLORS["steel"], metallic=1))
        cyl("bike_top_tube", (0, 0, 0.86), 0.025, 1.2, mat("bike_frame", COLORS["steel"], metallic=1), 16).rotation_euler.y = math.radians(90)
    elif "frame" in lower:
        torus("eyeglass_left", (-0.33, 0, 0.75), 0.28, 0.025, mat("frame_metal", COLORS["steel"], metallic=1))
        torus("eyeglass_right", (0.33, 0, 0.75), 0.28, 0.025, mat("frame_metal", COLORS["steel"], metallic=1))
    elif "wrench" in lower or "drill" in lower:
        cyl("tool_handle", (0, 0, 0.55), 0.08, 1.45, mat("tool_steel", COLORS["steel"], metallic=1), 32).rotation_euler.y = math.radians(90)
        torus("tool_head", (0.78, 0, 0.55), 0.19, 0.045, mat("tool_steel", COLORS["steel"], metallic=1))
    elif "faucet" in lower:
        cyl("chrome_faucet_base", (0, 0, 0.5), 0.16, 0.55, mat("chrome", COLORS["steel"], metallic=1, roughness=0.09), 48)
        cyl("chrome_spout", (0.38, 0, 0.88), 0.08, 0.75, mat("chrome", COLORS["steel"], metallic=1, roughness=0.09), 48).rotation_euler.y = math.radians(90)
    elif "glass bead" in lower or "green glass" in lower:
        sphere("colored_glass_bead", (0, 0, 0.75), 0.55, mat("colored_glass", COLORS["blue"] if "blue" in lower else COLORS["green"], alpha=0.5, emission=0.15), 64)
    elif "wire" in lower:
        make_wire()
    elif "nail" in lower:
        cyl("galvanized_nail", (0, 0, 0.55), 0.055, 1.5, mat("zinc_coated_steel", COLORS["steel"], metallic=1), 32).rotation_euler.y = math.radians(90)
        sphere("nail_head", (-0.78, 0, 0.55), 0.14, mat("zinc_coated_steel", COLORS["steel"], metallic=1), 24)
    elif "led" in lower:
        sphere("led_lens", (0, 0, 0.75), 0.38, mat("led_lens", COLORS["green"], alpha=0.42, emission=0.5), 48)
        cyl("led_leg_a", (-0.12, 0, 0.25), 0.02, 0.5, mat("led_leads", COLORS["steel"], metallic=1), 16)
        cyl("led_leg_b", (0.12, 0, 0.25), 0.02, 0.5, mat("led_leads", COLORS["steel"], metallic=1), 16)
    elif "lens" in lower:
        sphere("camera_lens_glass", (0, 0, 0.78), 0.48, mat("lens_glass", COLORS["glass"], alpha=0.38), 64)
        cyl("lens_barrel", (0, 0, 0.62), 0.58, 0.36, mat("lens_black_ring", COLORS["black"], metallic=0.4), 64)
    elif "wood" in lower:
        block = cube("treated_wood_sample", (0, 0, 0.55), (1.5, 0.65, 0.35), mat("treated_wood", COLORS["wood"]))
        bevel(block, 0.04)
    elif "solar" in lower:
        panel = cube("solar_panel", (0, 0, 0.55), (1.6, 1.0, 0.08), mat("solar_blue", (0.02, 0.12, 0.32, 1), metallic=0.2))
        bevel(panel, 0.03)
        for x in [-0.5, 0, 0.5]:
            cube("solar_grid_line", (x, -0.01, 0.61), (0.025, 1.02, 0.02), mat("grid_silver", COLORS["steel"], metallic=1))
    elif "film" in lower:
        cyl("photo_film_roll", (0, 0, 0.55), 0.34, 0.7, mat("film_canister", COLORS["black"]), 64).rotation_euler.y = math.radians(90)
        strip = cube("film_strip", (0.65, 0, 0.55), (0.85, 0.34, 0.025), mat("transparent_film", (0.08, 0.04, 0.03, 1), alpha=0.55))
        bevel(strip, 0.02)
    elif "clock" in lower:
        cyl("clock_face", (0, 0, 0.65), 0.55, 0.08, mat("clock_face_white", COLORS["white"]), 64).rotation_euler.x = math.radians(90)
        cyl("clock_hand", (0, -0.045, 0.67), 0.015, 0.55, mat("clock_hand_glow", COLORS["green"], emission=0.8), 12).rotation_euler.x = math.radians(90)
    elif "firework" in lower:
        cyl("firework_rocket", (0, 0, 0.55), 0.14, 0.8, mat("rocket_red", COLORS["red"]), 32)
        for i in range(10):
            cyl(f"red_spark_{i}", (math.cos(i) * 0.45, math.sin(i) * 0.32, 1.15 + math.sin(i * 2) * 0.15), 0.012, 0.32, mat("red_spark_glow", COLORS["red"], emission=1.2), 8).rotation_euler.z = i
    elif "knife" in lower:
        blade = cube("ceramic_knife_blade", (0.25, 0, 0.62), (1.2, 0.12, 0.22), mat("white_ceramic", COLORS["white"], roughness=0.22))
        bevel(blade, 0.04)
        cube("knife_handle", (-0.55, 0, 0.58), (0.55, 0.22, 0.24), mat("knife_handle_black", COLORS["black"]))
    elif "magnet" in lower:
        red = mat("magnet_red", COLORS["red"])
        blue = mat("magnet_blue", COLORS["blue"])
        cube("magnet_north", (-0.25, 0, 0.65), (0.5, 0.32, 0.7), red)
        cube("magnet_south", (0.25, 0, 0.65), (0.5, 0.32, 0.7), blue)
    elif "converter" in lower:
        cyl("catalytic_converter_body", (0, 0, 0.65), 0.38, 1.5, mat("converter_metal", COLORS["steel"], metallic=1), 64).rotation_euler.y = math.radians(90)
        cyl("pipe_inlet", (-0.9, 0, 0.65), 0.12, 0.5, mat("pipe_metal", COLORS["steel"], metallic=1), 32).rotation_euler.y = math.radians(90)
    elif "spoon" in lower:
        sphere("silver_spoon_bowl", (0.45, 0, 0.62), 0.28, mat("silver", COLORS["steel"], metallic=1), 48)
        cyl("spoon_handle", (-0.35, 0, 0.55), 0.045, 1.1, mat("silver", COLORS["steel"], metallic=1), 24).rotation_euler.y = math.radians(90)
    elif "plastic" in lower:
        cube("flame_retardant_plastic_block", (0, 0, 0.58), (1.25, 0.75, 0.42), mat("plastic_orange", COLORS["orange"]))
    elif "contrast" in lower or "medicine" in lower or "pepto" in lower:
        cyl("medicine_bottle", (0, 0, 0.65), 0.35, 0.9, mat("medicine_bottle", COLORS["medicine"], alpha=0.75), 64)
        cyl("bottle_cap", (0, 0, 1.16), 0.36, 0.18, mat("cap_white", COLORS["white"]), 64)
    elif "capacitor" in lower:
        cyl("tiny_capacitor", (0, 0, 0.65), 0.34, 0.55, mat("capacitor_body", COLORS["orange"]), 64)
        cyl("capacitor_lead_a", (-0.15, 0, 0.25), 0.018, 0.5, mat("lead_wire", COLORS["steel"], metallic=1), 16)
        cyl("capacitor_lead_b", (0.15, 0, 0.25), 0.018, 0.5, mat("lead_wire", COLORS["steel"], metallic=1), 16)
    elif "filament" in lower:
        make_generic("light bulb", symbol)
    elif "turbine" in lower:
        cyl("turbine_hub", (0, 0, 0.65), 0.2, 0.25, mat("superalloy", COLORS["steel"], metallic=1), 48).rotation_euler.y = math.radians(90)
        for i in range(8):
            blade = cube(f"turbine_blade_{i}", (math.cos(i * math.tau / 8) * 0.42, math.sin(i * math.tau / 8) * 0.42, 0.65), (0.42, 0.08, 0.035), mat("superalloy", COLORS["steel"], metallic=1))
            blade.rotation_euler.z = i * math.tau / 8
    elif "pen" in lower:
        cyl("fountain_pen", (0, 0, 0.62), 0.09, 1.45, mat("pen_body", COLORS["black"], metallic=0.3), 32).rotation_euler.y = math.radians(90)
        bpy.ops.mesh.primitive_cone_add(vertices=32, radius1=0.16, radius2=0.03, depth=0.36, location=(0.82, 0, 0.62), rotation=(0, math.radians(90), 0))
        bpy.context.object.name = "hard_pen_tip"
        bpy.context.object.data.materials.append(mat("pen_tip_metal", COLORS["steel"], metallic=1))
    elif "spark plug" in lower:
        cyl("spark_plug_ceramic", (0, 0, 0.65), 0.18, 1.0, mat("ceramic_white", COLORS["white"]), 48)
        cyl("spark_plug_tip", (0, 0, 0.08), 0.11, 0.28, mat("iridium_tip", COLORS["steel"], metallic=1), 32)
    elif "ring" in lower:
        make_ring("gold" in lower, "platinum" in lower)
    elif "thermometer" in lower:
        make_thermometer()
    elif "smoke detector" in lower:
        make_smoke_detector()
    elif "detector" in lower:
        if "radon" in lower:
            cube("home_radon_detector", (0, 0, 0.55), (1.1, 0.75, 0.28), mat("detector_plastic", COLORS["white"]))
        else:
            make_chip()
    elif "lantern" in lower:
        glass_capsule("lantern_glass", 0.45, 1.25)
        cyl("lantern_mantle", (0, 0, 0.75), 0.22, 0.55, mat("mantle_glow", COLORS["yellow"], alpha=0.55, emission=1.1), 48)
    elif "tile" in lower:
        tile = cube("colored_ceramic_tile", (0, 0, 0.52), (1.25, 0.9, 0.12), mat("uranium_glaze_green", COLORS["green"], emission=0.1))
        bevel(tile, 0.04)
    elif "space battery" in lower:
        cyl("space_rtg_body", (0, 0, 0.65), 0.33, 1.2, mat("rtg_metal", COLORS["steel"], metallic=1), 64).rotation_euler.y = math.radians(90)
        for i in range(8):
            cyl(f"rtg_fin_{i}", (0, math.cos(i) * 0.32, 0.65 + math.sin(i) * 0.32), 0.015, 1.2, mat("rtg_fin_metal", COLORS["steel"], metallic=1), 8).rotation_euler.y = math.radians(90)
    elif "brush" in lower:
        cyl("anti_static_brush_handle", (0, 0, 0.6), 0.08, 1.0, mat("brush_handle", COLORS["wood"]), 24).rotation_euler.y = math.radians(90)
        for i in range(12):
            cyl(f"brush_bristle_{i}", (0.52, (i - 6) * 0.025, 0.5 + (i % 3) * 0.05), 0.006, 0.35, mat("brush_bristle", COLORS["black"]), 8).rotation_euler.x = math.radians(30)
    elif "neutron source" in lower:
        make_vial("neutron_source_case", True)
    elif "scanner" in lower or "mri" in lower or "laser" in lower or "fiber" in lower or "x-ray" in lower:
        make_vial("technical_device_core", True)
    else:
        make_vial("research_vial", True)


def setup_camera():
    bpy.ops.object.light_add(type="AREA", location=(0, -4.5, 5.0))
    bpy.context.object.name = "large_softbox"
    bpy.context.object.data.energy = 520
    bpy.context.object.data.size = 4.5
    bpy.ops.object.light_add(type="POINT", location=(-2.8, 2.2, 2.8))
    bpy.context.object.name = "rim_light"
    bpy.context.object.data.energy = 95
    bpy.ops.object.camera_add(location=(0, -5.3, 2.75), rotation=(math.radians(63), 0, 0))
    bpy.context.scene.camera = bpy.context.object
    bpy.context.scene.render.engine = "CYCLES"
    bpy.context.scene.cycles.samples = 64
    bpy.context.scene.view_settings.view_transform = "Filmic"
    bpy.context.scene.world.color = (0.012, 0.013, 0.017)


def build(symbol, name, z, item, reason):
    clear_scene()
    make_generic(item, symbol)
    label(symbol, name, z, item, reason)
    setup_camera()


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

    for z, (symbol, name, item, reason) in enumerate(ELEMENT_ITEMS, start=1):
        if wanted and symbol.lower() not in wanted and name.lower() not in wanted:
            continue
        build(symbol, name, z, item, reason)
        file_name = f"{z:03d}_{symbol}_{name.replace(' ', '_')}_everyday_item.blend"
        bpy.ops.wm.save_as_mainfile(filepath=str(output_dir / file_name))
        rows.append({"atomic_number": z, "symbol": symbol, "name": name, "item": item, "reason": reason, "file": file_name})

    with (output_dir / "manifest.csv").open("w", newline="", encoding="utf-8") as handle:
        writer = csv.DictWriter(handle, fieldnames=["atomic_number", "symbol", "name", "item", "reason", "file"])
        writer.writeheader()
        writer.writerows(rows)


if __name__ == "__main__":
    main()
