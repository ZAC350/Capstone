using System.Collections.Generic;
using ChemistryVRLab.Quizzes;
using UnityEngine;

// Scene-local scenery. The login stays stationary; only the exhibit models rotate.
public sealed class LoginLabEnvironment : MonoBehaviour
{
    readonly List<Material> materials = new List<Material>();
    Transform atom;
    Transform molecule;
    Material metal, pearl, dark, teal, white, amber, coral;

    public void Build(Transform panel)
    {
        transform.SetPositionAndRotation(panel.position, panel.rotation);
        metal = Make(new Color(.29f,.34f,.36f));
        pearl = Make(new Color(.69f,.73f,.74f));
        dark = Make(new Color(.065f,.085f,.10f));
        teal = Make(QuizVisuals.Teal, true);
        white = Make(QuizVisuals.White, true);
        amber = Make(QuizVisuals.Amber, true);
        coral = Make(new Color(.85f,.24f,.18f));
        float floor = -panel.position.y;
        Box("Arrival bay floor", new Vector3(0,floor-.08f,1), new Vector3(9,.16f,10), metal);
        for (int i = -4; i <= 4; i++)
        {
            Box("Floor joint", new Vector3(i,floor+.004f,1), new Vector3(.012f,.008f,10), dark);
            Box("Floor joint", new Vector3(0,floor+.005f,i), new Vector3(9,.008f,.012f), dark);
        }
        Box("Rear wall", new Vector3(0,floor+2.2f,3.8f), new Vector3(9,4.4f,.18f), pearl);
        Box("Ceiling", new Vector3(0,floor+4.4f,1), new Vector3(9,.12f,10), dark);
        foreach (float side in new[] { -1f, 1f })
        {
            Box("Side wall", new Vector3(side*4.4f,floor+2.2f,1), new Vector3(.18f,4.4f,10), pearl);
            Box("Aisle light", new Vector3(side*1.18f,floor+.014f,.4f), new Vector3(.035f,.015f,6.2f), teal);
            Box("Rear service panel", new Vector3(side*2.7f,floor+1.8f,3.67f), new Vector3(2.6f,3.4f,.12f), metal);
            Box("Structural rib", new Vector3(side*3.9f,floor+2.2f,3.45f), new Vector3(.18f,4.4f,.32f), dark);
            Box("Rib light", new Vector3(side*3.9f,floor+2.3f,3.27f), new Vector3(.045f,3.2f,.025f), teal);
            Box("Ceiling strip", new Vector3(side*2.1f,floor+4.3f,.6f), new Vector3(.10f,.035f,6), white);
            for (int bay = -1; bay <= 1; bay++)
            {
                Box("Wall rib", new Vector3(side*4.27f,floor+2.2f,bay*2.4f), new Vector3(.22f,4.4f,.18f), metal);
                Box("Wall base panel", new Vector3(side*4.27f,floor+.55f,bay*2.4f), new Vector3(.16f,1.1f,2.1f), dark);
                Box("Wall running light", new Vector3(side*4.16f,floor+1.16f,bay*2.4f), new Vector3(.025f,.025f,2.1f), teal);
            }
            for (int j = 0; j < 4; j++)
                Box("Equipment vent", new Vector3(side*2.7f,floor+.6f+j*.11f,3.59f), new Vector3(1.6f,.035f,.035f), dark);
        }
        Box("Lab door", new Vector3(0,floor+1.65f,3.64f), new Vector3(2.2f,3.3f,.16f), dark);
        foreach (float side in new[] { -1f, 1f })
        {
            Box("Door leaf", new Vector3(side*.54f,floor+1.65f,3.53f), new Vector3(1.04f,3.2f,.09f), metal);
            Box("Door light", new Vector3(side*1.16f,floor+1.7f,3.48f), new Vector3(.035f,3.1f,.04f), amber);
        }
        Sign("Bay sign", "00 / ARRIVAL BAY", new Vector3(0,floor+3.78f,3.42f), new Vector2(5,.35f), 3, QuizVisuals.Ink);
        // A shallow metal housing gives the world-space interface physical depth.
        Box("Terminal body", new Vector3(0,0,.10f), new Vector3(1.92f,1.88f,.17f), dark);
        foreach (float side in new[] { -1f, 1f })
        {
            Box("Terminal side rail", new Vector3(side*.95f,0,.015f), new Vector3(.085f,1.91f,.24f), metal);
            Box("Terminal edge light", new Vector3(side*.95f,0,-.111f), new Vector3(.018f,1.60f,.012f), teal);
            Box("Terminal upper lower rail", new Vector3(0,side*.94f,.015f), new Vector3(1.98f,.085f,.24f), metal);
            for (int j = -1; j <= 1; j+=2)
                Shape("Fastener", new Vector3(side*.95f,j*.88f,-.115f), Vector3.one*.026f, dark, PrimitiveType.Sphere);
        }
        Box("Console neck", new Vector3(0,(floor-.94f)*.5f,.17f), new Vector3(.38f,Mathf.Max(.1f,-floor-.94f),.38f), metal);
        Box("Console foot", new Vector3(0,floor+.08f,.12f), new Vector3(1.4f,.16f,.9f), dark);
        Box("Console foot light", new Vector3(0,floor+.17f,-.30f), new Vector3(1.15f,.025f,.025f), teal);
        Display(-2.25f, floor, "01 / ATOM", true);
        Display(2.25f, floor, "02 / H2O", false);
        var fill = new GameObject("Arrival bay fill").AddComponent<Light>();
        fill.transform.SetParent(transform, false);
        fill.transform.localPosition = new Vector3(0,2,-1);
        fill.type = LightType.Point; fill.range = 10; fill.intensity = 1.6f;
        fill.color = new Color(.75f,.88f,1); fill.shadows = LightShadows.None;
    }

