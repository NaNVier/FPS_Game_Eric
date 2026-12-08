using UnityEngine;

public class BatteryPickup : MonoBehaviour
{
    [SerializeField] float restoreAngle = 70f;
    [SerializeField] float addIntensity = 3f;
    [SerializeField] private AudioClip pickUp;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // The flashlight is a child of the Player, so search the children.
            FlashLightSystem flashlight = other.GetComponentInChildren<FlashLightSystem>();
            if (flashlight == null)
            {
                return;
            }
            flashlight.RestoreLightAngle(restoreAngle);
            flashlight.AddLightIntensity(addIntensity);
            AudioSource.PlayClipAtPoint(pickUp, Camera.main.transform.position);
            Destroy(gameObject);
        }
    }
}
