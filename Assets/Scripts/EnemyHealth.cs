using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

// Tracks an enemy's health and whether it's dead.
public class EnemyHealth : MonoBehaviour
{
    // How much damage the enemy can take before it dies.
    [SerializeField] float hitPoints = 100f;

    [SerializeField] private AudioClip botHit;
    [SerializeField] private AudioClip botDeath;

    // True once the enemy has died. Other scripts check it through IsDead().
    public bool isDead = false;
    // The enemy's collider, which gets turned off when the enemy dies.
    CapsuleCollider enemyColl;

    //AI code help
   Light[] childLights; 

    // Runs once when the object loads.
    void Awake()
    {
        // Grab the collider on this same GameObject.
        enemyColl = GetComponent<CapsuleCollider>();
        //Ai code help
        childLights = GetComponentsInChildren<Light>(true);        
    }

    // Lets other scripts ask whether the enemy is dead.
    public bool IsDead()
    {
        return isDead;
    }

    public void TakeDamage(float damage)
    {
        BroadcastMessage("OnDamageTaken");

        hitPoints -= damage;

        if (hitPoints <= damage)
        {
            //Destroy(gameObject);
            Die();
        }

        AudioSource.PlayClipAtPoint(botHit, Camera.main.transform.position);
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        enemyColl.enabled = false;

        //Ai code help
        foreach (Light l in childLights)
        {
              l.enabled = false;
        }

        GetComponent<Animator>().SetTrigger("die");

        AudioSource.PlayClipAtPoint(botDeath, Camera.main.transform.position);
    }
    // Students add Die() in Week 16.
}
