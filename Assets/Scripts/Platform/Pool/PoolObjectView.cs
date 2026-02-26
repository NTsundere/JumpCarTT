using UnityEngine;

namespace Platform
{
    public class PoolObjectView : MonoBehaviour, IPoolObject
    {
        public Vector3 Position => transform.position;

        public void Activate(Vector3 position)
        {
            transform.position = position;
            gameObject.SetActive(true);

            var visuals = GetComponent<PlatformVisuals>();
            visuals?.Refresh(); 
        }

        public void Deactivate()
        {
            gameObject.SetActive(false);
        }
    }
}