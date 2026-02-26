using Platform;
using UnityEngine;

public class EnemyView : MonoBehaviour, IPoolObject
{
    public Vector3 Position => transform.position;

    public void Activate(Vector3 position)
    {
        transform.position = position;
        gameObject.SetActive(true);
    }

    public void Deactivate()
    {
        gameObject.SetActive(false);
    }
}