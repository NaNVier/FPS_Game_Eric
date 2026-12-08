using StarterAssets;
using UnityEngine;
using UnityEngine.Events;

public class GameWinTrigger : MonoBehaviour
{
    public UnityEvent onWin;
    [SerializeField] Canvas gameWinUI;

    void Start()
    {
        gameWinUI.enabled = false;
    }
    private void OnTriggerEnter(Collider other)
    {
        gameWinUI.enabled = true;

        Time.timeScale = 0;

        Cursor.lockState = CursorLockMode.None;

        Cursor.visible = true;

        GetComponent<FirstPersonController>().enabled = false;

        GetComponent<StarterAssetsInputs>().cursorLocked = false;

        onWin?.Invoke();
    }
}
