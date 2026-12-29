using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wall : MonoBehaviour
{
    public float speed;
    void Update()
    {
        //Vector3 position = this.transform.position;
        //position.x -= speed;
        //this.transform.position = position;
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }

}
