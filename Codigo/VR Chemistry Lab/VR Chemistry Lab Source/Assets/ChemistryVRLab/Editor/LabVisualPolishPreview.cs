using System;
using System.IO;
using System.Linq;
using ChemistryVRLab;
using ChemistryVRLab.Quizzes;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class LabVisualPolishPreview
{
    const string Key="ChemistryVRLab.VisualPolishPreview";
    static double deadline;
    static LabVisualPolishPreview(){EditorApplication.update+=Tick;}
    [MenuItem("Chemistry VR Lab/Preview Whole-Lab Polish %#F8")]
    public static void Run()
    {
        if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play Mode first.");
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        SessionState.SetInt(Key+".PreviousMode",SessionState.GetInt(LabInputMode.EditorPreferenceKey,0));
        SessionState.SetInt(LabInputMode.EditorPreferenceKey,(int)LabControlMode.DesktopPreview);
        EditorSceneManager.OpenScene(LabExpansionBuilder.ScenePath);
        SessionState.SetBool(Key,true);
        EditorApplication.EnterPlaymode();
    }
    static void Tick()
    {
        if(!SessionState.GetBool(Key,false)||!EditorApplication.isPlaying)return;
        var polish=UnityEngine.Object.FindAnyObjectByType<LabVisualPolish>();
        if(polish==null||!polish.Applied){deadline=EditorApplication.timeSinceStartup+2;return;}
        if(EditorApplication.timeSinceStartup<deadline)return;
        SessionState.SetBool(Key,false);
        bool success=false;
        try
        {
            var input=UnityEngine.Object.FindAnyObjectByType<LabInputMode>();
            var room=UnityEngine.Object.FindAnyObjectByType<QuizRoomController>();
            if(input==null||input.ActiveMode!=LabControlMode.DesktopPreview||room==null)throw new Exception("Lab input/quiz setup missing.");
            var trim=polish.transform.Find("08 Lab wayfinding and finish");
            if(trim==null||trim.GetComponentsInChildren<Collider>().Any(c=>c.enabled))throw new Exception("Visual dressing must not add active colliders.");
            if(polish.UpdatedSurfaces==0||polish.UpdatedLights==0)throw new Exception("Visual finish did not match the scene.");
            if(!room.GetComponentsInChildren<QuizAction>().Any())throw new Exception("Quiz menu controls missing.");
            var archive=room.GetComponentInChildren<LabStudyArchive>();
            if(archive==null || Vector3.Distance(archive.transform.position,new Vector3(13.3f,0,4.3f))>.05f || Vector3.Dot(archive.transform.forward,Vector3.right)<.99f)throw new Exception("Archive doorway placement/orientation incorrect.");
            string output="Verification/WholeLabPolish";Directory.CreateDirectory(output);
            var camera=input.DesktopCamera;var pos=camera.transform.position;var rot=camera.transform.rotation;
            try
            {
                Capture(camera,new Vector3(0,2,-1.5f),new Vector3(0,3.3f,6.7f),output+"/01-exhibit.png");
                Capture(camera,new Vector3(0,2,1),new Vector3(0,2.7f,-7.8f),output+"/02-gallery.png");
                Capture(camera,new Vector3(9,2,-2),new Vector3(15,2.7f,0),output+"/03-assessment-entry.png");
                Capture(camera,new Vector3(7,2,4),new Vector3(15,2,2),output+"/05-door-and-archive.png");
                Capture(camera,new Vector3(26,2,-4),new Vector3(26,3.3f,6),output+"/04-assessment.png");
            }
            finally{camera.transform.SetPositionAndRotation(pos,rot);}
            File.WriteAllText(output+"/results.txt","PASS: visual pass applied; "+polish.UpdatedSurfaces+" renderers updated; "+polish.UpdatedLights+" existing lights tuned; no added active colliders; desktop camera and quiz menu present. Screenshots require visual inspection. No headset test performed.");
            Debug.Log("WHOLE_LAB_POLISH_PREVIEW_PASS");
            success=true;
        }
        catch(Exception error){Debug.LogException(error);}
        finally
        {
            SessionState.SetInt(LabInputMode.EditorPreferenceKey,SessionState.GetInt(Key+".PreviousMode",0));
            if(Application.isBatchMode)EditorApplication.Exit(success?0:1);
        }
    }
    static void Capture(Camera camera,Vector3 position,Vector3 target,string path)
    {
        var texture=RenderTexture.GetTemporary(1600,900,24);
        var oldTarget=camera.targetTexture;var oldActive=RenderTexture.active;
        var image=new Texture2D(1600,900,TextureFormat.RGB24,false);
        try
        {
            camera.transform.position=position;camera.transform.LookAt(target);
            camera.targetTexture=texture;LabMaterialPreview.RenderCamera(camera);RenderTexture.active=texture;
            image.ReadPixels(new Rect(0,0,1600,900),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());
        }
        finally{camera.targetTexture=oldTarget;RenderTexture.active=oldActive;RenderTexture.ReleaseTemporary(texture);UnityEngine.Object.Destroy(image);}
    }
}
