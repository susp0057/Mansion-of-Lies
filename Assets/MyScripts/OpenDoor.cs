using System.Collections;
using TMPro;
using UnityEngine;
public class OpenDoor : MonoBehaviour
{
    [Tooltip("Check this box if this door requires a key.")]
    public bool requiresKey;

    public PlayerInventory playerInventory;
    public Interactor playerInteractor;

    [Header("UI Feedback")]
    [Tooltip("The UI GameObject to show when the door is locked.")]
    public GameObject lockedMessageUI;

    // NEW: "Busy" flag to prevent multiple coroutines.
    private bool isShowingMessage = false;

    public void Open()
    {
        // If a message is already being shown, do nothing.
        if (isShowingMessage) return;

        if (requiresKey)
        {
            if (playerInventory != null && playerInventory.hasKey)
            {
                Debug.Log("Door Unlocked!");
                gameObject.SetActive(false);
            }
            else
            {
                if (lockedMessageUI != null && playerInteractor != null)
                {
                    StartCoroutine(ShowLockedMessage());
                }
            }
        }
        else
        {
            Debug.Log("Door Opened!");
            gameObject.SetActive(false);
        }
    }

    private IEnumerator ShowLockedMessage()
    {
        // 1. Set the "busy" flag to true.
        isShowingMessage = true;

        if (playerInteractor != null)
        {
            playerInteractor.HideAllUI();
        }

        lockedMessageUI.SetActive(true);
        yield return new WaitForSeconds(1f);
        lockedMessageUI.SetActive(false);

        if (playerInteractor != null)
        {
            playerInteractor.ShowDefaultUI();
        }

        // 6. Set the "busy" flag back to false.
        isShowingMessage = false;
    }
}