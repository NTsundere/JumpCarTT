using System;
using UnityEngine;

public class CarDeathProvider : MonoBehaviour
{
    private Rigidbody2D _rigidbody2D;

    private void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();

        UINotifications.GameEnded += Die;
    }

    private void OnDestroy()
    {
        UINotifications.GameEnded -= Die;
    }

    private void Die()
    {
        _rigidbody2D.bodyType = RigidbodyType2D.Static;
    }
}