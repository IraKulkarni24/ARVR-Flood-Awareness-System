using UnityEngine;

public class RainController : MonoBehaviour
{
    public ParticleSystem rain;

    public float rainIncreaseSpeed = 5f;
    public float maxRain = 2000f;

    public float currentRain = 100f;

    void Update()
    {
        if (currentRain < maxRain)
        {
            currentRain += rainIncreaseSpeed * Time.deltaTime;

            var emission = rain.emission;
            emission.rateOverTime = currentRain;
        }
    }
}