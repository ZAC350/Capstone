using UnityEngine;
using UnityEngine.Rendering;

namespace ChemistryVRLab.Quizzes
{
    public static class ReactionModelAssets
    {
        public static GameObject Create(string assetName, Transform parent, Vector3 position = default)
        {
            var prefab = Resources.Load<GameObject>("ReactionModels/" + assetName);
            if (prefab == null) return null; // Existing procedural props remain a fallback.
            var model = Object.Instantiate(prefab, parent, false);
            model.name = "Blender " + assetName;
            model.transform.localPosition = position;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;
            if (assetName == "ContainmentFrame")
            {
                AddBox(model, Vector3.zero, new Vector3(1.8f, .07f, 1.3f));
                AddBox(model, new Vector3(0, 1.34f, 0), new Vector3(1.8f, .12f, 1.3f));
                foreach (float x in new[] { -.85f, .85f })
                    foreach (float z in new[] { -.6f, .6f })
                        AddBox(model, new Vector3(x, .67f, z), new Vector3(.13f, 1.34f, .13f));
            }
            foreach (var renderer in model.GetComponentsInChildren<Renderer>())
                if (renderer.name.Contains("Glass"))
                {
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                    renderer.receiveShadows = false;
                }
            return model;
        }

        static void AddBox(GameObject parent, Vector3 center, Vector3 size)
        {
            var collider = parent.AddComponent<BoxCollider>();
            collider.center = center; collider.size = size;
        }
    }
}
