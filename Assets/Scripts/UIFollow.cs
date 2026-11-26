using UnityEngine;

[ExecuteAlways]
public class UIFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 worldOffset;
    public Camera cam;

    private void LateUpdate()
    {
        if (target == null) return;
        if (cam == null) cam = Camera.main;
        if (cam == null) return;
        transform.position = cam.WorldToScreenPoint(target.position + worldOffset);
    }
}
