using System;
using UnityEngine;

namespace ChemistryVRLab
{
    public enum ElementCategory
    {
        ReactiveNonmetal,
        NobleGas,
        AlkaliMetal,
        AlkalineEarthMetal,
        Metalloid,
        Halogen,
        TransitionMetal,
        PostTransitionMetal,
        Lanthanide,
        Actinide,
        Unknown
    }

    public enum PedestalContentKind
    {
        Atom,
        PureForm,
        RealWorldItem,
        Information
    }

    [Serializable]
    public sealed class ChemistryElementRecord
    {
        public string Name;
        public string Symbol;
        public int AtomicNumber;
        public string AtomicMass;
        public int Group;
        public int Period;
        public ElementCategory Category;
        public Color AccentColor;
        public string ElectronConfiguration;
        public string PureFormLabel;
        public string RealWorldItemLabel;
        public string Summary;
    }
}
