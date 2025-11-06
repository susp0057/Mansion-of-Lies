using UnityEngine;

public class PuzzleController : MonoBehaviour
{
    public Interactor playerInteractor;
    [Header("Puzzle Objects")]
    
    public GameObject incompleteLetter;
    
    public GameObject completeLetter;
   
    public int totalPieces = 4;

    [Header("System References")]
   
    public GameObject puzzleCanvas;
  
    public PlayerController playerController;

    public CameraMovement cameraMovement;

    private bool isPuzzleActive = false;
    private bool isPuzzleComplete = false;

    public Interactable interactableComponent;
    void Start()
    {
        DraggablePiece.piecesInPlace = 0;
        
        if (puzzleCanvas != null) puzzleCanvas.SetActive(false);
        if (completeLetter != null) completeLetter.SetActive(false);
        if (incompleteLetter != null) incompleteLetter.SetActive(true);
    }

    void Update()
    {
        
        if (isPuzzleActive)
        {
           
            if (Input.GetKeyDown(KeyCode.X))
            {
                ClosePuzzle();
            }

          
            if (!isPuzzleComplete && DraggablePiece.piecesInPlace >= totalPieces)
            {
                CompletePuzzle();
            }
        }
    }


    public void StartPuzzle()
    {
        isPuzzleActive = true;
        puzzleCanvas.SetActive(true);
        playerController.enabled = false;
        cameraMovement.enabled = false;

        // NEW: Tell the Interactor to hide its prompts
        if (playerInteractor != null)
        {
            playerInteractor.HideAllUI();
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ClosePuzzle()
    {
        isPuzzleActive = false;
        puzzleCanvas.SetActive(false);
        playerController.enabled = true;
        cameraMovement.enabled = true;

        // NEW: Tell the Interactor to re-evaluate and show its UI if needed
        if (playerInteractor != null)
        {
            playerInteractor.ShowDefaultUI();
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    void CompletePuzzle()
    {
        isPuzzleComplete = true;
        Debug.Log("PUZZLE COMPLETE!");

        // Use the public reference to disable the component
        if (interactableComponent != null)
        {
            interactableComponent.enabled = false;
        }

        if (incompleteLetter != null) incompleteLetter.SetActive(false);
        if (completeLetter != null) completeLetter.SetActive(true);

        ClosePuzzle();
    }
}
