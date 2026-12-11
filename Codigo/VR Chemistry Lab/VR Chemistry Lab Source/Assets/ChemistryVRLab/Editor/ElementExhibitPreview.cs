using System;
using System.IO;
using System.Linq;
using ChemistryVRLab;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;

[InitializeOnLoad]
public static class ElementExhibitPreview
{
    const string Key="ChemistryVRLab.ElementExhibitPreview";
    const string Output="Verification/ElementExhibits";
    static int index,passed;static double next;
    static Camera camera;static GameObject studio;static Texture2D sheet;
    static readonly string[] Heroes={"C","K","Ti","Ar","Cu","Au","Bi","S","Hg","Og"};
    static ElementExhibitPreview(){EditorApplication.update+=Tick;}
    [MenuItem("Chemistry VR Lab/Preview Element Models %#F9")]
    public static void Run()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play Mode first.");
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        SessionState.SetInt(Key+".Mode",SessionState.GetInt(LabInputMode.EditorPreferenceKey,0));
        SessionState.SetInt(LabInputMode.EditorPreferenceKey,(int)LabControlMode.DesktopPreview);
        EditorSceneManager.OpenScene(LabExpansionBuilder.ScenePath);
        SessionState.SetBool(Key,true);index=0;passed=0;next=0;
        EditorApplication.EnterPlaymode();
    }
    static void Tick()
    {
        if(!SessionState.GetBool(Key,false))return;
        if(!EditorApplication.isPlaying)return;
        var polish=UnityEngine.Object.FindAnyObjectByType<LabVisualPolish>();
        if(polish==null||!polish.Applied)return;
        if(EditorApplication.timeSinceStartup<next)return;
        try
        {
            if(studio==null)Setup();
            if(index==ChemistryElementLibrary.All.Count)
            {
                UnityEngine.Object.FindAnyObjectByType<ChemistryLabDisplayManager>().SelectElement("Cu");
                index++;next=EditorApplication.timeSinceStartup+.7;return;
            }
            if(index>ChemistryElementLibrary.All.Count){Finish();return;}
            var record=ChemistryElementLibrary.All[index];
            var manager=UnityEngine.Object.FindAnyObjectByType<ChemistryLabDisplayManager>();
            manager.SelectElement(record.Symbol);
            foreach(string family in new[]{"Pure","Everyday"})
            {
                var prefab=Resources.Load<GameObject>("ElementExhibits/"+family+"/"+record.Symbol);
                if(prefab==null)throw new Exception("Missing "+family+"/"+record.Symbol);
                int triangles=prefab.GetComponentsInChildren<MeshFilter>().Sum(m=>(int)m.sharedMesh.GetIndexCount(0)/3);
                if(triangles==0||triangles>10000)throw new Exception("Mesh budget: "+family+"/"+record.Symbol+" "+triangles);
                if(prefab.GetComponentsInChildren<Renderer>().Any(r=>r.sharedMaterials.Any(m=>m==null||m.shader==null||m.shader.name!="Universal Render Pipeline/Lit")))throw new Exception("Material import: "+record.Symbol);
                var instance=UnityEngine.Object.Instantiate(prefab,studio.transform);
                instance.transform.localPosition=new Vector3(family=="Pure"?-.60f:.60f,0,0);
                foreach(var t in instance.GetComponentsInChildren<Transform>())t.gameObject.layer=31;
            }
            var props=manager.GetComponentsInChildren<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>().Where(g=>g.name==record.Symbol+"_PureForm_Exhibit"||g.name==record.Symbol+"_RealWorldItem_Exhibit").ToArray();
            if(props.Length!=2||props.Any(g=>g.GetComponent<BoxCollider>()==null||g.GetComponent<Rigidbody>()==null))throw new Exception("Grab setup missing: "+record.Symbol);
            foreach(var prop in props)
            {
                var bounds=prop.GetComponent<BoxCollider>();
                if(Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z)>.98f)throw new Exception("Prop exceeds pedestal envelope: "+record.Symbol);
            }
            Label(record.Symbol+" / "+record.Name,new Vector3(0,1.28f,0),.15f);
            Label("PURE FORM",new Vector3(-.60f,-.30f,.25f),.10f);
            Label(record.RealWorldItemLabel.ToUpperInvariant(),new Vector3(.60f,-.30f,.25f),.08f);
            int slot=index%16;
            if(slot==0)
            {
                int rows=Mathf.Min(4,Mathf.CeilToInt((ChemistryElementLibrary.All.Count-index)/4f));
                sheet=new Texture2D(2400,rows*400,TextureFormat.RGB24,false);
                sheet.SetPixels(Enumerable.Repeat(camera.backgroundColor,2400*rows*400).ToArray());
            }
            Render(600,400,sheet,(slot%4)*600,(sheet.height/400-1-slot/4)*400,null);
            if(Heroes.Contains(record.Symbol))Render(1500,1000,null,0,0,Output+"/"+record.Symbol+"-models.png");
            foreach(Transform child in studio.transform.Cast<Transform>().ToArray())
                if(child.gameObject!=camera.gameObject && child.GetComponent<Light>()==null)UnityEngine.Object.DestroyImmediate(child.gameObject);
            passed+=2;index++;
            if(slot==15 || index==ChemistryElementLibrary.All.Count)
            {
                sheet.Apply();File.WriteAllBytes(Output+"/catalog-"+((index-1)/16+1).ToString("00")+".png",sheet.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(sheet);sheet=null;
            }
            next=EditorApplication.timeSinceStartup+.02;
        }
        catch(Exception error){Debug.LogException(error);File.WriteAllText(Output+"/results.txt","FAIL: "+error);Cleanup();}
    }
    static void Setup()
    {
        Directory.CreateDirectory(Output);index=0;passed=0;
        studio=new GameObject("Element preview studio");studio.transform.position=new Vector3(1000,1000,1000);
        var c=new GameObject("Preview camera");c.transform.SetParent(studio.transform,false);camera=c.AddComponent<Camera>();
        camera.enabled=false;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.075f,.095f,.12f);
        camera.cullingMask=1<<31;camera.orthographic=true;camera.orthographicSize=1.0f;
        c.transform.localPosition=new Vector3(.65f,2.25f,4);c.transform.LookAt(studio.transform.position+new Vector3(0,.52f,0));
        camera.nearClipPlane=.01f;camera.farClipPlane=20;camera.allowHDR=false;camera.allowMSAA=true;
        AddLight(new Vector3(-2,3,3),1.6f,new Color(.87f,.94f,1));
        AddLight(new Vector3(2,2,1),1.2f,new Color(1,.88f,.74f));
        AddLight(new Vector3(0,2,-2),1.8f,new Color(.65f,.85f,1));
    }
    static void AddLight(Vector3 p,float intensity,Color color)
    {
        var go=new GameObject("Studio light");go.transform.SetParent(studio.transform,false);go.transform.localPosition=p;
        var light=go.AddComponent<Light>();light.type=LightType.Point;light.range=12;light.intensity=intensity;light.color=color;light.cullingMask=1<<31;light.shadows=LightShadows.None;
    }
    static void Label(string value,Vector3 p,float size)
    {
        var go=new GameObject("Preview caption");go.layer=31;go.transform.SetParent(studio.transform,false);go.transform.localPosition=p;
        go.transform.rotation=camera.transform.rotation;
        var t=go.AddComponent<TextMeshPro>();t.text=value;t.fontSize=size*10;t.alignment=TextAlignmentOptions.Center;
        t.rectTransform.sizeDelta=new Vector2(1.12f,.18f);t.enableAutoSizing=true;t.fontSizeMin=.35f;t.fontSizeMax=size*10;
        t.color=new Color(.78f,.88f,.91f);t.textWrappingMode=TextWrappingModes.NoWrap;
    }
    static void Render(int w,int h,Texture2D sheet,int x,int y,string file)
    {
        var rt=RenderTexture.GetTemporary(w,h,24);var old=RenderTexture.active;var prior=camera.targetTexture;
        var pixels=new Texture2D(w,h,TextureFormat.RGB24,false);
        try{camera.targetTexture=rt;LabMaterialPreview.RenderCamera(camera);RenderTexture.active=rt;pixels.ReadPixels(new Rect(0,0,w,h),0,0);pixels.Apply();
            if(sheet!=null)sheet.SetPixels(x,y,w,h,pixels.GetPixels());
            if(file!=null)File.WriteAllBytes(file,pixels.EncodeToPNG());}
        finally{camera.targetTexture=prior;RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);UnityEngine.Object.DestroyImmediate(pixels);}
    }
    static void Finish()
    {
        File.WriteAllText(Output+"/results.txt","PASS: "+passed+" imported models; all 118 element selections; shared URP Lit materials; each model below 10000 triangles; both exhibit grab components and tight colliders present. Catalogs require visual review. No device performance or controller test.");
        var manager=UnityEngine.Object.FindAnyObjectByType<ChemistryLabDisplayManager>();
        var samples=manager.GetComponentsInChildren<BoxCollider>().Where(c=>c.name=="Cu_PureForm_Exhibit"||c.name=="Cu_RealWorldItem_Exhibit").ToArray();
        var target=(samples[0].bounds.center+samples[1].bounds.center)*.5f+Vector3.up*.10f;
        camera.orthographic=false;camera.fieldOfView=48;camera.cullingMask=~(1<<31);camera.farClipPlane=100;
        camera.transform.position=target+new Vector3(0,.65f,4.2f);camera.transform.LookAt(target);
        Render(1600,1000,null,0,0,Output+"/in-lab-copper.png");
        Debug.Log("ELEMENT_EXHIBIT_PREVIEW_PASS "+passed);Cleanup();if(Application.isBatchMode)EditorApplication.Exit(0);
    }
    static void Cleanup()
    {
        SessionState.SetBool(Key,false);SessionState.SetInt(LabInputMode.EditorPreferenceKey,SessionState.GetInt(Key+".Mode",0));
        if(studio!=null)UnityEngine.Object.DestroyImmediate(studio);if(sheet!=null)UnityEngine.Object.DestroyImmediate(sheet);
    }
}
