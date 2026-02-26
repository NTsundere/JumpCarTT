using UnityEngine;
using Zenject;

public class CarDirectionMover : MonoBehaviour
{
    [SerializeField] private float _speed = 200f;

    private Rigidbody2D rb;
    private CarConfig _carConfig;

    [Inject]
    private void Construct(CarConfig carConfig)
    {
        _carConfig = carConfig;
    }
    
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        ApplyConfigSpeed();
    }

    private void ApplyConfigSpeed()
    {
        _speed = gameObject.CompareTag("Player") ? _carConfig.playerCarSpeed : _carConfig.enemyCarSpeed;
    }

    private void FixedUpdate()
    {
        rb.AddForceX(_speed * transform.localScale.x);
    }
}
