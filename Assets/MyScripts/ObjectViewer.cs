using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectViewer : MonoBehaviour
{
    [Header("System References")]
    public PlayerController playerController;
    public CameraMovement cameraMovement;
    public Interactor playerInteractor;
    public PlayerInput playerInput;

    [Header("Viewer Elements")]
    public GameObject objectToView;
    public GameObject descriptionUI;

    // We no longer need the cursor texture variables
    // public Texture2D cursorTexture;
    // public Vector2 hotspot = Vector2.zero;

    private Rotate3DObject rotatableObject;
    private bool isViewing = false;

    void Start()
    {
        if (objectToView != null) objectToView.SetActive(false);
        if (descriptionUI != null) descriptionUI.SetActive(false);
        if (objectToView != null) rotatableObject = objectToView.GetComponent<Rotate3DObject>();
    }

    void Update()
    {
        if (isViewing && Input.GetKeyDown(KeyCode.X))
        {
            StopViewing();
        }
    }

    public void StartViewing()
    {
        isViewing = true;
        playerController.enabled = false;
        cameraMovement.enabled = false;
        playerInteractor.HideAllUI();
        objectToView.SetActive(true);
        descriptionUI.SetActive(true);

        // Just unlock and show the default cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // We removed Cursor.SetCursor()

        if (rotatableObject != null && playerInput != null)
        {
            InputAction look = playerInput.actions.FindAction("Look");
            InputAction click = playerInput.actions.FindAction("Click");
            rotatableObject.Initialize(look, click);
        }
    }

    public void StopViewing()
    {
        isViewing = false;
        playerController.enabled = true;
        cameraMovement.enabled = true;
        playerInteractor.ShowDefaultUI();
        objectToView.SetActive(false);
        descriptionUI.SetActive(false);

        // Just lock and hide the cursor again
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // We removed Cursor.SetCursor()
    }
}