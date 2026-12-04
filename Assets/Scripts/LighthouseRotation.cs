using UnityEngine;

public class LighthouseRotation : MonoBehaviour
{
    public float rotationSpeed = 30f;
    public bool isRotating = true;

    void Update()
    {
        if (isRotating)
        {
            transform.Rotate(
                0f,
                rotationSpeed * Time.deltaTime,
                0f
            );
        }
    }
}