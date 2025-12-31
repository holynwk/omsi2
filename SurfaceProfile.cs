using UnityEngine;

[CreateAssetMenu(menuName = "Bus/SurfaceProfile", fileName = "SurfaceProfile")]
public class SurfaceProfile : ScriptableObject
{
    [Tooltip("Base friction coefficient at reference load")] public float mu0 = 1.0f;
    [Tooltip("Reference normal load for mu0")] public float referenceLoad = 3500f;
    [Tooltip("Load sensitivity slope (mu decreases with load)")] public float loadSensitivity = 0.00006f;
    [Tooltip("Longitudinal stiffness scale")] public float longitudinalStiffness = 1.0f;
    [Tooltip("Lateral stiffness scale")] public float lateralStiffness = 1.0f;
    [Tooltip("Relaxation length scale")] public float relaxationScale = 1.0f;
}
