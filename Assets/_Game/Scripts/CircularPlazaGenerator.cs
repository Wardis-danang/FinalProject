using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

[DisallowMultipleComponent]
public class CircularPlazaGenerator : MonoBehaviour
{
    public Material stoneMaterial;
    public Material groutMaterial;
    [Min(1f)] public float radius = 6f;
    [Min(0f)] public float centerRadius = 1.2f;
    [Range(3, 24)] public int rings = 10;
    [Min(0.15f)] public float stoneWidth = 0.48f;
    [Range(0.005f, 0.06f)] public float gap = 0.015f;
    [Range(0.04f, 0.25f)] public float thickness = 0.10f;
    [Range(0.005f, 0.025f)] public float bevel = 0.012f;
    [Range(0f, 0.02f)] public float heightVariation = 0.008f;
    [Range(0f, 0.5f)] public float shadeVariation = 0.20f;
    [Min(0.1f)] public float textureMeters = 2f;
    public Terrain terrain;
    public float surfaceOffset = 0.04f;
    public int seed = 42;
    const string ChildName = "Generated_Plaza";
    readonly List<Vector3> vertices = new List<Vector3>();
    readonly List<Vector2> uv = new List<Vector2>();
    readonly List<Color> colors = new List<Color>();
    readonly List<int>[] triangles = {new List<int>(),new List<int>(),new List<int>(),new List<int>(),new List<int>(),new List<int>()};

#if UNITY_EDITOR
    [ContextMenu("Generate Plaza")]
    public void Generate()
    {
        if (Application.isPlaying) return;
        if (!stoneMaterial || centerRadius >= radius - 0.3f || gap >= (radius-centerRadius)/rings * 0.5f)
        { Debug.LogWarning("Assign a stone material and check radius/gap settings.", this); return; }
        vertices.Clear(); uv.Clear(); colors.Clear(); foreach(var t in triangles) t.Clear();
        var random = new System.Random(seed);
        float y = surfaceOffset;
        if (terrain) y += transform.InverseTransformPoint(new Vector3(transform.position.x, terrain.SampleHeight(transform.position)+terrain.transform.position.y, transform.position.z)).y;
        // Continuous grout disk, slightly beneath the stones.
        int segments = 128;
        for(int i=0;i<segments;i++)
        {
            float a=2*Mathf.PI*i/segments, b=2*Mathf.PI*(i+1)/segments;
            Face(new Vector3(0,y-0.025f,0), Polar(radius,a,y-0.025f), Polar(radius,b,y-0.025f), 5, Color.white, true);
        }
        float step = (radius-centerRadius)/rings;
        int count=0;
        for(int r=0;r<rings;r++)
        {
            float inner=centerRadius+r*step, outer=inner+step;
            int n=Mathf.Max(6,Mathf.RoundToInt(2*Mathf.PI*(inner+outer)*0.5f/stoneWidth));
            if(r==rings-1) n=Mathf.Max(6,Mathf.RoundToInt(n*0.85f));
            float da=2*Mathf.PI/n;
            float phase=(r%2)*da*0.5f;
            for(int j=0;j<n;j++)
            {
                float a=phase+j*da, b=a+da;
                float top=y+((float)random.NextDouble()*2-1)*heightVariation;
                int slot=random.Next(0,5);
                Stone(inner+gap/2,outer-gap/2,a,b,top,slot);
                count++;
            }
        }
        // Pave the center as well so the well can be positioned freely.
        if(centerRadius>0.08f)
        {
            int n=Mathf.Max(8,Mathf.CeilToInt(2*Mathf.PI*centerRadius/stoneWidth));
            for(int j=0;j<n;j++) Stone(0.025f,centerRadius-gap/2,2*Mathf.PI*j/n,2*Mathf.PI*(j+1)/n,y,random.Next(0,5));
        }
        string folder="Assets/_Game/GeneratedPlazas";
        System.IO.Directory.CreateDirectory(folder);
        AssetDatabase.Refresh();
        string path=AssetDatabase.GenerateUniqueAssetPath(folder+"/Plaza.asset");
        var mesh=new Mesh {name="Circular Plaza Mesh",indexFormat=IndexFormat.UInt32};
        mesh.SetVertices(vertices); mesh.SetUVs(0,uv); mesh.SetColors(colors); mesh.subMeshCount=6;
        for(int i=0;i<6;i++) mesh.SetTriangles(triangles[i],i);
        mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds();
        AssetDatabase.CreateAsset(mesh,path);
        var mats=new Material[6];
        for(int i=0;i<5;i++)
        {
            var m=new Material(stoneMaterial); m.name="Stone Shade "+i;
            if(m.HasProperty("_BaseColor")) { Color c=m.GetColor("_BaseColor"); float v=1f-shadeVariation+shadeVariation*i/4f; m.SetColor("_BaseColor",new Color(c.r*v,c.g*v,c.b*v,c.a)); }
            AssetDatabase.AddObjectToAsset(m,mesh); mats[i]=m;
        }
        mats[5]=groutMaterial;
        if(!mats[5]) { var m=new Material(stoneMaterial); m.name="Dark Joints"; if(m.HasProperty("_BaseColor")) m.SetColor("_BaseColor",new Color(.32f,.29f,.24f)); AssetDatabase.AddObjectToAsset(m,mesh); mats[5]=m; }
        AssetDatabase.SaveAssets();
        int undo=Undo.GetCurrentGroup(); Undo.SetCurrentGroupName("Generate Circular Plaza");
        var old=transform.Find(ChildName); if(old) Undo.DestroyObjectImmediate(old.gameObject);
        var root=new GameObject(ChildName); Undo.RegisterCreatedObjectUndo(root,"Generate Circular Plaza"); Undo.SetTransformParent(root.transform,transform,"Parent Plaza"); root.transform.localPosition=Vector3.zero; root.transform.localRotation=Quaternion.identity; root.transform.localScale=Vector3.one;
        root.AddComponent<MeshFilter>().sharedMesh=mesh; root.AddComponent<MeshRenderer>().sharedMaterials=mats;
        // A single smooth collider instead of hundreds of individual stone colliders.
        var collision=new Mesh {name="Plaza Walkable Surface"};
        var cv=new List<Vector3>{new Vector3(0,y,0)}; var ct=new List<int>();
        for(int i=0;i<segments;i++) cv.Add(Polar(radius,2*Mathf.PI*i/segments,y));
        for(int i=0;i<segments;i++){ct.Add(0);ct.Add(1+(i+1)%segments);ct.Add(1+i);}
        collision.SetVertices(cv);collision.SetTriangles(ct,0);collision.RecalculateNormals();collision.RecalculateBounds();
        AssetDatabase.AddObjectToAsset(collision,mesh);AssetDatabase.SaveAssets();
        root.AddComponent<MeshCollider>().sharedMesh=collision;
        Undo.CollapseUndoOperations(undo); EditorSceneManager.MarkSceneDirty(gameObject.scene);
        Debug.Log("Plaza generated: "+count+" ring stones. Save your scene.",this);
    }
    [ContextMenu("Remove Generated Plaza")]
    public void RemovePlaza(){if(Application.isPlaying)return;var old=transform.Find(ChildName);if(old){Undo.DestroyObjectImmediate(old.gameObject);EditorSceneManager.MarkSceneDirty(gameObject.scene);}}
#endif
    Vector3 Polar(float r,float a,float y){return new Vector3(r*Mathf.Cos(a),y,r*Mathf.Sin(a));}
    void Stone(float ri,float ro,float a,float b,float y,int slot)
    {
        float mid=Mathf.Max(.1f,(ri+ro)*.5f), angularGap=gap/(2*mid);a+=angularGap;b-=angularGap;if(b<=a)return;
        float v=Mathf.Min(bevel,(ro-ri)*.2f);float d=Mathf.Min(v/mid,(b-a)*.18f);
        // Wedge-shaped stones with bevels and independent UV coordinates in meters.
        Vector3[] top={Polar(ri+v,a+d,y),Polar(ro-v,a+d,y),Polar(ro-v,b-d,y),Polar(ri+v,b-d,y)};
        Vector3[] shoulder={Polar(ri,a,y-v),Polar(ro,a,y-v),Polar(ro,b,y-v),Polar(ri,b,y-v)};
        Vector3[] bottom=new Vector3[4];for(int i=0;i<4;i++){bottom[i]=shoulder[i];bottom[i].y=y-thickness;}
        Quad(top[0],top[1],top[2],top[3],slot,true);
        for(int i=0;i<4;i++){int j=(i+1)%4;Quad(top[i],top[j],shoulder[j],shoulder[i],slot,false);Quad(shoulder[i],shoulder[j],bottom[j],bottom[i],slot,false);}
    }
    void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int slot,bool up){Face(a,b,c,slot,Color.white,up);Face(a,c,d,slot,Color.white,up);}
    void Face(Vector3 a,Vector3 b,Vector3 c,int slot,Color color,bool up)
    {
        if(up && Vector3.Cross(b-a,c-a).y<0){var tmp=b;b=c;c=tmp;}
        // Side faces follow the outward winding of the wedge.
        int k=vertices.Count;vertices.Add(a);vertices.Add(b);vertices.Add(c);
        Vector3 normal=Vector3.Cross(b-a,c-a).normalized;
        foreach(var p in new[]{a,b,c}){uv.Add(Mathf.Abs(normal.y)>.35f?new Vector2(p.x,p.z)/textureMeters:new Vector2(Vector3.Dot(p,new Vector3(normal.z,0,-normal.x)),p.y)/textureMeters);colors.Add(color);}
        triangles[slot].Add(k);triangles[slot].Add(k+1);triangles[slot].Add(k+2);
    }
}
#if UNITY_EDITOR
[CustomEditor(typeof(CircularPlazaGenerator))]
public class CircularPlazaGeneratorEditor : Editor
{
    public override void OnInspectorGUI(){DrawDefaultInspector();var g=(CircularPlazaGenerator)target;EditorGUILayout.HelpBox("Assign a URP stone material. Keep the plaza root scale at (1,1,1). Generate saves a mesh asset and replaces only Generated_Plaza.",MessageType.Info);using(new EditorGUI.DisabledScope(Application.isPlaying)){if(GUILayout.Button("Generate / Rebuild Plaza",GUILayout.Height(34)))g.Generate();if(GUILayout.Button("Remove Generated Plaza"))g.RemovePlaza();}}
}
#endif
