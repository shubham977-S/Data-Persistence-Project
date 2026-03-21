using UnityEngine;

public class Paddle : MonoBehaviour
{
    public float speed = 2f;
    public float maxX = 2f;

    void Update()
    {
        float input = Input.GetAxis("Horizontal");
        Vector3 pos = transform.position;
        pos.x += input * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -maxX, maxX);
        transform.position = pos;
    }
}