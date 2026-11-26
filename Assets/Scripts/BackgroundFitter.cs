using UnityEngine;


[ExecuteAlways]
public class BackgroundFitter : MonoBehaviour
{
    public Camera cam;

    private void LateUpdate()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (cam == null) cam = Camera.main;
        if (sr == null || sr.sprite == null || cam == null) return;

        float camH = cam.orthographicSize * 2f;
        float camW = camH * cam.aspect;
        Vector2 size = sr.sprite.bounds.size;
        float s = Mathf.Max(camW / size.x, camH / size.y) * 1.08f;
        transform.localScale = new Vector3(s, s, 1f);
        transform.position = Vector3.zero;
    }
}
