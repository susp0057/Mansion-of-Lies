using UnityEngine;

public class PuzzleTrigger : MonoBehaviour
{
    public PuzzleController puzzleToTrigger;

    public void Trigger()
    {
        if (puzzleToTrigger != null)
        {
            puzzleToTrigger.StartPuzzle();
        }
    }
}
