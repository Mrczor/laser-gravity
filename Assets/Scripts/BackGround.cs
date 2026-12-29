using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BackGround : MonoBehaviour
{
    public Image backGround1;
    public Image backGround2;
    public float speed = 0.01f;
    void Update()
    {
        BackGroundMove();
    }
    public void BackGroundMove()
    {
        backGround1.transform.Translate(Vector2.left * speed * Time.deltaTime);
        backGround2.transform.Translate(Vector2.left * speed * Time.deltaTime);

        if (backGround1.transform.position.x <= -1920)
        {
            backGround1.transform.position = new Vector2(1920f,0f );
        }
        if (backGround2.transform.position.x <= -1920)
        {
            backGround2.transform.position = new Vector2(1920f,0f);
        }
    }
}
