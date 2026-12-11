using System;
using System.IO;
using System.Linq;
using ChemistryVRLab;
using UnityEditor;
using UnityEngine;

public static class LabMaterialRepair
{
    // Custom Unlit shaders (for example XR depth-only occlusion) must retain their behavior.
    public static bool IsBuiltinUnlit(string shader) => shader == "Unlit/Color" || shader == "Unlit/Texture" || shader == "Unlit/Transparent" || shader == "Unlit/Transparent Cutout";

    public static bool Convert(Material material)
    {
        if (material == null || material.shader == null) return false;
        string shader = material.shader.name;
        bool unlit = IsBuiltinUnlit(shader);
        if (!unlit && shader != "Standard" && shader != "Standard (Specular setup)" && !shader.StartsWith("Legacy Shaders/")) return false;
        var color = material.HasProperty("_Color") ? material.GetColor("_Color") : Color.white;
        bool textured = material.HasProperty("_MainTex");
        var texture = textured ? material.mainTexture : null;
        var scale = textured ? material.mainTextureScale : Vector2.one;
        var offset = textured ? material.mainTextureOffset : Vector2.zero;
        float smoothness = material.HasProperty("_Glossiness") ? material.GetFloat("_Glossiness") : .25f;
        float metallic = material.HasProperty("_Metallic") ? material.GetFloat("_Metallic") : 0;
        var emission = material.HasProperty("_EmissionColor") ? material.GetColor("_EmissionColor") : Color.black;
        bool emissive = material.IsKeywordEnabled("_EMISSION");
        bool cutout = shader.Contains("Cutout") || (material.HasProperty("_Mode") && material.GetFloat("_Mode") == 1);
        bool transparent = shader.Contains("Transparent") || (material.HasProperty("_Mode") && material.GetFloat("_Mode") >= 2);
        LabMaterials.Configure(material, color, unlit, metallic, smoothness);
        material.mainTexture = texture;
        material.mainTextureScale = scale;
        material.mainTextureOffset = offset;
        LabMaterials.SetTransparent(material, transparent);
        if (!unlit)
        {
            material.SetColor("_EmissionColor", emission);
            if (emissive) material.EnableKeyword("_EMISSION");
            if (material.GetTexture("_BumpMap") != null) material.EnableKeyword("_NORMALMAP");
            if (material.GetTexture("_MetallicGlossMap") != null) material.EnableKeyword("_METALLICSPECGLOSSMAP");
            if (material.GetTexture("_OcclusionMap") != null) material.EnableKeyword("_OCCLUSIONMAP");
        }
        if (cutout)
        {
            material.SetFloat("_AlphaClip", 1);
            material.EnableKeyword("_ALPHATEST_ON");
            material.SetOverrideTag("RenderType", "TransparentCutout");
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
        }
        return true;
    }

    [MenuItem("Chemistry VR Lab/Repair URP Visual Materials")]
    public static void Run()
    {
        Directory.CreateDirectory("Verification/VisualRepair");
        string folder = "Assets/ChemistryVRLab/Resources/LabMaterials";
        Directory.CreateDirectory(folder);
        AssetDatabase.Refresh();
        foreach (bool unlit in new[] {false, true})
        foreach (bool transparent in new[] {false, true})
        {
            string path = folder + "/" + (unlit ? "Unlit" : "Lit") + (transparent ? "Transparent" : "Opaque") + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(LabMaterials.ShaderFor(unlit)); AssetDatabase.CreateAsset(mat, path); }
            LabMaterials.Configure(mat, new Color(1, 1, 1, transparent ? .3f : 1), unlit);
            EditorUtility.SetDirty(mat);
        }
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var dependencies = AssetDatabase.GetDependencies(scenes, true);
        int converted = 0;
        foreach (string path in dependencies.Where(p => p.EndsWith(".mat") && p.StartsWith("Assets/")))
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (Convert(mat)) { EditorUtility.SetDirty(mat); converted++; }
        }
        AssetDatabase.SaveAssets();
        var paths = dependencies.Concat(AssetDatabase.FindAssets("t:Model", new[] {"Assets/ChemistryVRLab/Resources", "Assets/ChemistryVRLab/Quizzes/Resources"}).Select(AssetDatabase.GUIDToAssetPath)).Distinct();
        var issues = paths.SelectMany(p => AssetDatabase.LoadAllAssetsAtPath(p).OfType<Material>().Select(m => new {path=p, mat=m}))
            .Where(x => x.mat.shader == null || x.mat.shader.name == "Hidden/InternalErrorShader" || x.mat.shader.name == "Standard" || x.mat.shader.name.StartsWith("Legacy Shaders/") || IsBuiltinUnlit(x.mat.shader.name))
            .Select(x => x.path + " : " + x.mat.name + " : " + (x.mat.shader == null ? "MISSING" : x.mat.shader.name)).ToArray();
        File.WriteAllLines("Verification/VisualRepair/material-audit.txt", new[] {"Converted scene material assets: " + converted, "Remaining legacy/missing material shaders: " + issues.Length}.Concat(issues));
        if (issues.Length > 0) throw new Exception("Material audit found " + issues.Length + " remaining incompatible materials. See Verification/VisualRepair/material-audit.txt");
        Debug.Log("LAB_URP_MATERIAL_AUDIT_PASS");
    }
}

// Models can retain embedded Built-in materials even after .mat assets are upgraded.
public sealed class LabLegacyModelMaterials : AssetPostprocessor
{
    void OnPostprocessMaterial(Material material)
    {
        if (assetPath.StartsWith("Assets/") && !assetPath.StartsWith("Assets/Samples/"))
            LabMaterialRepair.Convert(material);
    }
}
