using TMPro;
using UnityEngine;


public class Interactor : MonoBehaviour
{
    [Header("Interaction Prompt UI")]
    public GameObject interactionPromptUI;
    public TextMeshProUGUI interactionPromptText;

    [Header("Item/Key Prompt UI")]
    public GameObject passAnyKeyUI;
    public TextMeshProUGUI passAnyKeyText;

    private Interactable currentInteractable;

    void Start()
    {
        interactionPromptUI.SetActive(false);
        passAnyKeyUI.SetActive(false);
    }

    void Update()
    {
        if (currentInteractable != null)
        {
            if (!string.IsNullOrEmpty(currentInteractable.interactionKey))
            {
                if (Input.GetKeyDown(currentInteractable.interactionKey.ToLower()))
                {
                    // By using 'else if', we ensure only ONE action is taken.

                    if (currentInteractable.TryGetComponent<KeypadTrigger>(out KeypadTrigger keypad))
                    {
                        keypad.Interact();
                    }
                    else if (currentInteractable.TryGetComponent<PuzzleTrigger>(out PuzzleTrigger puzzleTrigger))
                    {
                        puzzleTrigger.Trigger();
                    }
                    else if (currentInteractable.TryGetComponent<ItemPickup>(out ItemPickup item))
                    {
                        item.Pickup();
                        currentInteractable = null;
                        HideAllUI();
                    }
                    else if (currentInteractable.TryGetComponent<OpenDoor>(out OpenDoor door))
                    {
                        door.Open();
                    }
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. First, try to find the component.
        if (other.TryGetComponent<Interactable>(out Interactable interactableObject))
        {
            // 2. NEW: Then, check if the component is actually enabled.
            if (interactableObject.enabled)
            {
                // 3. Only set it as the target and show the UI if it's enabled.
                currentInteractable = interactableObject;
                UpdateUIVisibility();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Interactable>(out Interactable interactableObject) && interactableObject == currentInteractable)
        {
            // Tell the keypad door to close its panel, if it is one.
            if (interactableObject.TryGetComponent<OpenDoor1>(out OpenDoor1 safeDoor))
            {
                safeDoor.CloseKeypad();
            }

            currentInteractable = null;
            HideAllUI();
        }
    }

    public void HideAllUI()
    {
        interactionPromptUI.SetActive(false);
        passAnyKeyUI.SetActive(false);
    }

    public void ShowDefaultUI()
    {
        UpdateUIVisibility();
    }

    private void UpdateUIVisibility()
    {
        if (currentInteractable == null)
        {
            interactionPromptUI.SetActive(false);
            passAnyKeyUI.SetActive(false);
            return;
        }

        interactionPromptUI.SetActive(true);
        interactionPromptText.text = currentInteractable.actionName;

        if (currentInteractable.showActionButtonPrompt)
        {
            passAnyKeyUI.SetActive(true);
            passAnyKeyText.text = $"Press [{currentInteractable.interactionKey.ToUpper()}]";
        }
        else
        {
            passAnyKeyUI.SetActive(false);
        }
    }
}

