using System;
using TMPro;
using UnityEngine;

namespace ChemistryVRLab.Quizzes
{
    public sealed class LabStudyArchive : MonoBehaviour
    {
        public sealed class Page
        {
            public readonly string Title, Body, Source;
            public Page(string title, string body, string source) { Title = title; Body = body; Source = source; }
        }

        const string Acs = "Reference: American Chemical Society / Middle School Chemistry";
        const string Rsc = "Reference: Royal Society of Chemistry / Periodic Table";
        public static readonly Page[][] Topics = {
            new[] {
                new Page("Working at the table station", "Choose a table scope at the quiz console. Grab a symbol block from the supply and release it near a table slot. Use the tray arrows for more blocks.\n\nMove a placed block to revise its position, or select it and use Remove selected. A successful snap only confirms placement.\n\nFinish quiz submits the attempt and shows your score. Study the complete exhibition table before attempting the blank one.", "LAB GUIDE / Periodic table station"),
                new Page("Reading the periodic table", "Atomic number identifies an element: it is the number of protons. Atomic mass is a different quantity.\n\nSymbols start with a capital letter; a second letter is lowercase. Co is cobalt, while CO contains carbon and oxygen.\n\nRows are periods; columns are groups. Atomic number increases across each period.", Rsc),
                new Page("Families and positions", "Group 1 contains the alkali metals, except hydrogen. Group 2 contains the alkaline earth metals. Group 17 contains halogens; group 18 contains noble gases.\n\nElements in a family often have related properties. Colour identifies a category, not a unique element.\n\nThe main exhibit records each element's symbol, number, group and period.", Rsc),
                new Page("The detached rows", "The lanthanides (57-71) belong to period 6. The actinides (89-103) belong to period 7. They are usually displayed below the main table to keep it compact.\n\nThey are not extra periods. This lab's detached rows start with La and Ac. Follow atomic-number order along each row; compare their positions in the main exhibit.", Rsc)
            },
            new[] {
                new Page("Working at the formula station", "Read the formula above the station. Grab atom spheres from the supply and dock the required counts in the bench sockets. Their order does not matter in this composition exercise.\n\nUse the tray arrows for other elements and the console arrows for other questions. Clear answer resets the current question.\n\nRemove surplus atoms before finishing; every placed atom counts. Scores appear only after Finish quiz.", "LAB GUIDE / Formula station"),
                new Page("Symbols and subscripts", "A formula describes composition. A subscript after a symbol counts that element's atoms. No subscript means one.\n\nH2S contains two hydrogen atoms and one sulfur atom. CO contains one carbon and one oxygen.\n\nRead every symbol separately before adding the total. Changing a subscript changes the composition.", "Reference: Chemical Formulas and Equations / ERIC ED376328"),
                new Page("Coefficients are different", "A coefficient multiplies the whole formula. 2H2S represents two units: four H atoms and two S atoms overall.\n\n2O represents two oxygen atoms; O2 represents an oxygen molecule containing two bonded oxygen atoms. They are not interchangeable notation.\n\nSimply placing atoms together does not prove that a molecule or a bond has formed.", "Reference: Chemical Formulas and Equations / ERIC ED376328"),
                new Page("Molecules and formula units", "A molecular formula counts atoms in a molecule. An ionic formula, such as KCl, expresses the simplest ion ratio in a crystal, not an isolated molecule.\n\nFor CaCO3, read Ca, C and O3 as separate counts. For H2O2, the 2 belongs to both H and O.\n\nComposition does not specify bond angles or three-dimensional molecular shape.", "Reference: Chemical Formulas and Equations / ERIC ED376328")
            },
            new[] {
                new Page("Working at the atom station", "Read the assigned element. Grab electrons from the supply and release each at a small socket on the intended shell. Shell 1 is the innermost shell.\n\nYou can move placed electrons between shells. The number of visible sockets is not a hint about shell capacity. Count both the total and each shell's population.\n\nUse the console arrows to change questions; Finish quiz submits the attempt.", "LAB GUIDE / Neutral atom station"),
                new Page("Neutral atoms", "Atomic number = proton count. In a neutral atom, electron count equals proton count. Ions have gained or lost electrons and follow a different count.\n\nElectrons occupy energy levels, often called shells. Shell 1 is nearest the nucleus. The shell populations must add up to the neutral atom's atomic number.", Rsc),
                new Page("Shells for the first 20 elements", "For neutral ground-state atoms H through Ca: fill the first shell to 2, then the second to 8. From Na to Ar the third rises from 1 to 8. K and Ca then put 1 and 2 electrons in shell 4.\n\nThis is not a universal 2-8-8 rule: higher elements require more detailed orbital filling. Shell diagrams are teaching models, not literal electron paths.", Rsc),
                new Page("Examples and self-checks", "Boron: 5 electrons, distributed 2, 3.\nAluminium: 13 electrons, distributed 2, 8, 3.\nArgon: 18 electrons, distributed 2, 8, 8.\n\nA correct total in the wrong shells describes a different arrangement. Element information panels list the shell populations for comparison.", Rsc)
            },
            new[] {
                new Page("Working at the reactor", "Read the target reaction. Grab a reagent tank, move its spout over the open beaker, and tilt your wrist to transfer its contents. Liquids stream, solids fall as granules, and gas markers show transfer. Straighten the tank to stop.\n\nOnly material reaching the beaker counts. Spills drain the tank. Repeated pours of the same reagent count once; a wrong reagent stays in the mixture until Clear beaker empties it and refills all tanks.\n\nFinish quiz shows the score and unlocks the reaction replay. PC preview: hold left mouse to carry a tank and scroll to tilt.", "LAB GUIDE / Reaction station"),
                new Page("Evidence and reagent roles", "Gas formation, a new solid and an indicator colour change can be evidence of a reaction. An observation alone does not identify every substance.\n\nReactants change into products. Catalysts change reaction rate without being consumed overall. An indicator reveals conditions; a surfactant traps bubbles.\n\nThese are virtual demonstrations, not real-world laboratory procedures.", Acs),
                new Page("Acids and bicarbonates", "Baking soda is sodium bicarbonate. Vinegar supplies acetic acid. Their reaction releases carbon dioxide and also forms water and sodium acetate.\n\nThe escaping gas creates the visible bubbles. More of an unrelated substance does not substitute for a required reactant.\n\nNaHCO3 + CH3COOH -> CH3COONa + H2O + CO2", Acs + " / 6.2"),
                new Page("Catalysts and foam", "Hydrogen peroxide decomposes into water and oxygen. Catalase in yeast speeds up this change. Soap traps the released gas in a foam.\n\nThe catalyst and soap have different roles; neither is oxygen's source.\n\n2H2O2 -> 2H2O + O2", Acs + " / 6.5"),
                new Page("Neutralisation and indicators", "Hydrochloric acid and sodium hydroxide can neutralise to form sodium chloride and water. An indicator makes the pH change visible.\n\nThe virtual display represents universal indicator moving from an acidic colour toward green near neutral. Colour depends on the indicator and conditions; it is not a universal colour for every acid-base reaction.\n\nHCl + NaOH -> NaCl + H2O", Acs + " / 6.8-6.9"),
                new Page("A solid from solutions", "Calcium chloride and sodium bicarbonate solutions can form calcium carbonate, a poorly soluble white solid. Fine suspended particles create cloudiness and can settle. Carbon dioxide is also released.\n\nThis is precipitation, not simply a change of liquid colour.\n\nCaCl2 + 2NaHCO3 -> CaCO3 + 2NaCl + H2O + CO2", Acs + " / 6.3"),
                new Page("Copper displacement", "Iron displaces copper from copper(II) sulfate solution. Copper forms a reddish-brown coating on the iron as the blue solution becomes pale green.\n\nFe + CuSO4 -> FeSO4 + Cu\n\nThis is a single-displacement reaction: iron enters solution as iron(II) ions while copper ions become solid copper. The replay speeds up the visible changes.", "Reference: Amrita Virtual Labs / Iron and copper sulfate"),
                new Page("Chemical energy", "Hydrogen and oxygen can react to produce water and release energy. The lab represents this as a contained virtual burst followed by water droplets. The gas molecules themselves are not visible coloured spheres.\n\n2H2 + O2 -> 2H2O\n\nThis topic is simulation-only. It is not an invitation or procedure for making an explosive mixture.", "Reference: University of Illinois Chemistry / Formation of water")
            }
        };

