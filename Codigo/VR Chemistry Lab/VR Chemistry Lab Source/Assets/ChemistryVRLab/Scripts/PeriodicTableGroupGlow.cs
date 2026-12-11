using System;
using UnityEngine;

namespace ChemistryVRLab
{
    public sealed class PeriodicTableGroupGlow : MonoBehaviour
    {
        [Serializable]
        public sealed class GlowGroup
        {
            public ElementCategory Category;
            public Renderer[] Renderers;
        }

        [SerializeField] GlowGroup[] groups;
        [SerializeField] float activeAlpha = 0.58f;
        [SerializeField] float activeEmission = 2.65f;

        public void Configure(GlowGroup[] configuredGroups)
        {
            groups = configuredGroups;
            Clear();
        }

        void Awake()
        {
            Clear();
        }

        public void SetActiveCategory(ElementCategory category)
        {
            if (groups == null)
                return;

            foreach (var group in groups)
            {
                if (group == null || group.Renderers == null)
                    continue;

                var active = group.Category == category;
                foreach (var renderer in group.Renderers)
                {
                    SetRendererActive(renderer, active);
                }
            }
        }

        public void Clear()
        {
            if (groups == null)
                return;

            foreach (var group in groups)
            {
                if (group == null || group.Renderers == null)
                    continue;

                foreach (var renderer in group.Renderers)
                {
                    SetRendererActive(renderer, false);
                }
            }
        }

        void SetRendererActive(Renderer renderer, bool active)
        {
            if (renderer == null)
                return;

            renderer.gameObject.SetActive(active);
            if (active)
                BrightenRenderer(renderer);
        }

        void BrightenRenderer(Renderer renderer)
        {
            var material = renderer.material;
            if (material == null)
                return;

            var color = GetMaterialColor(material);
            color.a = activeAlpha;

            material.color = color;
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);

            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            if (material.HasProperty("_Surface"))
                material.SetFloat("_Surface", 1f);
            if (material.HasProperty("_Blend"))
                material.SetFloat("_Blend", 1f);
            material.renderQueue = 3000;

            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", new Color(color.r, color.g, color.b, 1f) * activeEmission);
            }
        }

        static Color GetMaterialColor(Material material)
        {
            if (material.HasProperty("_BaseColor"))
                return material.GetColor("_BaseColor");
            if (material.HasProperty("_Color"))
                return material.GetColor("_Color");
            return material.color;
        }
    }
}
