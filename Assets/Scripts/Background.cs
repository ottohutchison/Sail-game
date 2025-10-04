using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class InfiniteTilingBackground : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera targetCamera; // usually the main camera

    private Transform camTransform;
    private Vector2 spriteSize;
    private Vector2 startPos;

    void Start()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        camTransform = targetCamera.transform;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        spriteSize = sr.bounds.size; // size in world units

        startPos = transform.position;
    }

    void LateUpdate()
    {
        // Compute camera offset from starting position
        Vector2 camOffset = new Vector2(camTransform.position.x, camTransform.position.y) - startPos;

        // Wrap background position using modulo to repeat seamlessly
        float offsetX = camOffset.x % spriteSize.x;
        float offsetY = camOffset.y % spriteSize.y;

        transform.position = startPos + new Vector2(offsetX, offsetY);
    }
}