    void Display(float x, float floor, string title, bool atomic)
    {
        Box("Exhibit plinth", new Vector3(x,floor+.44f,.75f), new Vector3(1.12f,.88f,1.05f), dark);
        Box("Exhibit cap", new Vector3(x,floor+.91f,.75f), new Vector3(1.22f,.08f,1.15f), metal);
        Box("Exhibit light", new Vector3(x,floor+.96f,.19f), new Vector3(1.12f,.02f,.025f), teal);
        Sign("Exhibit caption", title, new Vector3(x,floor+.69f,.21f), new Vector2(1.05f,.22f), 1.5f, QuizVisuals.White);
        var model = new GameObject(atomic ? "Atomic exhibit" : "Water molecule exhibit").transform;
        model.SetParent(transform, false); model.localPosition = new Vector3(x,floor+1.65f,.75f);
        if (atomic)
        {
            atom = model;
            Sphere(model, Vector3.zero, .19f, coral);
            Sphere(model, new Vector3(.10f,.08f,.02f), .12f, pearl);
            Sphere(model, new Vector3(-.10f,-.06f,.04f), .12f, pearl);
            for (int i=0;i<3;i++)
            {
                var orbit = new GameObject("Electron orbit").transform;
                orbit.SetParent(model,false); orbit.localRotation = Quaternion.Euler(25+i*55,i*60,20);
                Ring(orbit,.48f);
                Sphere(orbit, new Vector3(.48f,0,0), .065f, teal);
            }
        }
        else
        {
            molecule = model;
            Sphere(model, Vector3.zero,.23f,coral);
            Vector3 a = new Vector3(-.38f,-.28f,0), b = new Vector3(.38f,-.28f,0);
            Bond(model,a); Bond(model,b);
            Sphere(model,a,.15f,pearl); Sphere(model,b,.15f,pearl);
        }
        Sign("Specimen label", atomic ? "ATOM" : "H2O", new Vector3(x,floor+2.42f,.75f), new Vector2(1.5f,.25f), 1.3f, QuizVisuals.Teal);
    }

    void Bond(Transform parent, Vector3 end)
    {
        var bond = Shape("Bond", end*.5f, new Vector3(.07f,end.magnitude*.5f,.07f), metal, PrimitiveType.Cylinder, parent);
        bond.transform.localRotation = Quaternion.FromToRotation(Vector3.up,end.normalized);
    }
    void Sphere(Transform parent, Vector3 position, float radius, Material material) =>
        Shape("Model sphere",position,Vector3.one*radius*2,material,PrimitiveType.Sphere,parent);
    void Ring(Transform parent, float radius)
    {
        var line = new GameObject("Orbit").AddComponent<LineRenderer>();
        line.transform.SetParent(parent,false); line.useWorldSpace=false;
        line.sharedMaterial=teal; line.widthMultiplier=.012f; line.loop=true; line.positionCount=64;
        for(int i=0;i<64;i++) {float angle=i*Mathf.PI*2/64;line.SetPosition(i,new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)*radius);}
    }
    void Sign(string name, string text, Vector3 position, Vector2 size, float font, Color color) =>
        QuizVisuals.Text(transform,name,text,position,size,font,color);
    void Box(string name, Vector3 position, Vector3 size, Material material) => Shape(name,position,size,material);
    GameObject Shape(string name, Vector3 position, Vector3 size, Material material, PrimitiveType type=PrimitiveType.Cube, Transform parent=null)
    {
        var go=GameObject.CreatePrimitive(type); go.name=name;
        go.transform.SetParent(parent!=null?parent:transform,false);
        go.transform.localPosition=position; go.transform.localScale=size;
        go.GetComponent<Collider>().enabled=false;
        go.GetComponent<Renderer>().sharedMaterial=material;
        return go;
    }
    Material Make(Color color, bool unlit=false)
    {
        var material=QuizVisuals.Material(color,unlit); materials.Add(material); return material;
    }
    void Update()
    {
        if(atom!=null) atom.Rotate(Vector3.up,12*Time.deltaTime,Space.Self);
        if(molecule!=null) molecule.Rotate(Vector3.up,8*Time.deltaTime,Space.Self);
    }
    void OnDestroy() { foreach(var material in materials) if(material!=null) Destroy(material); }
}
