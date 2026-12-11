using System;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace ChemistryVRLab.Quizzes
{
    public static class QuizVisuals
    {
        public static readonly Color Ink = new Color(.065f, .085f, .10f);
        public static readonly Color Panel = new Color(.14f, .19f, .21f);
        public static readonly Color Teal = new Color(.15f, .76f, .78f);
        public static readonly Color White = new Color(.83f, .87f, .87f);
        public static readonly Color Amber = new Color(.94f, .66f, .26f);

        public static GameObject Root(Transform parent, string name, Vector3 position = default)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            return go;
        }

        public static Material Material(Color color, bool unlit = true)
        {
            return LabMaterials.Create(color, unlit);
        }

        public static GameObject Shape(Transform parent, string name, Vector3 position, Vector3 scale,
            Color color, PrimitiveType shape = PrimitiveType.Cube, bool collider = false, bool unlit = true)
        {
            var go = GameObject.CreatePrimitive(shape);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            var existing = go.GetComponent<Collider>();
            if (!collider) existing.enabled = false;
            var mat = Material(color, unlit);
            go.GetComponent<Renderer>().sharedMaterial = mat;
            go.AddComponent<QuizOwnedMaterial>().Owned = mat;
            return go;
        }

        public static TextMeshPro Text(Transform parent, string name, string value, Vector3 position,
            Vector2 size, float font = 3f, Color? color = null)
        {
            var go = Root(parent, name, position);
            var text = go.AddComponent<TextMeshPro>();
            text.font = TMP_Settings.defaultFontAsset;
            text.text = value;
            text.fontSize = font;
            text.enableAutoSizing = true;
            text.fontSizeMin = font * .8f;
            text.fontSizeMax = font;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.overflowMode = TextOverflowModes.Truncate;
            text.color = color ?? White;
            text.rectTransform.sizeDelta = size;
            return text;
        }

        public static GameObject Button(Transform parent, string name, string label, Vector3 position,
            Vector2 size, Action action, Color? color = null, float font = 2.6f)
        {
            var root = Root(parent, name, position);
            Shape(root.transform, "Face", Vector3.zero, new Vector3(size.x, size.y, .09f), color ?? Panel);
            Shape(root.transform, "Accent", new Vector3(-size.x / 2 + .025f, 0, -.06f),
                new Vector3(.035f, size.y * .7f, .02f), Teal);
            Text(root.transform, "Label", label, new Vector3(0, 0, -.065f), size * .88f, font);
            var collider = root.AddComponent<BoxCollider>();
            collider.size = new Vector3(size.x, size.y, .14f);
            root.AddComponent<XRSimpleInteractable>();
            root.AddComponent<QuizAction>().Action = action;
            return root;
        }

        public static void Ring(Transform parent, string name, Vector3 center, float radius, Color color)
        {
            var go = Root(parent, name, center);
            var line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = 64;
            line.widthMultiplier = .025f;
            var mat = Material(color);
            line.sharedMaterial = mat;
            go.AddComponent<QuizOwnedMaterial>().Owned = mat;
            for (int i = 0; i < 64; i++)
            {
                float a = i * Mathf.PI * 2 / 64;
                line.SetPosition(i, new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0) * radius);
            }
        }
    }

    public sealed class QuizOwnedMaterial : MonoBehaviour
    {
        public Material Owned;
        void OnDestroy() { if (Application.isPlaying && Owned != null) Destroy(Owned); }
    }
}
