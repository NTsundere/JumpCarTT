using System.Collections;
using UnityEngine;

namespace Car
{
    public class CarJumper : MonoBehaviour
    {
        [SerializeField] private float _force = 350;

        private Rigidbody2D _carRigidBody;
        private CarAudio _carAudio;

        private float _bigJumpTimer = 0.3f;
        private float _countJumpTimer = 0f;

        private bool _canInput = false;
        private bool _canJump = false;

        private void Start()
        {
            _carRigidBody = GetComponent<Rigidbody2D>();
            _carAudio = GetComponentInChildren<CarAudio>();

            UINotifications.GameStarted += StartInputHandling;
        }

        private void OnDestroy()
        {
            UINotifications.GameStarted -= StartInputHandling;
        }

        private void StartInputHandling()
        {
            StartCoroutine(WaitForInput());
        }

        private IEnumerator WaitForInput()
        {
            float progress = 0f;

            while (progress <= 0.5f)
            {
                progress += Time.deltaTime;
                yield return null;
            }

            progress = 0f;

            _canInput = true;
        }

        private void Update()
        {
            if (Input.GetKey(KeyCode.Mouse0) && _canInput)
            {
                _countJumpTimer += Time.deltaTime;
            }

            if (Input.GetKeyUp(KeyCode.Mouse0) && _canInput && _canJump)
            {
                float newForce = _force;
                if (_countJumpTimer > _bigJumpTimer)
                {
                    newForce = _force * 1.5f;
                }
                _countJumpTimer = 0f;
                _carRigidBody.AddForceY(newForce);
                _carAudio.Play(_carAudio.AudioClips[0]);
                _canJump = false;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            _canJump = true;
            _carAudio.Play(_carAudio.AudioClips[1]);
        }
    }
}