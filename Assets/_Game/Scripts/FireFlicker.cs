using UnityEngine;

public class FireFlicker : MonoBehaviour
{
    public float baseIntensity = 3f;
    public float flickerAmount = 0.5f;
    public float flickerSpeed = 5f;

    private Light fireLight;
    private float seed;

    void Start()
    {
        fireLight = GetComponent<Light>();
        seed = Random.Range(0f, 100f);
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(
            seed, Time.time * flickerSpeed
        );

        fireLight.intensity = baseIntensity
            + (noise * 2f - 1f) * flickerAmount;
    }
}
