using UnityEngine;
using TMPro;

namespace ChemistryVRLab
{
    public static class LabText
    {
        public static TextMeshPro Create(Transform parent, string name, string text, Vector3 localPosition, float fontSize, Vector2 size, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            FacePedestalSide(go.transform);
            var mesh = go.AddComponent<TextMeshPro>();
            mesh.text = text;
            mesh.alignment = alignment;
            mesh.fontSize = fontSize;
            mesh.enableAutoSizing = true;
            mesh.fontSizeMin = fontSize * 0.55f;
            mesh.fontSizeMax = 5f;
            mesh.enableWordWrapping = true;
            mesh.overflowMode = TextOverflowModes.Ellipsis;
            mesh.color = Color.white;
            mesh.rectTransform.sizeDelta = size;
            return mesh;
        }

        public static void FacePedestalSide(Transform label)
        {
            if (label != null)
                label.localRotation = Quaternion.Euler(0f, 180f, 0f);
        }

        public static void FacePeriodicTableSide(Transform label)
        {
            if (label != null)
                label.localRotation = Quaternion.identity;
        }
    }
}
