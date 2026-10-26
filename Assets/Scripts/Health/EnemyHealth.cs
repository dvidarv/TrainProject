using Unity.Cinemachine;
using UnityEngine;

public class EnemyHealth : Base_Health
{
    private CinemachineImpulseSource impulseSource;
    [SerializeField] private ScreenShakeProfile screenShakeProfile;
    protected override void Awake()
    {
        base.Awake();
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }
    protected override void Start()
    {
        base.Start();
        CanTakeDamage = false; // Enemies cannot take damage at the start of the game
    }
    protected override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        CameraShakeManager.Instance.ScreenShakeFromProfile(screenShakeProfile, impulseSource);
    }
}
