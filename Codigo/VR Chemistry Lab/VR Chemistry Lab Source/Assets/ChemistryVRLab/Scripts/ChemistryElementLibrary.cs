using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChemistryVRLab
{
    public static class ChemistryElementLibrary
    {
        static readonly ChemistryElementRecord[] Records = BuildRecords();

        public static IReadOnlyList<ChemistryElementRecord> All => Records;

        public static ChemistryElementRecord FirstInCategory(ElementCategory category)
        {
            foreach (var record in Records)
            {
                if (record.Category == category)
                    return record;
            }

            return Records[0];
        }

        public static string GetCategoryLabel(ElementCategory category)
        {
            return category switch
            {
                ElementCategory.ReactiveNonmetal => "Reactive Nonmetals",
                ElementCategory.NobleGas => "Noble Gases",
                ElementCategory.AlkaliMetal => "Alkali Metals",
                ElementCategory.AlkalineEarthMetal => "Alkaline Earth",
                ElementCategory.Metalloid => "Metalloids",
                ElementCategory.Halogen => "Halogens",
                ElementCategory.TransitionMetal => "Transition Metals",
                ElementCategory.PostTransitionMetal => "Post-Transition",
                ElementCategory.Lanthanide => "Lanthanides",
                ElementCategory.Actinide => "Actinides",
                ElementCategory.Unknown => "Unknown",
                _ => category.ToString()
            };
        }

        public static Color GetCategoryColor(ElementCategory category)
        {
            return category switch
            {
                ElementCategory.AlkaliMetal => new Color(0.78f, 0.12f, 0.16f),
                ElementCategory.AlkalineEarthMetal => new Color(0.93f, 0.58f, 0.16f),
                ElementCategory.TransitionMetal => new Color(0.48f, 0.68f, 0.9f),
                ElementCategory.PostTransitionMetal => new Color(0.62f, 0.47f, 0.72f),
                ElementCategory.Metalloid => new Color(0.95f, 0.8f, 0.16f),
                ElementCategory.Halogen => new Color(0.62f, 0.78f, 0.46f),
                ElementCategory.ReactiveNonmetal => new Color(0.62f, 0.78f, 0.46f),
                ElementCategory.NobleGas => new Color(0.88f, 0.55f, 0.7f),
                ElementCategory.Lanthanide => new Color(0.2f, 0.56f, 0.82f),
                ElementCategory.Actinide => new Color(0.48f, 0.72f, 0.62f),
                ElementCategory.Unknown => new Color(0.68f, 0.68f, 0.68f),
                _ => Color.white
            };
        }

        static ChemistryElementRecord[] BuildRecords()
        {
            var rows = ElementCsv.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            var records = new ChemistryElementRecord[rows.Length];

            for (var i = 0; i < rows.Length; i++)
            {
                var parts = rows[i].Split(',');
                var atomicNumber = int.Parse(parts[0]);
                var symbol = parts[1];
                var name = parts[2];
                var category = GetCategory(atomicNumber);
                var tablePosition = GetTablePosition(atomicNumber);
                var period = tablePosition.period;
                var group = tablePosition.group;
                if (atomicNumber >= 57 && atomicNumber <= 71)
                {
                    period = 6;
                    group = 3;
                }
                else if (atomicNumber >= 89 && atomicNumber <= 103)
                {
                    period = 7;
                    group = 3;
                }

                var everydayUse = GetEverydayUse(symbol, name);
                records[i] = new ChemistryElementRecord
                {
                    Name = name,
                    Symbol = symbol,
                    AtomicNumber = atomicNumber,
                    AtomicMass = "See table",
                    Group = group,
                    Period = period,
                    Category = category,
                    AccentColor = GetCategoryColor(category),
                    ElectronConfiguration = $"Shells: {parts[3].Replace("-", ", ")}",
                    PureFormLabel = $"{name} sample",
                    RealWorldItemLabel = everydayUse.item,
                    Summary = everydayUse.note
                };
            }

            return records;
        }

        static (string item, string note) GetEverydayUse(string symbol, string name)
        {
            foreach (var row in EverydayItemCsv.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = row.Split('|');
                if (parts.Length == 3 && parts[0] == symbol)
                    return (parts[1], parts[2]);
            }

            return ($"{name} everyday item", $"{name} is shown with a real-world item model.");
        }

        static ElementCategory GetCategory(int atomicNumber)
        {
            if (atomicNumber == 1 || atomicNumber == 6 || atomicNumber == 7 || atomicNumber == 8 || atomicNumber == 15 || atomicNumber == 16 || atomicNumber == 34)
                return ElementCategory.ReactiveNonmetal;
            if (atomicNumber == 2 || atomicNumber == 10 || atomicNumber == 18 || atomicNumber == 36 || atomicNumber == 54 || atomicNumber == 86)
                return ElementCategory.NobleGas;
            if (atomicNumber == 3 || atomicNumber == 11 || atomicNumber == 19 || atomicNumber == 37 || atomicNumber == 55 || atomicNumber == 87)
                return ElementCategory.AlkaliMetal;
            if (atomicNumber == 4 || atomicNumber == 12 || atomicNumber == 20 || atomicNumber == 38 || atomicNumber == 56 || atomicNumber == 88)
                return ElementCategory.AlkalineEarthMetal;
            if (atomicNumber == 5 || atomicNumber == 14 || atomicNumber == 32 || atomicNumber == 33 || atomicNumber == 51 || atomicNumber == 52 || atomicNumber == 85)
                return ElementCategory.Metalloid;
            if (atomicNumber == 9 || atomicNumber == 17 || atomicNumber == 35 || atomicNumber == 53)
                return ElementCategory.Halogen;
            if ((atomicNumber >= 21 && atomicNumber <= 30) || (atomicNumber >= 39 && atomicNumber <= 48) || (atomicNumber >= 72 && atomicNumber <= 80) || (atomicNumber >= 104 && atomicNumber <= 112))
                return ElementCategory.TransitionMetal;
            if (atomicNumber >= 57 && atomicNumber <= 71)
                return ElementCategory.Lanthanide;
            if (atomicNumber >= 89 && atomicNumber <= 103)
                return ElementCategory.Actinide;
            if (atomicNumber >= 113 && atomicNumber <= 118)
                return ElementCategory.Unknown;

            return ElementCategory.PostTransitionMetal;
        }

        public static (int period, int group) GetTablePosition(int atomicNumber)
        {
            foreach (var row in PositionCsv.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = row.Split(',');
                if (int.Parse(parts[0]) == atomicNumber)
                    return (int.Parse(parts[1]), int.Parse(parts[2]));
            }

            return (0, 0);
        }

        const string EverydayItemCsv = @"H|water droplet|Hydrogen is part of water.
He|party balloon|Helium fills floating balloons.
Li|phone battery|Lithium-ion batteries power phones.
Be|speaker cone|Beryllium is used in premium speaker tweeters.
B|borosilicate glass cup|Boron is used in heat-resistant glass.
C|pencil graphite|Graphite pencil cores are carbon.
N|snack bag|Nitrogen keeps packaged food fresh.
O|breathing mask|Oxygen is used for breathing support.
F|toothpaste tube|Fluoride compounds help protect teeth.
Ne|neon sign|Neon glows in illuminated signs.
Na|salt shaker|Table salt contains sodium.
Mg|fire starter|Magnesium burns brightly in fire starters.
Al|soda can|Aluminium is used for beverage cans.
Si|computer chip|Silicon is the base of microchips.
P|matchbox|Phosphorus compounds are used in matches.
S|garden fertilizer bag|Sulfur is a plant nutrient and soil additive.
Cl|pool tablet|Chlorine disinfects pools.
Ar|light bulb|Argon fills many light bulbs.
K|banana|Bananas are known for potassium content.
Ca|milk carton|Milk is associated with calcium.
Sc|bike frame|Scandium alloys appear in lightweight sports gear.
Ti|eyeglass frame|Titanium is used in strong light frames.
V|wrench|Vanadium strengthens tool steel.
Cr|chrome faucet|Chromium gives chrome plating its shine.
Mn|alkaline battery|Manganese dioxide is used in alkaline batteries.
Fe|iron skillet|Cast iron cookware is mostly iron.
Co|blue glass bead|Cobalt compounds make vivid blue glass.
Ni|rechargeable battery|Nickel appears in rechargeable batteries.
Cu|copper wire|Copper wiring is common in electronics.
Zn|galvanized nail|Zinc coats galvanized steel.
Ga|LED chip|Gallium compounds are used in LEDs.
Ge|camera lens|Germanium is used in infrared optics.
As|sealed wood sample|Arsenic compounds were used in treated wood.
Se|solar cell|Selenium appears in some photovoltaic materials.
Br|photo film roll|Silver bromide is used in photographic film.
Kr|flashlight bulb|Krypton can fill high-performance bulbs.
Rb|atomic clock|Rubidium vapor is used in compact atomic clocks.
Sr|red firework|Strontium salts make red fireworks.
Y|red screen pixel|Yttrium compounds help make red phosphors.
Zr|ceramic knife|Zirconia ceramics are used in knives.
Nb|superconducting magnet|Niobium alloys are used in superconducting magnets.
Mo|drill bit|Molybdenum strengthens high-speed steel.
Tc|medical scan vial|Technetium-99m is used in medical imaging.
Ru|hard drive disk|Ruthenium is used in data storage layers.
Rh|car catalytic converter|Rhodium is used in catalytic converters.
Pd|car catalytic converter|Palladium is used in catalytic converters.
Ag|silver spoon|Silver is used in tableware and jewelry.
Cd|old rechargeable battery|Cadmium was used in NiCd batteries.
In|touchscreen glass|Indium tin oxide coats touchscreens.
Sn|tin can|Tin plating protects cans.
Sb|flame retardant plastic|Antimony compounds are used in flame retardants.
Te|solar panel|Cadmium telluride is used in solar panels.
I|iodized salt|Iodine is added to table salt.
Xe|camera flash|Xenon tubes produce bright flashes.
Cs|atomic clock|Cesium defines atomic time standards.
Ba|x-ray contrast cup|Barium sulfate is used for medical contrast imaging.
La|camera lens|Lanthanum glass is used in optical lenses.
Ce|lighter flint|Cerium-rich mischmetal sparks in lighter flints.
Pr|green glass|Praseodymium colors glass and ceramics.
Nd|strong magnet|Neodymium magnets are common powerful magnets.
Pm|glow gauge|Promethium has been used in luminous gauges.
Sm|small magnet|Samarium-cobalt magnets are heat resistant.
Eu|red display pixel|Europium phosphors make red display colors.
Gd|MRI contrast vial|Gadolinium compounds are used in MRI contrast agents.
Tb|green display pixel|Terbium phosphors make green display colors.
Dy|hard drive magnet|Dysprosium improves high-temperature magnets.
Ho|laser tool|Holmium lasers are used in medical tools.
Er|fiber optic amplifier|Erbium-doped fibers amplify optical signals.
Tm|portable x-ray source|Thulium can be used in compact radiation sources.
Yb|fiber laser|Ytterbium is used in fiber lasers.
Lu|PET scanner crystal|Lutetium compounds are used in detector crystals.
Hf|computer chip gate|Hafnium oxide appears in modern chips.
Ta|tiny capacitor|Tantalum capacitors are used in electronics.
W|light bulb filament|Tungsten makes durable filaments.
Re|jet turbine blade|Rhenium improves superalloys.
Os|fountain pen tip|Osmium alloys were used for hard pen tips.
Ir|spark plug|Iridium makes durable spark plug tips.
Pt|platinum ring|Platinum is used in jewelry.
Au|gold ring|Gold is used in jewelry.
Hg|thermometer|Mercury was used in thermometers.
Tl|infrared detector|Thallium compounds are used in specialized detectors.
Pb|car battery|Lead-acid batteries are common in cars.
Bi|pepto bottle|Bismuth compounds are used in stomach medicine.
Po|anti-static brush|Polonium was used in anti-static devices.
At|research vial|Astatine is mainly a research isotope.
Rn|home radon detector|Radon is detected in homes for safety.
Fr|research vial|Francium has no ordinary use; it is represented as a research sample.
Ra|vintage clock dial|Radium paint was used on old luminous dials.
Ac|research vial|Actinium is used in research and targeted therapies.
Th|gas lantern mantle|Thorium was used in lantern mantles.
Pa|research vial|Protactinium is mostly a research element.
U|ceramic glaze tile|Uranium compounds were used in colored glass and glazes.
Np|research vial|Neptunium is mostly a research material.
Pu|space battery|Plutonium-238 powers some space probes.
Am|smoke detector|Americium-241 is used in ionization smoke detectors.
Cm|research vial|Curium is used in research and alpha sources.
Bk|research vial|Berkelium is a laboratory research element.
Cf|neutron source case|Californium is used in neutron sources.
Es|research vial|Einsteinium is a laboratory research element.
Fm|research vial|Fermium is a laboratory research element.
Md|research vial|Mendelevium is a laboratory research element.
No|research vial|Nobelium is a laboratory research element.
Lr|research vial|Lawrencium is a laboratory research element.
Rf|research vial|Rutherfordium is synthetic and research-only.
Db|research vial|Dubnium is synthetic and research-only.
Sg|research vial|Seaborgium is synthetic and research-only.
Bh|research vial|Bohrium is synthetic and research-only.
Hs|research vial|Hassium is synthetic and research-only.
Mt|research vial|Meitnerium is synthetic and research-only.
Ds|research vial|Darmstadtium is synthetic and research-only.
Rg|research vial|Roentgenium is synthetic and research-only.
Cn|research vial|Copernicium is synthetic and research-only.
Nh|research vial|Nihonium is synthetic and research-only.
Fl|research vial|Flerovium is synthetic and research-only.
Mc|research vial|Moscovium is synthetic and research-only.
Lv|research vial|Livermorium is synthetic and research-only.
Ts|research vial|Tennessine is synthetic and research-only.
Og|research vial|Oganesson is synthetic and research-only.";

        const string ElementCsv = @"1,H,Hydrogen,1
2,He,Helium,2
3,Li,Lithium,2-1
4,Be,Beryllium,2-2
5,B,Boron,2-3
6,C,Carbon,2-4
7,N,Nitrogen,2-5
8,O,Oxygen,2-6
9,F,Fluorine,2-7
10,Ne,Neon,2-8
11,Na,Sodium,2-8-1
12,Mg,Magnesium,2-8-2
13,Al,Aluminium,2-8-3
14,Si,Silicon,2-8-4
15,P,Phosphorus,2-8-5
16,S,Sulfur,2-8-6
17,Cl,Chlorine,2-8-7
18,Ar,Argon,2-8-8
19,K,Potassium,2-8-8-1
20,Ca,Calcium,2-8-8-2
21,Sc,Scandium,2-8-9-2
22,Ti,Titanium,2-8-10-2
23,V,Vanadium,2-8-11-2
24,Cr,Chromium,2-8-13-1
25,Mn,Manganese,2-8-13-2
26,Fe,Iron,2-8-14-2
27,Co,Cobalt,2-8-15-2
28,Ni,Nickel,2-8-16-2
29,Cu,Copper,2-8-18-1
30,Zn,Zinc,2-8-18-2
31,Ga,Gallium,2-8-18-3
32,Ge,Germanium,2-8-18-4
33,As,Arsenic,2-8-18-5
34,Se,Selenium,2-8-18-6
35,Br,Bromine,2-8-18-7
36,Kr,Krypton,2-8-18-8
37,Rb,Rubidium,2-8-18-8-1
38,Sr,Strontium,2-8-18-8-2
39,Y,Yttrium,2-8-18-9-2
40,Zr,Zirconium,2-8-18-10-2
41,Nb,Niobium,2-8-18-12-1
42,Mo,Molybdenum,2-8-18-13-1
43,Tc,Technetium,2-8-18-13-2
44,Ru,Ruthenium,2-8-18-15-1
45,Rh,Rhodium,2-8-18-16-1
46,Pd,Palladium,2-8-18-18
47,Ag,Silver,2-8-18-18-1
48,Cd,Cadmium,2-8-18-18-2
49,In,Indium,2-8-18-18-3
50,Sn,Tin,2-8-18-18-4
51,Sb,Antimony,2-8-18-18-5
52,Te,Tellurium,2-8-18-18-6
53,I,Iodine,2-8-18-18-7
54,Xe,Xenon,2-8-18-18-8
55,Cs,Cesium,2-8-18-18-8-1
56,Ba,Barium,2-8-18-18-8-2
57,La,Lanthanum,2-8-18-18-9-2
58,Ce,Cerium,2-8-18-19-9-2
59,Pr,Praseodymium,2-8-18-21-8-2
60,Nd,Neodymium,2-8-18-22-8-2
61,Pm,Promethium,2-8-18-23-8-2
62,Sm,Samarium,2-8-18-24-8-2
63,Eu,Europium,2-8-18-25-8-2
64,Gd,Gadolinium,2-8-18-25-9-2
65,Tb,Terbium,2-8-18-27-8-2
66,Dy,Dysprosium,2-8-18-28-8-2
67,Ho,Holmium,2-8-18-29-8-2
68,Er,Erbium,2-8-18-30-8-2
69,Tm,Thulium,2-8-18-31-8-2
70,Yb,Ytterbium,2-8-18-32-8-2
71,Lu,Lutetium,2-8-18-32-9-2
72,Hf,Hafnium,2-8-18-32-10-2
73,Ta,Tantalum,2-8-18-32-11-2
74,W,Tungsten,2-8-18-32-12-2
75,Re,Rhenium,2-8-18-32-13-2
76,Os,Osmium,2-8-18-32-14-2
77,Ir,Iridium,2-8-18-32-15-2
78,Pt,Platinum,2-8-18-32-17-1
79,Au,Gold,2-8-18-32-18-1
80,Hg,Mercury,2-8-18-32-18-2
81,Tl,Thallium,2-8-18-32-18-3
82,Pb,Lead,2-8-18-32-18-4
83,Bi,Bismuth,2-8-18-32-18-5
84,Po,Polonium,2-8-18-32-18-6
85,At,Astatine,2-8-18-32-18-7
86,Rn,Radon,2-8-18-32-18-8
87,Fr,Francium,2-8-18-32-18-8-1
88,Ra,Radium,2-8-18-32-18-8-2
89,Ac,Actinium,2-8-18-32-18-9-2
90,Th,Thorium,2-8-18-32-18-10-2
91,Pa,Protactinium,2-8-18-32-20-9-2
92,U,Uranium,2-8-18-32-21-9-2
93,Np,Neptunium,2-8-18-32-22-9-2
94,Pu,Plutonium,2-8-18-32-24-8-2
95,Am,Americium,2-8-18-32-25-8-2
96,Cm,Curium,2-8-18-32-25-9-2
97,Bk,Berkelium,2-8-18-32-27-8-2
98,Cf,Californium,2-8-18-32-28-8-2
99,Es,Einsteinium,2-8-18-32-29-8-2
100,Fm,Fermium,2-8-18-32-30-8-2
101,Md,Mendelevium,2-8-18-32-31-8-2
102,No,Nobelium,2-8-18-32-32-8-2
103,Lr,Lawrencium,2-8-18-32-32-8-3
104,Rf,Rutherfordium,2-8-18-32-32-10-2
105,Db,Dubnium,2-8-18-32-32-11-2
106,Sg,Seaborgium,2-8-18-32-32-12-2
107,Bh,Bohrium,2-8-18-32-32-13-2
108,Hs,Hassium,2-8-18-32-32-14-2
109,Mt,Meitnerium,2-8-18-32-32-15-2
110,Ds,Darmstadtium,2-8-18-32-32-16-2
111,Rg,Roentgenium,2-8-18-32-32-17-2
112,Cn,Copernicium,2-8-18-32-32-18-2
113,Nh,Nihonium,2-8-18-32-32-18-3
114,Fl,Flerovium,2-8-18-32-32-18-4
115,Mc,Moscovium,2-8-18-32-32-18-5
116,Lv,Livermorium,2-8-18-32-32-18-6
117,Ts,Tennessine,2-8-18-32-32-18-7
118,Og,Oganesson,2-8-18-32-32-18-8";

        const string PositionCsv = @"1,1,1
2,1,18
3,2,1
4,2,2
5,2,13
6,2,14
7,2,15
8,2,16
9,2,17
10,2,18
11,3,1
12,3,2
13,3,13
14,3,14
15,3,15
16,3,16
17,3,17
18,3,18
19,4,1
20,4,2
21,4,3
22,4,4
23,4,5
24,4,6
25,4,7
26,4,8
27,4,9
28,4,10
29,4,11
30,4,12
31,4,13
32,4,14
33,4,15
34,4,16
35,4,17
36,4,18
37,5,1
38,5,2
39,5,3
40,5,4
41,5,5
42,5,6
43,5,7
44,5,8
45,5,9
46,5,10
47,5,11
48,5,12
49,5,13
50,5,14
51,5,15
52,5,16
53,5,17
54,5,18
55,6,1
56,6,2
57,8,3
58,8,4
59,8,5
60,8,6
61,8,7
62,8,8
63,8,9
64,8,10
65,8,11
66,8,12
67,8,13
68,8,14
69,8,15
70,8,16
71,8,17
72,6,4
73,6,5
74,6,6
75,6,7
76,6,8
77,6,9
78,6,10
79,6,11
80,6,12
81,6,13
82,6,14
83,6,15
84,6,16
85,6,17
86,6,18
87,7,1
88,7,2
89,9,3
90,9,4
91,9,5
92,9,6
93,9,7
94,9,8
95,9,9
96,9,10
97,9,11
98,9,12
99,9,13
100,9,14
101,9,15
102,9,16
103,9,17
104,7,4
105,7,5
106,7,6
107,7,7
108,7,8
109,7,9
110,7,10
111,7,11
112,7,12
113,7,13
114,7,14
115,7,15
116,7,16
117,7,17
118,7,18";
    }
}
