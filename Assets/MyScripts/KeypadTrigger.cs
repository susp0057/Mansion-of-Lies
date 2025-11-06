using UnityEngine;

public class KeypadTrigger : MonoBehaviour
{
    public OpenDoor1 doorToOpen;
    public void Interact()
    {
        if (doorToOpen != null)
        {
            doorToOpen.ToggleKeypad();
        }
    }
}
