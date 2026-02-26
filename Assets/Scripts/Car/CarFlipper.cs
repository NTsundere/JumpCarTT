using System;
using UnityEngine;

public class CarFlipper : MonoBehaviour
{
    private Vector3 _carLocalScale;
    
    private void Awake()
    {
        _carLocalScale = transform.localScale;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "LeftSide")
        {
            if (transform.localScale.x < 0)
            {
                _carLocalScale.x *= -1;
                transform.localScale = _carLocalScale;
            }
        }
        if (collision.tag == "RightSide")
        {
            if (transform.localScale.x > 0)
            {
                _carLocalScale.x *= -1;
                transform.localScale = _carLocalScale;
            }
        }        
        if (collision.tag == "Enemy")
        {
            UINotifications.OnGameEnded();
        }
    }
}