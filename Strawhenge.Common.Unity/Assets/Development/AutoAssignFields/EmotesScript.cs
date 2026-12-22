using Strawhenge.Common.Unity;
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