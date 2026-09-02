using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField] private Vector2 parallaxEffectMultiplier;
    [SerializeField] private float scrollSpeed = 0.5f;

    private Transform cameraTransform;
    private Vector3 lastCameraPosition;
    private float textureUnitSizeX;

    [SerializeField] private SpriteRenderer spriteRenderer;
    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }
    private void Start()
    {
        cameraTransform = Camera.main.transform;
        lastCameraPosition = cameraTransform.position;

        Sprite sprite = spriteRenderer.sprite;
        Texture2D texture = sprite.texture;

        textureUnitSizeX = texture.width / sprite.pixelsPerUnit;
    }
    private void Update()
    {
        // Constant background movement
        transform.position += Vector3.left * scrollSpeed * Time.deltaTime;

        lastCameraPosition = cameraTransform.position;

        // Recycle background
        if (Mathf.Abs(cameraTransform.position.x - transform.position.x) >= textureUnitSizeX)
        {
            float offsetPositionX =
                (cameraTransform.position.x - transform.position.x) % textureUnitSizeX;

            transform.position = new Vector3(
                cameraTransform.position.x + offsetPositionX,
                transform.position.y,
                transform.position.z
            );
        }
    }

    private void LateUpdate()
    {
        // Movement caused by the camera
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;

        transform.position += new Vector3(
            deltaMovement.x * parallaxEffectMultiplier.x,
            deltaMovement.y * parallaxEffectMultiplier.y,
            0f
        );

    }
}