using UnityEngine;

namespace UnityNextLab.Swarm
{
    // Per-particle MonoBehaviour that updates position every frame.
    public class SwarmMono : MonoBehaviour
    {
        private SwarmAgent _agent;

        public void Init(SwarmAgent agent)
        {
            _agent = agent;
            transform.position = SwarmMath.Position(_agent);
        }

        private void Update()
        {
            _agent.Phase += _agent.Speed * Time.deltaTime;
            transform.position = SwarmMath.Position(_agent);
        }
    }
}
