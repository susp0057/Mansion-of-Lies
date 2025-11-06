using UnityEngine;

public class ObjectViewerTrigger : MonoBehaviour
{
    public ObjectViewer objectViewer;

    public void Interact()
    {
        if (objectViewer != null)
        {
            objectViewer.StartViewing();
        }
    }
}
