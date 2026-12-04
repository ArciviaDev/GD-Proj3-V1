using UnityEngine;
using Gamekit3D;

public class BoxRotation : MonoBehaviour
{
    public Animator boxAnimator;

    void Start()
    {
        boxAnimator.speed = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            boxAnimator.speed = 1f;

            Debug.Log("Ellen entered the area");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            boxAnimator.speed = 0f;

            Debug.Log("Ellen left the area");
        }
    }
}