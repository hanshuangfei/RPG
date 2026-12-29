using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

[InitializeOnLoad]
public static class BlenderCharacters
{
    static BlenderCharacters()=>EditorApplication.delayCall+=BuildMissing;
    [MenuItem("Battle Arena/Create Blender Characters")]
    static void BuildMissing()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        Build("Warden",false);
        Build("Cinderhorn",true);
    }
    static void Build(string key,bool boss)
    {
        string folder="Assets/Resources/Characters/";
        string output=folder+key+"Art.prefab";
        if(System.IO.File.Exists(output))return;
        var model=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/BlenderArt/"+key+".fbx");
        if(!model || !System.IO.File.Exists(folder+key+".prefab"))return;
        var root=PrefabUtility.LoadPrefabContents(folder+key+".prefab");
        try
        {
            var rig=root.GetComponent<CombatRig>();
            if(!rig || !rig.Complete(boss))return;
            var sockets=new Dictionary<string,Transform>{
                {"torso",rig.torso},{"mainArm",rig.mainArm},{"leftHip",rig.leftHip},{"rightHip",rig.rightHip}
            };
            if(boss)sockets.Add("secondClaw",rig.secondClaw);
            else{
                sockets.Add("helmet",rig.helmet);sockets.Add("shieldArm",rig.shieldArm);
                sockets.Add("elbow",rig.elbow);sockets.Add("grip",rig.grip);sockets.Add("cape",rig.cape);
                sockets.Add("leftKnee",rig.leftKnee);sockets.Add("rightKnee",rig.rightKnee);
                sockets.Add("leftBoot",rig.leftBoot);sockets.Add("rightBoot",rig.rightBoot);
            }
            foreach(var old in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                if(rig.warningRing && old.transform.IsChildOf(rig.warningRing))continue;
                var filter=old.GetComponent<MeshFilter>();
                Object.DestroyImmediate(old);
                if(filter)Object.DestroyImmediate(filter);
            }
            foreach(var source in model.GetComponentsInChildren<MeshFilter>(true))
            {
                if(!sockets.TryGetValue(source.name,out var joint))continue;
                var part=new GameObject("Art_"+source.name);
                part.transform.SetParent(joint,false);
                part.transform.localRotation=source.transform.rotation;
                part.transform.localScale=source.transform.lossyScale;
                part.AddComponent<MeshFilter>().sharedMesh=source.sharedMesh;
                part.AddComponent<MeshRenderer>().sharedMaterials=source.GetComponent<MeshRenderer>().sharedMaterials;
                sockets.Remove(source.name);
            }
            if(sockets.Count!=0){Debug.LogError("Missing FBX parts: "+string.Join(", ",sockets.Keys));return;}
            root.name=key+"Art";
            PrefabUtility.SaveAsPrefabAsset(root,output,out bool ok);
            if(ok)Debug.Log("Blender character ready: "+output);
        }
        finally {PrefabUtility.UnloadPrefabContents(root);}
    }
}
