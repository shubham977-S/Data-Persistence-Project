using UnityEngine;

public class BrickSpawner : MonoBehaviour
{
    public GameObject BrickPrefab;

    public int rows = 6;
    public int columns = 6;

    public float leftBorderX = -2.4f;
    public float rightBorderX = 2.4f;

    public float topY = 4.0f;   
    public float bottomY = 3.0f; 

    void Start()
    {
        float totalWidth = rightBorderX - leftBorderX;
        float brickWidth = totalWidth / columns * 0.9f; 
        float brickHeight = (topY - bottomY) / rows * 0.9f;
        float gridWidth = brickWidth * columns;
        float horizontalOffset = leftBorderX + (totalWidth - gridWidth) / 2;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                float xPos = horizontalOffset + brickWidth / 2 + j * brickWidth;
                float yPos = topY - brickHeight / 2 + i * brickHeight;

                Vector3 pos = new Vector3(xPos, yPos, 0f);
                GameObject brick = Instantiate(BrickPrefab, pos, Quaternion.identity);

                Brick brickScript = brick.GetComponent<Brick>();
                if (i < 2)
                    brickScript.PointValue = 5;
                else if (i < 4)
                    brickScript.PointValue = 2;
                else
                    brickScript.PointValue = 1;
            }
        }
    }
}