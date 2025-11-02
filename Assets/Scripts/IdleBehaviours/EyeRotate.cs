using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EyeRotate : MonoBehaviour
{
    [SerializeField] float rotateSpeed = 5.0f;
    float direction = 1;

    void Update()
    {
        float yRotation = transform.eulerAngles.y;

        if (direction > 0 && yRotation >= 150f)
            direction = -1;
        else if (direction < 0 && yRotation <= 50f)
            direction = 1;

        transform.Rotate(0f, direction * rotateSpeed * Time.deltaTime, 0f);
    }
 
}