        public int Topic { get; private set; }
        public int PageIndex { get; private set; }
        public int PageCount => Topics[Topic].Length;
        TextMeshPro title, body, source, counter;

        void Start()
        {
            QuizVisuals.Shape(transform, "Archive foot", new Vector3(0, .07f, 0), new Vector3(3.6f, .14f, 1), QuizVisuals.Ink, collider: true, unlit: false);
            foreach (float x in new[] { -1.25f, 1.25f })
                QuizVisuals.Shape(transform, "Archive support", new Vector3(x, .8f, .12f), new Vector3(.15f, 1.5f, .25f), QuizVisuals.Panel, collider: true, unlit: false);
            QuizVisuals.Shape(transform, "Archive chassis", new Vector3(0, 1.9f, .12f), new Vector3(3.8f, 2.45f, .22f), new Color(.22f, .27f, .29f), collider: true, unlit: false);
            QuizVisuals.Shape(transform, "Archive screen", new Vector3(0, 1.98f, -.002f), new Vector3(3.55f, 2.1f, .03f), QuizVisuals.Ink);
            QuizVisuals.Text(transform, "Archive title", "LAB ARCHIVE", new Vector3(0, 3.02f, -.04f), new Vector2(3.3f, .18f), 1.8f, QuizVisuals.Teal);
            string[] names = { "Elements", "Formulas", "Electrons", "Reactions" };
            for (int i = 0; i < names.Length; i++)
            {
                int topic = i;
                QuizVisuals.Button(transform, "Archive topic " + i, names[i], new Vector3(-1.32f + i * .88f, 2.72f, -.06f), new Vector2(.82f, .25f), () => ShowTopic(topic), font: 1.35f);
            }
            title = QuizVisuals.Text(transform, "Archive page title", "", new Vector3(0, 2.42f, -.045f), new Vector2(3.3f, .23f), 1.8f, QuizVisuals.White);
            body = QuizVisuals.Text(transform, "Archive body", "", new Vector3(0, 1.73f, -.045f), new Vector2(3.25f, 1.14f), 1.25f);
            body.alignment = TextAlignmentOptions.TopLeft; body.fontSizeMin = .85f;
            source = QuizVisuals.Text(transform, "Archive source", "", new Vector3(0, 1.13f, -.045f), new Vector2(3.3f, .17f), .9f, QuizVisuals.Teal);
            counter = QuizVisuals.Text(transform, "Archive page count", "", new Vector3(0, .83f, -.045f), new Vector2(1.8f, .2f), 1.4f);
            QuizVisuals.Button(transform, "Archive previous", "<", new Vector3(-1.4f, .83f, -.06f), new Vector2(.5f, .25f), () => ChangePage(-1), font: 1.5f);
            QuizVisuals.Button(transform, "Archive next", ">", new Vector3(1.4f, .83f, -.06f), new Vector2(.5f, .25f), () => ChangePage(1), font: 1.5f);
            ShowTopic(0);
        }

        public void ShowTopic(int topic)
        {
            if (topic < 0 || topic >= Topics.Length) throw new ArgumentOutOfRangeException(nameof(topic));
            Topic = topic; PageIndex = 0; Refresh();
        }
        public void ChangePage(int delta) { PageIndex = (PageIndex + delta % PageCount + PageCount) % PageCount; Refresh(); }
        void Refresh()
        {
            if (title == null) return;
            var page = Topics[Topic][PageIndex]; title.text = page.Title; body.text = page.Body; source.text = page.Source;
            counter.text = (PageIndex + 1) + " / " + PageCount;
            for (int i = 0; i < Topics.Length; i++)
                transform.Find("Archive topic " + i + "/Face").GetComponent<Renderer>().sharedMaterial.color =
                    i == Topic ? new Color(.2f, .38f, .4f) : QuizVisuals.Panel;
        }
    }
}
