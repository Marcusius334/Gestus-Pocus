
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class MagicGlow : MonoBehaviour
{
    public Light2D magicLight;

    public float minIntensity = 0.4f;
    public float maxIntensity = 1.2f;
    public float speed = 2f;

    void Update()
    {
        float pulse = (Mathf.Sin(Time.time * speed) + 1f) / 2f;

        magicLight.intensity = Mathf.Lerp(
            minIntensity, maxIntensity, pulse);
    }
}
