using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[InitializeOnLoad]
public static class CharacterBaker
{
    const string Folder="Assets/Resources/Characters";
    static CharacterBaker()=>EditorApplication.delayCall+=EnsureAssets;

    [MenuItem("Battle Arena/Create Missing Character Prefabs")]
    static void EnsureAssets()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)return;
        foreach(string folder in new[]{"Assets/Resources",Folder,"Assets/CharacterArt"})
            if(!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder(System.IO.Path.GetDirectoryName(folder).Replace('\\','/'),System.IO.Path.GetFileName(folder));
        Bake("Warden",false);
        Bake("Cinderhorn",true);
    }

    static void Bake(string key,bool boss)
    {
        string path=Folder+"/"+key+".prefab";
        if(System.IO.File.Exists(path))return;
        var scene=EditorSceneManager.NewPreviewScene();
        try
        {
            var stage=new GameObject("Preview");
            SceneManager.MoveGameObjectToScene(stage,scene);
            var model=Duel.CreateCharacterAsset(stage.transform,boss);
            model.transform.SetParent(null,false);
            model.name=key;
            var assets=new Dictionary<Object,Object>();
            T Persist<T>(T source,string extension) where T:Object
            {
                if(!source || EditorUtility.IsPersistent(source))return source;
                if(assets.TryGetValue(source,out var cached))return (T)cached;
                var copy=Object.Instantiate(source);
                string name=key+"_"+assets.Count+"_"+(source is Material m?ColorUtility.ToHtmlStringRGB(m.color):source.name);
                copy.name=name;
                string file=AssetDatabase.GenerateUniqueAssetPath("Assets/CharacterArt/"+name+extension);
                AssetDatabase.CreateAsset(copy,file);
                assets.Add(source,copy);
                return copy;
            }
            foreach(var f in model.GetComponentsInChildren<MeshFilter>(true))
                f.sharedMesh=Persist(f.sharedMesh,".asset");
            foreach(var r in model.GetComponentsInChildren<Renderer>(true))
                r.sharedMaterial=Persist(r.sharedMaterial,".mat");
            var saved=PrefabUtility.SaveAsPrefabAsset(model,path,out bool ok);
            if(!ok || !saved || !saved.GetComponent<CombatRig>().Complete(boss))
                throw new System.InvalidOperationException("Character prefab failed validation: "+path);
            Debug.Log("Character ready: "+path,saved);
        }
        finally { EditorSceneManager.ClosePreviewScene(scene); }
    }
}
