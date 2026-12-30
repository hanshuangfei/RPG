using UnityEditor;
using UnityEngine;

public sealed class ForgeImport : AssetPostprocessor
{
    bool Character => assetPath=="Assets/Resources/Forged/DawnKnight.fbx" ||
                      assetPath=="Assets/Resources/Forged/AshTitan.fbx" ||
                      assetPath=="Assets/Resources/Forged/Thornhart.fbx" ||
                      assetPath=="Assets/Resources/Forged/RimeEye.fbx" ||
                      assetPath=="Assets/Resources/Forged/SolarRoc.fbx";
    void OnPreprocessTexture()
    {
        if(!assetPath.StartsWith("Assets/Resources/Forged/"))return;
        var tex=(TextureImporter)assetImporter;
        if(assetPath.EndsWith("Normal.png"))tex.textureType=TextureImporterType.NormalMap;
        if(assetPath.EndsWith("Mask.png"))tex.sRGBTexture=false;
    }
    void OnPreprocessModel()
    {
        if(!Character)return;
        var importer=(ModelImporter)assetImporter;
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.importAnimation=true;
        importer.optimizeGameObjects=false;
        importer.animationCompression=ModelImporterAnimationCompression.Off;
    }
    void OnPostprocessMaterial(Material material)
    {
        if(!Character && assetPath!="Assets/Resources/Forged/SolsticeGate.fbx")return;
        string id=material.name;
        string hex=id switch {
            "Ink"=>"182337","Armor"=>"547591","Ivory"=>"DFE9E7","Brass"=>"EDAD55",
            "Silk"=>"00777C","Aqua"=>"57FFE6","Rock"=>"332738","Slate"=>"725061",
            "Lava"=>"FF490D","Fire"=>"FFD466","Bone"=>"E6C395",_=>null};
        if(hex==null)return;
        material.shader=Shader.Find("Standard");
        ColorUtility.TryParseHtmlString("#"+hex,out var tint);
        material.color=tint;
        bool steel=id=="Brass"||id=="Armor"||id=="Ivory";
        material.SetFloat("_Metallic",steel?.64f:.08f);
        material.SetFloat("_Glossiness",steel?.62f:.29f);
        if(id=="Fire"||id=="Lava"||id=="Aqua")
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor",tint*1.6f);
            material.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;
        }
    }
}
