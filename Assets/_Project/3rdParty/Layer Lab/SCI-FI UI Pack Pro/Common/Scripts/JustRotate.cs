using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JustRotate : MonoBehaviour
{
    public bool canRotate = true;
    public float speed = 10.0f; // Added ".0f" for clarity (optional)
    public bool unscaleTime = false;

    void Update()
    {
        if (canRotate)
        {
            float deltaTime = unscaleTime ? Time.unscaledDeltaTime : Time.deltaTime;
            transform.Rotate(speed * Vector3.forward * deltaTime);
        }
    }
}
