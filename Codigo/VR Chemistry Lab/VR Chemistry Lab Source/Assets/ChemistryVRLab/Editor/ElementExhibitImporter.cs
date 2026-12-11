using System.Globalization;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Mesh-only FBX with explicit shared materials; identical in editor and device builds.
public sealed class ElementExhibitImporter : AssetPostprocessor
{
    bool IsExhibit => assetPath.StartsWith("Assets/ChemistryVRLab/Resources/ElementExhibits/");
    void OnPreprocessModel()
    {
        if (!IsExhibit) return;
        var model=(ModelImporter)assetImporter;
        model.importCameras=false; model.importLights=false; model.importAnimation=false;
        model.addCollider=false; model.isReadable=false;
        model.materialImportMode=ModelImporterMaterialImportMode.ImportViaMaterialDescription;
        model.materialLocation=ModelImporterMaterialLocation.InPrefab;
    }
    void OnPostprocessMaterial(Material material)
    {
        if (!IsExhibit) return;
        var parts=material.name.Split('_');
        if(parts.Length<4 || parts[0]!="EX" || parts[1].Length!=8)return;
        uint rgba=uint.Parse(parts[1],NumberStyles.HexNumber,CultureInfo.InvariantCulture);
        var color=new Color(((rgba>>24)&255)/255f,((rgba>>16)&255)/255f,((rgba>>8)&255)/255f,(rgba&255)/255f);
        float metallic=float.Parse(parts[2],CultureInfo.InvariantCulture)/100f;
        // FBX may append a material suffix; first three digits are the authored roughness.
        float roughness=float.Parse(parts[3].Substring(0,3),CultureInfo.InvariantCulture)/100f;
        ChemistryVRLab.LabMaterials.Configure(material, color, false, metallic, 1-roughness);
    }
}
