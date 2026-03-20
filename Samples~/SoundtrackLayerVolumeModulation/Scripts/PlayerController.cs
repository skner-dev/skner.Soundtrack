using UnityEngine;

namespace skner.Soundtrack.Samples.SoundtrackLayerVolumeModulation
{
    public class PlayerController : MonoBehaviour
    {

        [SerializeField] private float _moveSpeed = 1f;

        private Rigidbody2D _rigidbody;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                _rigidbody.AddForce(Vector2.right * _moveSpeed);
            }

            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                _rigidbody.AddForce(Vector2.left * _moveSpeed);
            }
        }

    }
}