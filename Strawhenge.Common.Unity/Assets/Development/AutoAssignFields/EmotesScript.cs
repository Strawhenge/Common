using Strawhenge.Common.Unity.Logging;
using UnityEngine;

namespace Development.AutoAssignFields
{
    public class EmotesScript : MonoBehaviour
    {
        [SerializeField] Rigidbody _rigidbody;
        [SerializeField] InventoryScript _inventory;
        [SerializeField] LoggerScript _logger;
    }
}