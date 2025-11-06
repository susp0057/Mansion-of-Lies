using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public PlayerInventory playerInventory; // A reference to the inventory
    [Header("Components to Disable on Solve")]
    public Interactable interactableComponent;
    public void Pickup()
    {
        if (playerInventory != null)
        {
            playerInventory.hasKey = true;
            Debug.Log("Key picked up!");

            // Use the public reference to disable the component
            if (interactableComponent != null)
            {
                interactableComponent.enabled = false;
            }
        }

        // Deactivate the key object itself
        gameObject.SetActive(false);
    }
}
