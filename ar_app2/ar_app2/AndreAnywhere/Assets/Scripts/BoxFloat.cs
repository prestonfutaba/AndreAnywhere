using UnityEngine;

public class BoxFloat : MonoBehaviour
{
    public float amplitude = 0.1f;  
    public float frequency = 1f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float offsetY = Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = startPos + new Vector3(0, offsetY, 0);
    }
}
