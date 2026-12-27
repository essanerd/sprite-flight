using UnityEngine;

// Keeps the four border walls hugging the edges of the camera view, whatever
// the screen / browser window aspect ratio is. Runs after Obstacle.Start
// (default order 0) so obstacle sizes are already set when we pull any
// out-of-bounds bodies back inside the play area.
[DefaultExecutionOrder(100)]
public class ScreenBorders : MonoBehaviour
{
    public Transform top;
    public Transform bottom;
    public Transform left;
    public Transform right;

    // Wall thickness in world units. Values <= 0 keep each wall's current thickness.
    public float thickness = 0f;

    Camera cam;
    int lastWidth;
    int lastHeight;

    void Start()
    {
        cam = Camera.main;
        UpdateBorders();
    }

    void Update()
    {
        // Browser windows can be resized (or go fullscreen) at any time.
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            UpdateBorders();
        }
    }

    void UpdateBorders()
    {
        if (cam == null) return;

        lastWidth = Screen.width;
        lastHeight = Screen.height;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        Vector2 center = cam.transform.position;

        // Walls are 1x1 unit squares: local X scale is the length, local Y scale is the thickness.
        PlaceWall(top, new Vector2(center.x, center.y + halfHeight), Vector2.down, 0f, halfWidth * 2f);
        PlaceWall(bottom, new Vector2(center.x, center.y - halfHeight), Vector2.up, 0f, halfWidth * 2f);
        PlaceWall(left, new Vector2(center.x - halfWidth, center.y), Vector2.right, 90f, halfHeight * 2f);
        PlaceWall(right, new Vector2(center.x + halfWidth, center.y), Vector2.left, 90f, halfHeight * 2f);

        Physics2D.SyncTransforms();
        KeepBodiesInside(center, halfWidth, halfHeight);
    }

    // edge = point on the screen edge, inward = direction toward the screen center.
    void PlaceWall(Transform wall, Vector2 edge, Vector2 inward, float angle, float length)
    {
        if (wall == null) return;

        float t = thickness > 0f ? thickness : wall.localScale.y;
        wall.rotation = Quaternion.Euler(0f, 0f, angle);
        wall.position = edge + inward * (t / 2f);
        wall.localScale = new Vector3(length, t, 1f);
    }

    // Moves any moving body (player, obstacles) that ends up outside or inside
    // the walls back into the playable area.
    void KeepBodiesInside(Vector2 center, float halfWidth, float halfHeight)
    {
        float wallX = left != null ? left.localScale.y : 0f;
        float wallY = top != null ? top.localScale.y : 0f;

        foreach (Rigidbody2D rb in FindObjectsByType<Rigidbody2D>(FindObjectsSortMode.None))
        {
            if (rb.bodyType == RigidbodyType2D.Static) continue;

            Vector2 extents = Vector2.zero;
            Collider2D col = rb.GetComponent<Collider2D>();
            if (col != null) extents = col.bounds.extents;

            float minX = center.x - halfWidth + wallX + extents.x;
            float maxX = center.x + halfWidth - wallX - extents.x;
            float minY = center.y - halfHeight + wallY + extents.y;
            float maxY = center.y + halfHeight - wallY - extents.y;

            Vector2 p = rb.position;
            p.x = minX <= maxX ? Mathf.Clamp(p.x, minX, maxX) : center.x;
            p.y = minY <= maxY ? Mathf.Clamp(p.y, minY, maxY) : center.y;

            if (p != rb.position)
            {
                rb.position = p;
                rb.transform.position = new Vector3(p.x, p.y, rb.transform.position.z);
            }
        }
    }
}
