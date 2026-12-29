using UnityEngine;


public class FogOfVision : MonoBehaviour
{
    private static readonly int PlayerPos = Shader.PropertyToID("_PlayerPos");
    private static readonly int FogStrength = Shader.PropertyToID("_FogStrength");

    private void OnEnable() => Shader.SetGlobalFloat(FogStrength, 1f);

    private void OnDisable() => Shader.SetGlobalFloat(FogStrength, 0f);

    private void LateUpdate() => Shader.SetGlobalVector(PlayerPos, transform.position);
}