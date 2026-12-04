using UnityEngine;

public class LighthouseToggle : MonoBehaviour
{
    public Light spotlight;
    public LighthouseRotation lighthouseRotation;
    
    public MeshRenderer lightCylinder;
    public Material lightOnMaterial;
    public Material lightOffMaterial;

    private bool isLightOn = true;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Switch between on and off
            isLightOn = !isLightOn;

            // Turn the spotlight on or off
            spotlight.enabled = isLightOn;

            // Start or stop the rotation
            lighthouseRotation.isRotating = isLightOn;
            
            // Change the cylinder's material
            if (isLightOn)
            {
                lightCylinder.material = lightOnMaterial;
            }
            else
            {
                lightCylinder.material = lightOffMaterial;
            }
        }
    }
}