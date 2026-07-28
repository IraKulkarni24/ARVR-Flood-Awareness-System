using UnityEngine;

public class WaterFlow : MonoBehaviour
{
    public float speed = 0.5f;
    private Material mat;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    void Update()
    {
        float offset = Time.time * speed;
        mat.SetTextureOffset("_BaseMap", new Vector2(0, offset));
    }
}