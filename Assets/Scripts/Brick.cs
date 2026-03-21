using UnityEngine;

public class Brick : MonoBehaviour
{
    public int PointValue;

    void Start()
    {
        var renderer = GetComponentInChildren<Renderer>();
        MaterialPropertyBlock block = new MaterialPropertyBlock();

        switch (PointValue)
        {
            case 1:
                block.SetColor("_BaseColor", Color.green);
                break;
            case 2:
                block.SetColor("_BaseColor", Color.yellow);
                break;
            case 5:
                block.SetColor("_BaseColor", Color.blue);
                break;
            default:
                block.SetColor("_BaseColor", Color.red);
                break;
        }

        renderer.SetPropertyBlock(block);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Ball"))
        {
            ScoreManager manager = FindObjectOfType<ScoreManager>();
            if (manager != null)
            {
                manager.AddScore(PointValue);
                Debug.Log("Score added: " + PointValue);
            }
            Destroy(gameObject);
        }
    }
}