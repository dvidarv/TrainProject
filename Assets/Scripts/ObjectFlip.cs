using UnityEngine;

public class ObjectFlip : MonoBehaviour
{
    public void FlipObject()
    {
        transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
    }
}