using UnityEngine;

public class BounceArrow : MonoBehaviour
{
    public float speed = 2f;
    public float height = 0.3f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        transform.localPosition =
            startPos + Vector3.up *
            Mathf.Sin(Time.time * speed) * height;

        transform.Rotate(0, 100 * Time.deltaTime, 0);
    }
}