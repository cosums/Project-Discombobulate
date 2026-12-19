using UnityEngine;
using UnityEngine.EventSystems;

public class InspectObjectInput : MonoBehaviour, IDragHandler, IScrollHandler
{
    [SerializeField] private Camera previewCamera;
    [SerializeField] private float rotateSpeed = 0.3f;
    [SerializeField] private float zoomSpeed = 0.1f;
    [SerializeField] private float minZoom = 0.5f;
    [SerializeField] private float maxZoom = 2.5f;

    private Transform target;
    private Vector3 targetBaseScale;
    private float zoom = 1f;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        zoom = 1f;
        if (target != null)
            targetBaseScale = target.localScale;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (target == null || eventData.button != PointerEventData.InputButton.Left) return;

        Vector2 delta = eventData.delta * rotateSpeed;
        target.Rotate(previewCamera.transform.up, -delta.x, Space.World);
        target.Rotate(previewCamera.transform.right, delta.y, Space.World);
    }

    public void OnScroll(PointerEventData eventData)
    {
        if (target == null || eventData.scrollDelta.y == 0f) return;

        zoom = Mathf.Clamp(
            zoom * Mathf.Pow(1f + zoomSpeed, eventData.scrollDelta.y),
            minZoom,
            maxZoom);
        target.localScale = targetBaseScale * zoom;
    }
}