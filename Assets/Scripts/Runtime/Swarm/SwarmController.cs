using TMPro;
using Unity.Burst;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace UnityNextLab.Swarm
{
    public enum SwarmMode { Off, GameObjects, Ecs }

    public class SwarmController : MonoBehaviour
    {
        [SerializeField] private int _count = 5000;
        [SerializeField] private Mesh _mesh;
        [SerializeField] private Material _material;
        [SerializeField] private TMP_Text _label;

        public SwarmMode Mode { get; private set; }
        public float Fps { get; private set; }

        private GameObject _root;
        private EntityManager _em;
        private EntityQuery _query;
        private bool _hasQuery;
        private NativeArray<Matrix4x4> _matrices;
        private float _accum;
        private int _frames;

        private void Start()
        {
            RefreshLabel();
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.mKey.wasPressedThisFrame)
            {
                SetMode((SwarmMode)(((int)Mode + 1) % 3));
            }

            _accum += Time.unscaledDeltaTime;
            _frames++;
            if (_accum >= 0.5f)
            {
                Fps = _frames / _accum;
                _accum = 0f;
                _frames = 0;
                RefreshLabel();
            }

            if (Mode == SwarmMode.Ecs)
                StepEcs(Time.deltaTime);
        }

        private void SetMode(SwarmMode mode)
        {
            Teardown();
            Mode = mode;

            if (Mode == SwarmMode.GameObjects)
                BuildGameObjects();
            else if (Mode == SwarmMode.Ecs)
                BuildEcs();

            _accum = 0f;
            _frames = 0;
            RefreshLabel();
        }

        private static SwarmAgent MakeAgent(int i)
        {
            return new SwarmAgent
            {
                BaseX = (i % 100) * 0.09f + 0.3f,
                BaseZ = (i / 100) * 0.17f + 0.3f,
                Speed = 0.6f + (i % 7) * 0.15f,
                Phase = i * 0.37f
            };
        }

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

        private void BuildEcs()
        {
            _em = World.DefaultGameObjectInjectionWorld.EntityManager;
            var arch = _em.CreateArchetype(typeof(SwarmAgent));
            var entities = new NativeArray<Entity>(_count, Allocator.Temp);
            _em.CreateEntity(arch, entities);

            for (int i = 0; i < _count; i++)
            {
                _em.SetComponentData(entities[i], MakeAgent(i));
            }

            entities.Dispose();
            _query = _em.CreateEntityQuery(typeof(SwarmAgent));
            _hasQuery = true;
            _matrices = new NativeArray<Matrix4x4>(_count, Allocator.Persistent);
        }

        private void StepEcs(float dt)
        {
            var agents = _query.ToComponentDataArray<SwarmAgent>(Allocator.TempJob);
            new MoveJob { Agents = agents, Matrices = _matrices, Dt = dt }
                .Schedule(_count, 256).Complete();
            _query.CopyFromComponentDataArray(agents);
            agents.Dispose();

            var rp = new RenderParams(_material);
            for (int start = 0; start < _count; start += 1023)
            {
                Graphics.RenderMeshInstanced(
                    rp, _mesh, 0, _matrices,
                    Mathf.Min(1023, _count - start), start);
            }
        }

        // Burst-compiled parallel job that advances phase and writes TRS matrices.
        public struct MoveJob : IJobParallelFor
        {
            public NativeArray<SwarmAgent> Agents;
            public NativeArray<Matrix4x4> Matrices;
            public float Dt;

            public void Execute(int i)
            {
                var a = Agents[i];
                a.Phase += a.Speed * Dt;
                Agents[i] = a;
                Matrices[i] = Matrix4x4.TRS(
                    SwarmMath.Position(a),
                    Quaternion.identity,
                    Vector3.one * SwarmMath.Scale);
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

            if (_matrices.IsCreated)
                _matrices.Dispose();
        }

        private void OnDestroy() => Teardown();

        private void RefreshLabel()
        {
            if (!_label) return;

            _label.text =
                $"Swarm: {Mode} ({(Mode == SwarmMode.Off ? 0 : _count)})\n" +
                $"FPS: {Fps:F0} ({(Fps > 0 ? 1000f / Fps : 0f):F1} ms)\n" +
                "M: cycle Off / GameObjects / ECS";
        }
    }
}
