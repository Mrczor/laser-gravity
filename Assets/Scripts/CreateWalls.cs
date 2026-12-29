using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateWalls : MonoBehaviour
{
    public GameObject blueWall;
    public GameObject redWall;

    public List<GameObject> ListWalls = new();
    public void CreateWall(GameObject wallColor, float x)
    {
        GameObject altWall = Instantiate(wallColor, new Vector2(x*9 +20, Random.Range(3.3f, 3.76f)), Quaternion.identity);
        GameObject ustWall = Instantiate(wallColor, new Vector2(x*9 +30 , Random.Range(-3.3f, -3.76f)), Quaternion.identity);
        ListWalls.Add(altWall);
        ListWalls.Add(ustWall);
    }
    public void CreateReal()
    {
        for (int i = 0; i < 100; i++)
        {
            if (i % 2 == 0)
            {
                CreateWall(redWall, i);
            }
            else
            {
                CreateWall(blueWall, i);
            }
        }
    }
}
