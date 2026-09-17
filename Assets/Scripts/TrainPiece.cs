using UnityEngine;

public class TrainPiece : MonoBehaviour
{
    [SerializeField] private Transform frontConnection;
    [SerializeField] private Transform rearConnection;

    public Transform FrontConnection => frontConnection;
    public Transform RearConnection => rearConnection;
}