using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Materials stay as model subassets, shared by every bottle and dock at runtime.
public sealed class ReactionModelImporter : AssetPostprocessor
{
    bool IsReactionModel => assetPath.StartsWith("Assets/ChemistryVRLab/Quizzes/Resources/ReactionModels/");

    void OnPreprocessModel()
    {
        if (!IsReactionModel) return;
        var importer = (ModelImporter)assetImporter;
        importer.importCameras = false;
        importer.importLights = false;
        importer.importAnimation = false;
        importer.addCollider = false;
    }

    void OnPostprocessMaterial(Material material)
    {
        if (!IsReactionModel) return;
        string key = material.name;
        bool glass = key.Contains("Glass");
        bool accent = key.Contains("Teal") || key.Contains("Amber");
        material.shader = ChemistryVRLab.LabMaterials.ShaderFor(accent);
        material.color = key.Contains("Ceramic") ? new Color(.63f, .69f, .70f) :
            key.Contains("Steel") ? new Color(.28f, .36f, .39f) :
            key.Contains("Teal") ? new Color(.10f, .57f, .60f) :
            key.Contains("Amber") ? new Color(.72f, .43f, .15f) :
            glass ? new Color(.46f, .68f, .72f, .09f) : new Color(.055f, .075f, .09f);
        ChemistryVRLab.LabMaterials.Configure(material, material.color, accent, key.Contains("Steel") ? .4f : 0, .32f);
    }
}
