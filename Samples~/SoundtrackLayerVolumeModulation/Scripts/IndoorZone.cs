using UnityEngine;
using UnityEngine.Events;

namespace skner.Soundtrack.Samples.SoundtrackLayerVolumeModulation
{
    [RequireComponent(typeof(Collider2D))]
    public class IndoorZone : MonoBehaviour
    {

        [SerializeField] private UnityEvent OnEnter;
        [SerializeField] private UnityEvent OnExit;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            OnEnter?.Invoke();
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            OnExit?.Invoke();
        }

    }
}
