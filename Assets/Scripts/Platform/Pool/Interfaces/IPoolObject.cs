using UnityEngine;

namespace Platform
{
    public interface IPoolObject
    {
        Vector3 Position { get; }
        void Activate(Vector3 position);
        void Deactivate();
    }
}
