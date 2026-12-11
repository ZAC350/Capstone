using UnityEngine;
using UnityEngine.Rendering;

namespace ChemistryVRLab
{
    // Shared presentation settings for the project's Universal Render Pipeline.
    public static class LabMaterials
    {
        public static Shader ShaderFor(bool unlit = false) =>
            Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");

        public static Material Create(Color color, bool unlit = false)
        {
            // Resource templates keep opaque and transparent shader variants in player builds.
            var template = Resources.Load<Material>("LabMaterials/" + (unlit ? "Unlit" : "Lit") + (color.a < .99f ? "Transparent" : "Opaque"));
            var material = new Material(template != null ? template.shader : ShaderFor(unlit));
            Configure(material, color, unlit);
            return material;
        }

        public static void Configure(Material material, Color color, bool unlit = false, float metallic = 0, float smoothness = .25f)
        {
            var shader = ShaderFor(unlit);
            if (material.shader != shader) material.shader = shader;
            material.color = color;
            if (!unlit)
            {
                material.SetFloat("_Metallic", metallic);
                SetSmoothness(material, smoothness);
                material.SetColor("_EmissionColor", Color.black);
                material.DisableKeyword("_EMISSION");
            }
            SetTransparent(material, color.a < .99f);
        }

        public static void SetSmoothness(Material material, float value)
        {
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", value);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", value);
        }

        public static void SetTransparent(Material material, bool transparent = true)
        {
            material.SetFloat("_Surface", transparent ? 1 : 0);
            material.SetFloat("_Blend", 0);
            material.SetFloat("_AlphaClip", 0);
            material.SetOverrideTag("RenderType", transparent ? "Transparent" : "Opaque");
            material.SetInt("_SrcBlend", (int)(transparent ? BlendMode.SrcAlpha : BlendMode.One));
            material.SetInt("_DstBlend", (int)(transparent ? BlendMode.OneMinusSrcAlpha : BlendMode.Zero));
            material.SetInt("_SrcBlendAlpha", (int)BlendMode.One);
            material.SetInt("_DstBlendAlpha", (int)(transparent ? BlendMode.OneMinusSrcAlpha : BlendMode.Zero));
            material.SetInt("_ZWrite", transparent ? 0 : 1);
            material.DisableKeyword("_ALPHATEST_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.DisableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAMODULATE_ON");
            if (transparent) material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            else material.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetShaderPassEnabled("ShadowCaster", !transparent);
            material.renderQueue = transparent ? (int)RenderQueue.Transparent : (int)RenderQueue.Geometry;
        }
    }
}
