using UnityEngine;
using UnityEngine.Rendering;
using System.Runtime.InteropServices;

[ExecuteAlways]
public class DenseGrassRenderer : MonoBehaviour
{
    [Header("Objects")]
    public LayerMask grassOcclusionLayer;
    public MeshFilter terrain;
    public Material grassMaterial;
    public Mesh mesh;
    [Header("Settings")]
    public int instanceCount;
    public int maxAttempts;
    public float minClearance;
    public Vector2 minScale;
    public Vector2 maxScale;
    public float modulateScale;
    public float normalInfluence;

    private GraphicsBuffer commandBuffer;
    private GraphicsBuffer instanceBuffer;
    private RenderParams renderParams;
    private Bounds worldBounds;

    [StructLayout(LayoutKind.Sequential)]
    private struct GrassInstance
    {
        public Vector3 position;
        public Vector3 normal;
        public Vector2 scale;
        public float seed;
        public float modulate;
    }

    void OnEnable()
    {
        GenerateGrass();
        SetupRenderParams();
    }

    void OnDisable()
    {
        commandBuffer?.Release();
        instanceBuffer?.Release();
        commandBuffer = instanceBuffer = null;
    }

    void Update()
    {
        Graphics.RenderMeshIndirect(renderParams, mesh, commandBuffer);
    }

    float snap(float value)
    {
        return Mathf.Floor(value * 16) / 16;
    }

    int GenerateGrass()
    {
        Mesh surface = terrain.sharedMesh;
        Transform transform = terrain.transform;

        if (surface.normals == null || surface.normals.Length == 0)
        {
            surface.RecalculateNormals();
        }

        Vector3[] verts = surface.vertices;
        Vector3[] normals = surface.normals;
        int[] tris = surface.triangles;
        int tricount = tris.Length/3;

        float[] areas = new float[tricount]; // Array of areas. If areas of triangles are [1, 2, 3] respectively, then this array would look like [1, 3, 6]
        float totalArea = 0;

        for (int i = 0; i < tricount; i++) // Using cross product to compute the areas
        {
            Vector3 v1 = transform.TransformPoint(verts[tris[i * 3]]);
            Vector3 v2 = transform.TransformPoint(verts[tris[i * 3 + 1]]);
            Vector3 v3 = transform.TransformPoint(verts[tris[i * 3 + 2]]);

            float area = Vector3.Cross(v2 - v1, v3 - v1).magnitude * 0.5f;

            totalArea += area;
            areas[i] = totalArea;
        }


        int placedInstances = 0;
        int maxAttempts = instanceCount * 4;
        int attempts = 0;
        GrassInstance[] instances = new GrassInstance[instanceCount];
        Physics.queriesHitBackfaces = true;

        while (placedInstances < instanceCount && attempts < maxAttempts)
        {
            attempts += 1;
            
            int triIndex = System.Array.BinarySearch(areas, Random.Range(0f, totalArea));
            if (triIndex < 0)
            {
                triIndex = ~triIndex;
            }
            triIndex = Mathf.Clamp(triIndex, 0, tricount - 1);
            
            int i0 = tris[triIndex * 3];
            int i1 = tris[triIndex * 3 + 1];
            int i2 = tris[triIndex * 3 + 2];

            float r1 = Mathf.Sqrt(Random.value); // Using baryometric coords to get a random point
            float r2 = Random.value;
            float w0 = 1f - r1;
            float w1 = r1 * (1f - r2);
            float w2 = r1 * r2;

            Vector3 pos = transform.TransformPoint(verts[i0] * w0 + verts[i1] * w1 + verts[i2] * w2) + new Vector3(0,0.25f,0);
            Vector3 normal = transform.TransformDirection((normals[i0] * w0 + normals[i1] * w1 + normals[i2] * w2).normalized).normalized;

            if (Physics.Raycast(pos, Vector3.up, out RaycastHit h, minClearance, grassOcclusionLayer))
            {
                continue;
            }


            instances[placedInstances] = new GrassInstance
            {
                position = pos,
                normal = Vector3.Lerp(normal, Vector3.up, normalInfluence),
                scale = new Vector2(Random.Range(minScale.x, maxScale.x), Random.Range(minScale.y, maxScale.y)),
                seed = Random.value,
                modulate = snap(Mathf.PerlinNoise(pos.x * modulateScale, pos.z * modulateScale))
            };
            placedInstances ++;
        }

        if (placedInstances == 0)
        {
            print("No Grass Generated :(");
            return 0;
        }

        Renderer renderer = terrain.GetComponent<Renderer>();
        worldBounds = renderer != null ? renderer.bounds : new Bounds(transform.position, Vector3.one * 1000f);
        worldBounds.Expand(5f);

        int stride = Marshal.SizeOf(typeof(GrassInstance));
        instanceBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, placedInstances, stride);
        instanceBuffer.SetData(instances, 0, 0, placedInstances);

        // Explicitly initialize ALL fields of IndirectDrawIndexedArgs
        commandBuffer = new GraphicsBuffer(GraphicsBuffer.Target.IndirectArguments, 1, GraphicsBuffer.IndirectDrawIndexedArgs.size);
        var commandData = new GraphicsBuffer.IndirectDrawIndexedArgs[1];
        commandData[0].indexCountPerInstance = mesh.GetIndexCount(0);
        print(mesh.GetIndexCount(0));
        commandData[0].instanceCount = (uint)placedInstances;
        commandData[0].startIndex = mesh.GetIndexStart(0);
        commandData[0].baseVertexIndex = mesh.GetBaseVertex(0);
        commandData[0].startInstance = 0;
        commandBuffer.SetData(commandData);

        return placedInstances;
    }
    void SetupRenderParams()
    {
        // Bind buffer directly to the material so URP Render Graph always recognizes it
        grassMaterial.SetBuffer("_GrassInstances", instanceBuffer);

        renderParams = new RenderParams(grassMaterial)
        {
            worldBounds = worldBounds,
            shadowCastingMode = ShadowCastingMode.Off,
            receiveShadows = true
        };
    }
}
