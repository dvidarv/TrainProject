using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 0.5f;
    [SerializeField] private Renderer backgroundRenderer;
    private void Update()
    {
        float offset = Time.time * scrollSpeed;
        backgroundRenderer.material.mainTextureOffset = new Vector2(offset, 0);
    }
}
