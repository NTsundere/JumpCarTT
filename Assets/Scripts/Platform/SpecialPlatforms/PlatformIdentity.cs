using UnityEngine;

namespace Platform
{
    public class PlatformIdentity : MonoBehaviour
    {
        public int Id { get; private set; }

        public void SetId(int id)
        {
            Id = id;
        }
    }
}