using System.Collections;
using UnityEngine;

public class DamageFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    public void Flash(float duration)
    {
        StartCoroutine(FlashCoroutine(duration));
    }
    private IEnumerator FlashCoroutine(float duration)
    {
        spriteRenderer.material.SetInt("_Flash", 1);
        yield return new WaitForSeconds(duration);
        spriteRenderer.material.SetInt("_Flash", 0);
    }
}
