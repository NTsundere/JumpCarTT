using UnityEngine;

namespace Platform
{
    public class PlatformPasser : MonoBehaviour
    {
        private PlatformVisuals _visuals;
        private Animator _animator;

        private void Awake()
        {
            _visuals = GetComponentInParent(typeof(PlatformVisuals)) as PlatformVisuals;
            _animator = GetComponent<Animator>();
        }

        private void OnCollisionEnter2D(Collision2D other)
        {
            if (transform.position.y - other.transform.position.y < 0.1f)
            {
                if (_visuals != null && !_visuals.IsPassed)
                {
                    _visuals.MarkPassed();
                    _animator.Play("PlatformPass");
                    UINotifications.OnPlatformPassed();
                }
            }
        }
    }
}