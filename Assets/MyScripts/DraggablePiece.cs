using UnityEngine;
using UnityEngine.EventSystems;

public class DraggablePiece : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{

    public RectTransform correctPosition;
    public float snapDistance = 1.0f;

    private Vector3 initialPosition;
    private bool isLocked = false;

    private RectTransform rectTransform;

    public static int piecesInPlace = 0;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        initialPosition = rectTransform.position;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isLocked)
        {
            eventData.pointerDrag = null;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isLocked)
        {
            rectTransform.position = Input.mousePosition;
        }
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isLocked)
        {
            float distance = Vector3.Distance(rectTransform.position, correctPosition.position);

            if (distance <= snapDistance)
            {
                rectTransform.position = correctPosition.position;
                isLocked = true;
                piecesInPlace++;
                Debug.Log("Piece locked! Total pieces in place: " + piecesInPlace);
            }
            else
            {
                rectTransform.position = initialPosition;
            }
        }
    }
}