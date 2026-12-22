using UnityEngine;
using UnityEngine.AI;

namespace Development.NavMeshAreaMask
{
    public class SetNavMeshAreaMaskScript : MonoBehaviour
    {
        [SerializeField] Strawhenge.Common.Unity.Serialization.NavMeshAreaMask _areaMask;

        NavMeshAgent _navMeshAgent;

        void Awake()
        {
            _navMeshAgent = GetComponent<NavMeshAgent>();
        }

        void Update()
        {
            _navMeshAgent.areaMask = _areaMask.Value;
        }
    }
}