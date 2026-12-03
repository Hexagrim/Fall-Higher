using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineImpulseSource))]

[RequireComponent(typeof(CinemachineImpulseListener))]
public class CamShake : MonoBehaviour
{
    private CinemachineImpulseSource impulseSource;

    private void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    public void Shake(float force = 20f)
    {
        impulseSource.GenerateImpulse(force);
    }
}