using StarterAssets;
using UnityEngine;

public class DeathHandler : MonoBehaviour
{
    [SerializeField] Canvas gameOverUI;

    [SerializeField] private AudioClip playerDeath;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameOverUI.enabled = false;
    }

    public void ProcessDeath()
    {
        AudioSource.PlayClipAtPoint(playerDeath, Camera.main.transform.position);

        gameOverUI.enabled = true;

        Time.timeScale = 0;

        Cursor.lockState = CursorLockMode.None;

        Cursor.visible = true;

        GetComponent<FirstPersonController>().enabled = false;

        GetComponent<StarterAssetsInputs>().cursorLocked = false;
    }
}
