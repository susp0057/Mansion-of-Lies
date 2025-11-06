using UnityEngine;
using TMPro;

public class OpenDoor1 : MonoBehaviour
{
    private Animator anim;
    [SerializeField] private TextMeshProUGUI CodeText;
    string codeTextValue = "";
    public string safeCode = "123";
    public GameObject CodePanel;
    private bool isDoorUnlocked = false;
    public GameObject keyOfDoor;

    // References to other scripts
    public Interactor playerInteractor;
    public PlayerController playerController; // <-- NEW
    public CameraMovement cameraMovement;   // <-- NEW

    [Header("Components to Disable on Solve")]
    public Interactable interactableComponent;
    public KeypadTrigger keypadTriggerComponent;



    void Start()
    {
        anim = GetComponent<Animator>();
        CodePanel.SetActive(false);
        keyOfDoor.SetActive(false);
    }

    void Update()
    {
        if (CodePanel.activeSelf && !isDoorUnlocked)
        {
            CodeText.text = codeTextValue;
            HandleNumPadInput();

            // NEW: Check for 'X' key press to close the panel
            if (Input.GetKeyDown(KeyCode.X))
            {
                ToggleKeypad(); // Use ToggleKeypad to handle closing
            }
        }
    }

    public void ToggleKeypad()
    {
        CodePanel.SetActive(!CodePanel.activeSelf);

        if (CodePanel.activeSelf)
        {
            // When opening the keypad:
            playerInteractor.HideAllUI();
            codeTextValue = "";

            // NEW: Freeze player and unlock mouse
            playerController.enabled = false;
            cameraMovement.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // When closing the keypad (manually):
            ResumePlayerControl();
        }
    }

    public void CloseKeypad()
    {
        if (CodePanel.activeSelf)
        {
            CodePanel.SetActive(false);
            ResumePlayerControl();
        }
    }

    private void CheckCode()
    {
        if (codeTextValue == safeCode)
        {
            isDoorUnlocked = true;
            Debug.Log("Code Correct! Opening Door.");
            anim.SetTrigger("OpenDoor");
            CodePanel.SetActive(false);
            keyOfDoor.SetActive(true);

            // --- NEW, MORE RELIABLE CODE ---

            // 1. Find and disable the Interactable component on this object.
            if (TryGetComponent<Interactable>(out var interactable))
            {
                interactable.enabled = false;
            }

            // 2. Find and disable the KeypadTrigger component on this object.
            if (TryGetComponent<KeypadTrigger>(out var keypadTrigger))
            {
                keypadTrigger.enabled = false;
            }

            // --- END OF NEW CODE ---

            ResumePlayerControl();

            // 3. Disable this OpenDoor1 script itself last.
            this.enabled = false;
        }
        else
        {
            Debug.Log("Wrong Code. Try again.");
            codeTextValue = "";
        }
    }


    // NEW HELPER METHOD: To resume player movement
    private void ResumePlayerControl()
    {
        playerController.enabled = true;
        cameraMovement.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Let the Interactor show its UI again if needed
        playerInteractor.ShowDefaultUI();
    }

    // --- The rest of your code remains the same ---
    private void HandleNumPadInput()
    {
        for (int i = 0; i <= 9; i++) { if (Input.GetKeyDown(KeyCode.Keypad0 + i)) { AddDigit(i.ToString()); return; } }
    }
    public void AddDigit(string digit)
    {
        if (isDoorUnlocked || codeTextValue.Length >= safeCode.Length) { return; }
        codeTextValue += digit;
        if (codeTextValue.Length == safeCode.Length) { CheckCode(); }
    }


}