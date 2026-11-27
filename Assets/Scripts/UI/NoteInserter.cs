using UnityEngine;
using UnityEngine.EventSystems;

public class NoteInserter : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public GameObject notePrefab;
    public GameObject notesParent;
    public float distanceLimit = 2.0f;
    private bool _inside = false; 
    private bool _pointerDown = false;

    private Vector2 mousePositionOnDown = Vector2.zero;

    public void OnPointerEnter(PointerEventData eventData)
    {
        _inside = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _inside = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _pointerDown = true;
        mousePositionOnDown = Input.mousePosition;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Add note
        if (_inside && _pointerDown
            && Vector2.Distance(mousePositionOnDown, Input.mousePosition) <= distanceLimit)
        {
            GameManager.commandManager.AddCommand(new AddInputCommand(notePrefab, notesParent, 0.0f));
        }

        _pointerDown = false;
    }
}
