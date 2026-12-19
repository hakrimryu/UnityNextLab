using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace UnityNextLab.Swarm;

// Each mode changes ONE thing so the FPS numbers can be compared fairly:
//   GameObjects: one MeshRenderer + one Update() per agent, drawn one by one.
//   Instanced:   plain managed array, one main-thread loop, drawn with GPU instancing.
//   Ecs:         ECS component data, Burst-compiled parallel IJobChunk, drawn with the same instancing.
// Instanced vs GameObjects isolates instancing; Ecs vs Instanced isolates Burst + parallel jobs + data layout.
public enum SwarmMode { Off, GameObjects, Instanced, Ecs }

public class SwarmController : MonoBehaviour
{
    [SerializeField] private int _count = 5000;
    [SerializeField] private Mesh _mesh;
    [SerializeField] private Material _material;

    private const int InstanceBatch = 1023; // RenderMeshInstanced limit per call

    public SwarmMode Mode { get; private set; }
    public float Fps { get; private set; }
    public int Count => _count;

    private GameObject _root;
    private SwarmAgent[] _agents;
    private EntityManager _em;
    private EntityQuery _query;
    private bool _hasQuery;
    private NativeArray<Matrix4x4> _matrices;
    private float _accum;
    private int _frames;

    private void Update()
    {
        _accum += Time.unscaledDeltaTime;
        _frames++;
        if (_accum >= 0.5f)
        {
            Fps = _frames / _accum;
            _accum = 0f;
            _frames = 0;
        }

        switch (Mode)
        {
            case SwarmMode.Instanced:
                StepInstanced(Time.deltaTime);
                break;
            case SwarmMode.Ecs:
                StepEcs(Time.deltaTime);
                break;
        }
    }

    public void SetMode(SwarmMode mode)
    {
        if (mode == Mode) return;

        Teardown();
        Mode = mode;

        switch (Mode)
        {
            case SwarmMode.GameObjects: BuildGameObjects(); break;
            case SwarmMode.Instanced: BuildInstanced(); break;
            case SwarmMode.Ecs: BuildEcs(); break;
        }

        _accum = 0f;
        _frames = 0;
    }

    // Rebuilds the running mode with a different agent count.
    public void SetCount(int count)
    {
        if (count == _count) return;

        var mode = Mode;
        SetMode(SwarmMode.Off);
        _count = count;
        SetMode(mode);
    }

    private static SwarmAgent MakeAgent(int i) => new()
    {
        BaseX = (i % 100) * 0.09f + 0.3f,
        BaseZ = (i / 100) * 0.17f + 0.3f,
        Speed = 0.6f + (i % 7) * 0.15f,
        Phase = i * 0.37f
    };

    private void BuildGameObjects()
    {
        _root = new GameObject("SwarmRoot");
        for (int i = 0; i < _count; i++)
        {
            var go = new GameObject("S");
            go.transform.SetParent(_root.transform, false);
            go.transform.localScale = Vector3.one * SwarmMath.Scale;
            go.AddComponent<MeshFilter>().sharedMesh = _mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = _material;
            go.AddComponent<SwarmMono>().Init(MakeAgent(i));
        }
    }

    private void BuildInstanced()
    {
        _agents = new SwarmAgent[_count];
        for (int i = 0; i < _count; i++)
            _agents[i] = MakeAgent(i);

        _matrices = new NativeArray<Matrix4x4>(_count, Allocator.Persistent);
    }

    private void StepInstanced(float dt)
    {
        for (int i = 0; i < _count; i++)
        {
            ref var a = ref _agents[i];
            a.Phase += a.Speed * dt;
            _matrices[i] = SwarmMath.Matrix(a);
        }

        DrawInstanced();
    }

    private void BuildEcs()
    {
        _em = World.DefaultGameObjectInjectionWorld.EntityManager;
        var arch = _em.CreateArchetype(typeof(SwarmAgent));
        using (var entities = new NativeArray<Entity>(_count, Allocator.Temp))
        {
            _em.CreateEntity(arch, entities);
            for (int i = 0; i < _count; i++)
                _em.SetComponentData(entities[i], MakeAgent(i));
        }

        _query = _em.CreateEntityQuery(typeof(SwarmAgent));
        _hasQuery = true;
        _matrices = new NativeArray<Matrix4x4>(_count, Allocator.Persistent);
    }

    private void StepEcs(float dt)
    {
        // The job works on the chunk memory in place: no copy of the agent data in or out.
        var baseIndices = _query.CalculateBaseEntityIndexArray(Allocator.TempJob);
        var job = new MoveChunkJob
        {
            AgentHandle = _em.GetComponentTypeHandle<SwarmAgent>(false),
            BaseIndices = baseIndices,
            Matrices = _matrices,
            Dt = dt
        };
        job.ScheduleParallel(_query, default).Complete();
        baseIndices.Dispose();

        DrawInstanced();
    }

    private void DrawInstanced()
    {
        var rp = new RenderParams(_material);
        for (int start = 0; start < _count; start += InstanceBatch)
            Graphics.RenderMeshInstanced(rp, _mesh, 0, _matrices, Mathf.Min(InstanceBatch, _count - start), start);
    }

    // Burst-compiled parallel job: advances the phase and writes the TRS matrix of every agent in a chunk.
    [BurstCompile]
    public struct MoveChunkJob : IJobChunk
    {
        public ComponentTypeHandle<SwarmAgent> AgentHandle;
        [ReadOnly] public NativeArray<int> BaseIndices;
        [NativeDisableParallelForRestriction] public NativeArray<Matrix4x4> Matrices;
        public float Dt;

        public void Execute(in ArchetypeChunk chunk, int unfilteredChunkIndex, bool useEnabledMask, in v128 chunkEnabledMask)
        {
            var agents = chunk.GetNativeArray(ref AgentHandle);
            int first = BaseIndices[unfilteredChunkIndex];
            for (int i = 0; i < chunk.Count; i++)
            {
                var a = agents[i];
                a.Phase += a.Speed * Dt;
                agents[i] = a;
                Matrices[first + i] = SwarmMath.Matrix(a);
            }
        }
    }

    private void Teardown()
    {
        if (_root)
        {
            Destroy(_root);
            _root = null;
        }

        if (_hasQuery)
        {
            _em.DestroyEntity(_query);
            _hasQuery = false;
        }

        _agents = null;

        if (_matrices.IsCreated)
            _matrices.Dispose();
    }

    private void OnDestroy() => Teardown();
}
