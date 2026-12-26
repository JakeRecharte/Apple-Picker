using UnityEngine;

// Converts between art pixels and the camera's view. The art is 16 pixels per unit.
public static class PixelView
{
    public const float PixelsPerUnit = 16f;

    // World Y of a line this many art pixels above the bottom of the view
    public static float YFromBottom(float pixels)
    {
        Camera cam = Camera.main;
        return cam.transform.position.y - cam.orthographicSize + pixels / PixelsPerUnit;
    }

    // Keeps an object of the given half width fully inside the left and right of the view
    public static float ClampX(float x, float halfWidth)
    {
        Camera cam = Camera.main;
        float limit = Mathf.Max(0f, cam.orthographicSize * cam.aspect - halfWidth);
        float center = cam.transform.position.x;
        return Mathf.Clamp(x, center - limit, center + limit);
    }
}
