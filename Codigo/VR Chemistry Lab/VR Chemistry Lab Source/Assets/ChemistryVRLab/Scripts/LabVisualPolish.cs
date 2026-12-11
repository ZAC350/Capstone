using System.Collections;
using System.Collections.Generic;
using ChemistryVRLab.Quizzes;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChemistryVRLab
{
    // Additive presentation for the integrated lab only. Scientific colors and interactables are untouched.
    public sealed class LabVisualPolish : MonoBehaviour
    {
        readonly List<Material> owned = new List<Material>();
        readonly Dictionary<Material, Material> surfaces = new Dictionary<Material, Material>();
        Material ink, teal, amber, white;
        public bool Applied { get; private set; }
        public int UpdatedSurfaces { get; private set; }
        public int UpdatedLights { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }
        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "ChemistryVRLab_Expanded") return;
            foreach (var root in scene.GetRootGameObjects())
                if (root.GetComponentInChildren<ChemistryLabDisplayManager>(true) != null && root.GetComponent<LabVisualPolish>() == null)
                    root.AddComponent<LabVisualPolish>();
        }
        IEnumerator Start()
        {
            // Let the existing brightness guard finish its initial stabilization.
            for (int i=0;i<16;i++) yield return null;
            Apply();
        }
        void Apply()
        {
            if (Applied) return;
            ink=Mat(new Color(.065f,.085f,.10f));
            teal=Mat(QuizVisuals.Teal); amber=Mat(QuizVisuals.Amber); white=Mat(QuizVisuals.White);
            TuneArchitecture(transform.Find("00 Architecture"));
            TuneArchitecture(transform.Find("07 Sci-Fi Art Pass"));
            TuneLights();
            var trim=new GameObject("08 Lab wayfinding and finish").transform;
            trim.SetParent(transform,false);
            Header(trim,"Exhibit sign","01 / ELEMENT EXHIBIT", "EXPLORE THE PERIODIC TABLE",QuizVisuals.Teal);
            Header(trim,"Gallery sign","02 / ELEMENT GALLERY", "INSPECT THE ELEMENT MODELS",QuizVisuals.Teal);
            Header(trim,"Quiz entrance sign","03 / ASSESSMENT LAB", "REACTIONS / FORMULAS / ELECTRON SHELLS",QuizVisuals.Amber);
            Header(trim,"Return sign","ELEMENT EXHIBIT", "RETURN TO THE MAIN LAB",QuizVisuals.Teal);
            // Small directories sit outside the central exhibit and the study archive.
            Board(trim,"Main lab directory",new Vector3(-7.3f,2.15f,5.9f),Quaternion.identity,
                "CHEMISTRY / VR LAB", "01  ELEMENT EXHIBIT", "02  ELEMENT GALLERY", "03  ASSESSMENT LAB   >", QuizVisuals.Teal);
            Board(trim,"Assessment directory",new Vector3(35.1f,2.2f,5.8f),Quaternion.identity,
                "03 / ASSESSMENT", "REACTION EXPERIMENTS", "FORMULAS + PERIODIC TABLE", "ELECTRON SHELLS", QuizVisuals.Amber);
            Plate(trim,"Analysis bench west",new Vector3(-10.5f,2.6f,-10.6f),Quaternion.Euler(0,180,0),
                "ANALYSIS BAY 01", "INSTRUMENTS + SAMPLE PREPARATION",QuizVisuals.Teal,3.5f);
            Plate(trim,"Analysis bench east",new Vector3(10.5f,2.6f,-10.6f),Quaternion.Euler(0,180,0),
                "ANALYSIS BAY 02", "INSTRUMENTS + SAMPLE PREPARATION",QuizVisuals.Teal,3.5f);
            // Thin, collider-free lines follow the existing clear route through the doorway.
            Box(trim,"Assessment route",new Vector3(10.7f,.033f,-1.43f),new Vector3(8.4f,.012f,.055f),amber);
            Box(trim,"Assessment route continuation",new Vector3(18.4f,.033f,-1.43f),new Vector3(6.6f,.012f,.055f),amber);
            for(int i=0;i<5;i++) Chevron(trim,new Vector3(7.8f+i*2.8f,.046f,-1.43f));
            FloorLabel(trim,new Vector3(10.7f,.049f,-2.15f),"ASSESSMENT  >",QuizVisuals.Amber);
            FloorLabel(trim,new Vector3(-.1f,.049f,2.5f),"01 / ELEMENT EXHIBIT",QuizVisuals.Teal);
            foreach(float side in new[]{-1f,1f})
            {
                Box(trim,"Exhibit floor guide",new Vector3(side*6.35f,.033f,2.2f),new Vector3(.045f,.012f,6),teal);
                Box(trim,"Assessment wall reveal",new Vector3(26+side*9.8f,3.4f,5.97f),new Vector3(.045f,5.5f,.02f),amber);
            }
            Applied=true;
            Debug.Log("LAB_VISUAL_POLISH_READY surfaces="+UpdatedSurfaces+" lights="+UpdatedLights);
        }
        void TuneArchitecture(Transform root)
        {
            if(root==null)return;
            foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                // Keep signs, interactable models, floor geometry and all textures in their existing locations.
                if(renderer.GetComponent<TMP_Text>()!=null)continue;
                var mats=renderer.sharedMaterials;
                bool changed=false;
                for(int i=0;i<mats.Length;i++)
                {
                    var source=mats[i];
                    if(source==null || source.shader==null || source.shader.name!="Universal Render Pipeline/Lit")continue;
                    if(!surfaces.TryGetValue(source,out var copy))
                    {
                        copy=new Material(source); copy.name=source.name+" / cohesive finish";
                        LabMaterials.SetSmoothness(copy,.24f); copy.SetFloat("_Metallic",.12f);
                        // Only named structural palette assets get a color adjustment. Texture maps remain intact.
                        if(source.name.Contains("Pearl alloy"))copy.color=new Color(.70f,.76f,.77f);
                        else if(source.name.Contains("Brushed steel"))copy.color=new Color(.32f,.40f,.43f);
                        else if(source.name.Contains("Graphite structure"))copy.color=new Color(.075f,.105f,.12f);
                        surfaces[source]=copy; owned.Add(copy);
                    }
                    mats[i]=copy;changed=true;
                }
                if(changed){renderer.sharedMaterials=mats;UpdatedSurfaces++;}
            }
        }
        void TuneLights()
        {
            foreach(var light in GetComponentsInChildren<Light>(true))
            {
                switch(light.name)
                {
                    case "Main west fill": case "Main east fill":
                        light.color=new Color(.78f,.89f,.94f);light.intensity=.60f;break;
                    case "Gallery fill":
                        light.color=new Color(.91f,.94f,1);light.intensity=.66f;break;
                    case "Quiz soft task fill":
                        light.color=new Color(1,.94f,.84f);light.intensity=.72f;break;
                    default:continue;
                }
                light.shadows=LightShadows.None;UpdatedLights++;
            }
        }
        void Header(Transform parent,string oldName,string title,string subtitle,Color accent)
        {
            TextMeshPro old=null;
            foreach(var text in GetComponentsInChildren<TextMeshPro>(true))if(text.name==oldName){old=text;break;}
            if(old==null)return;
            old.text=title;old.color=QuizVisuals.White;old.fontStyle=FontStyles.Normal;
            old.textWrappingMode=TextWrappingModes.NoWrap;
            var mount=new GameObject(oldName+" / mount").transform;
            mount.SetParent(parent,false);mount.SetPositionAndRotation(old.transform.position,old.transform.rotation);
            float width=old.rectTransform.rect.width+.35f;
            Box(mount,"Sign backplate",new Vector3(0,-.15f,.08f),new Vector3(width,1.12f,.10f),ink);
            Box(mount,"Zone accent",new Vector3(-width*.5f+.045f,-.15f,.015f),new Vector3(.055f,1.02f,.025f),accent==QuizVisuals.Amber?amber:teal);
            Text(mount,subtitle,new Vector3(0,-.48f,-.01f),new Vector2(width-.4f,.24f),1.3f,accent);
        }
        void Board(Transform parent,string name,Vector3 position,Quaternion rotation,string title,string a,string b,string c,Color color)
        {
            var root=new GameObject(name).transform;root.SetParent(parent,false);root.localPosition=position;root.localRotation=rotation;
            Box(root,"Directory housing",Vector3.zero,new Vector3(3.4f,1.7f,.12f),ink);
            Box(root,"Directory accent",new Vector3(-1.65f,0,-.08f),new Vector3(.045f,1.55f,.025f),color==QuizVisuals.Amber?amber:teal);
            Text(root,title,new Vector3(0,.55f,-.08f),new Vector2(3,.25f),1.35f,color);
            Text(root,a,new Vector3(0,.13f,-.08f),new Vector2(3,.25f),1.35f,QuizVisuals.White);
            Text(root,b,new Vector3(0,-.21f,-.08f),new Vector2(3,.25f),1.35f,QuizVisuals.White);
            Text(root,c,new Vector3(0,-.55f,-.08f),new Vector2(3,.25f),1.35f,QuizVisuals.White);
        }
        void Plate(Transform parent,string name,Vector3 position,Quaternion rotation,string title,string sub,Color color,float width)
        {
            var root=new GameObject(name).transform;root.SetParent(parent,false);root.localPosition=position;root.localRotation=rotation;
            Box(root,"Station plate",Vector3.zero,new Vector3(width,.72f,.08f),ink);
            Box(root,"Station accent",new Vector3(-width*.5f+.03f,0,-.05f),new Vector3(.04f,.64f,.02f),teal);
            Text(root,title,new Vector3(0,.14f,-.06f),new Vector2(width-.3f,.28f),1.6f,color);
            Text(root,sub,new Vector3(0,-.19f,-.06f),new Vector2(width-.3f,.19f),.95f,QuizVisuals.White);
        }
        void FloorLabel(Transform parent,Vector3 position,string value,Color color)
        {
            var text=Text(parent,value,position,new Vector2(4,.35f),1.8f,color);
            text.transform.localRotation=Quaternion.Euler(90,0,0);
        }
        void Chevron(Transform parent,Vector3 position)
        {
            foreach(float sign in new[]{-1f,1f})
            {
                var go=Box(parent,"Route chevron",position+new Vector3(-.1f,0,sign*.1f),new Vector3(.3f,.012f,.035f),amber);
                go.transform.localRotation=Quaternion.Euler(0,sign*45,0);
            }
        }
        TextMeshPro Text(Transform parent,string value,Vector3 position,Vector2 size,float font,Color color)
        {
            var text=QuizVisuals.Text(parent,value,value,position,size,font,color);
            text.textWrappingMode=TextWrappingModes.NoWrap;text.fontSizeMin=font*.6f;return text;
        }
        GameObject Box(Transform parent,string name,Vector3 position,Vector3 size,Material material)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(parent,false);
            go.transform.localPosition=position;go.transform.localScale=size;
            go.GetComponent<Collider>().enabled=false;go.GetComponent<Renderer>().sharedMaterial=material;return go;
        }
        Material Mat(Color color){var mat=QuizVisuals.Material(color);owned.Add(mat);return mat;}
        void OnDestroy(){foreach(var material in owned)if(material!=null)Destroy(material);}
    }
}
