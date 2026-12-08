using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    // How much damage the player can take before it dies.
    [SerializeField] float hitPoints = 100f;

    [SerializeField] private AudioClip damageTaken;
    public void PlayerTakeDamage(float damage)
    {
        hitPoints -= damage;

        if (hitPoints <= 0)
        {
            GetComponent<DeathHandler>().ProcessDeath();
        }

        AudioSource.PlayClipAtPoint(damageTaken, Camera.main.transform.position);
    }
    // Students add Die() in Week 16.
}
