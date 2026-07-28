using UnityEngine;
using System.Collections;

public class LightningEffect : MonoBehaviour
{
    public Light lightningLight;
    public AudioSource thunderSound;

    public float minDelay = 5f;
    public float maxDelay = 15f;

    void Start()
    {
        StartCoroutine(Lightning());
    }

    IEnumerator Lightning()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));

            lightningLight.intensity = 3f;

            yield return new WaitForSeconds(0.2f);

            thunderSound.Play();

            lightningLight.intensity = 0;
        }
    }
}
