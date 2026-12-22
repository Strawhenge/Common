using Strawhenge.Common.Unity.Logging;
using UnityEngine;

namespace Development.AutoAssignFields
{
    public class PlayerScript : MonoBehaviour
    {
        [SerializeField] Rigidbody _rigidbody;
        [SerializeField] EmotesScript _emotes;
        [SerializeField] InventoryScript _inventory;
        [SerializeField] LoggerScript _logger;
        [SerializeField] Transform _root;
    }
}