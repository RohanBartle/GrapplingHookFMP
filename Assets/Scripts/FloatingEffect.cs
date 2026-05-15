using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloatingEffect : MonoBehaviour
{
    public float speed = 1.5f;
    public float height = 0.3f;

    private Vector2 startPosition;

    private void Start()
    {
        startPosition = transform.position;

    }


    private void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * speed) * height;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
