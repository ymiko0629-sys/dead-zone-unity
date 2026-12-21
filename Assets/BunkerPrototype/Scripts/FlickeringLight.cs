using UnityEngine;

[RequireComponent(typeof(Light))]
public class FlickeringLight : MonoBehaviour
{
    public float noiseSpeed = 6f;
    [Range(0f, 1f)] public float noiseAmount = 0.45f;

    private Light targetLight;
    private float baseIntensity;
    private float seed;

    private void Awake()
    {
        targetLight = GetComponent<Light>();
        baseIntensity = targetLight.intensity;
        seed = Random.value * 100f;
    }

    private void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * noiseSpeed);
        targetLight.intensity = baseIntensity * (1f - noiseAmount * noise);
    }
}
