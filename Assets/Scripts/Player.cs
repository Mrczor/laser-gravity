using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public bool isDown = true;
    public bool isStarted;
    private bool isGrounded;
    public bool currentColorRed =true;

    private Rigidbody2D rb;

    public int collisionCount = 0;
    public int collisionCountUpdate;

    public TMP_Text collisionCountText;

    public Camera camera1;
    public Animator cameraAnim;

    //private int animCount = 1;

    public UIManager _uiManager;
    public PianoSounds _pianoSound;
    private CreateWalls _createWalls;
    private Wall _wall;

    // renk değişirekn partikıl ekle

    public Button btnLeft;
    public Button btnRight;

    void Start()
    {
        //_uiManager = GameObject.FindWithTag("GameManager").GetComponent<UIManager>();
        _pianoSound = GameObject.FindWithTag("SoundPiano").GetComponent<PianoSounds>();
        _createWalls = GameObject.FindWithTag("GameManager").GetComponent<CreateWalls>();
        rb = GetComponent<Rigidbody2D>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("WallBlue") || collision.transform.CompareTag("WallRed"))
        {
            foreach (GameObject wall in _createWalls.ListWalls)
            {
                if(wall != null)
                {
                    foreach (GameObject wall2 in _createWalls.ListWalls)
                    {
                        if (wall != null)
                        {
                            wall2.GetComponent<Wall>().speed += 0.001f;
                        }
                    }
                }
                
            }
            //_pianoSound.RandomSound();
            collisionCount++;
            isGrounded = true;
        }
        else if (collision.transform.CompareTag("WallWhite"))
        {
            isGrounded = true;
        }
        if (collision.gameObject.CompareTag("WallBlue") && currentColorRed)
        {
            _uiManager.Die();
        }
        else if (collision.transform.CompareTag("WallRed") && !currentColorRed)
        {
            _uiManager.Die(); ;
        }
        else if (collision.transform.CompareTag("Dead"))
        {
            _uiManager.Die();
        }

    }
    private void OnCollisionExit2D(Collision2D collision)
    {

        if (collision.transform.CompareTag("WallBlue") || collision.transform.CompareTag("WallRed") || collision.transform.CompareTag("WallWhite"))
        {
            isGrounded = false;
        }
    }
     
    void Update()
    {
        collisionCountText.text = collisionCount.ToString();
        if(collisionCount != 0 && collisionCount != collisionCountUpdate)
        {
            if (collisionCount % 6 == 0 || collisionCount % _uiManager.sayı == 0 && currentColorRed == true)
            {
                currentColorRed = false;
                GetComponent<SpriteRenderer>().color = Color.yellow;
                collisionCountUpdate = collisionCount;
                Debug.Log(collisionCountUpdate);
            }
            else if (collisionCount % 6 == 0 || collisionCount % _uiManager.sayı == 0 && currentColorRed == false)
            {
                GetComponent<SpriteRenderer>().color = new Color(1,0,1,1);
                collisionCountUpdate = collisionCount;
                currentColorRed = true;
            }
        }
        //if (Input.GetMouseButtonDown(0) && isGrounded)
        //{
        //    animCount++;
        //    if (animCount % 2 == 0)
        //    {
        //        cameraAnim.SetTrigger("First");
        //    }
        //    else
        //    {
        //        cameraAnim.SetTrigger("Next");
        //    }

        //}
        

    }
    public void JumpControl()
    {
        if (/*(Input.GetKeyDown(KeyCode.Space) || btnLeft) &&*/ !isDown && isGrounded && isStarted)
        {
            rb.AddForce(new Vector2(0f, -350f));
        }
        else if (/*(Input.GetKeyDown(KeyCode.Space) || btnLeft) &&*/ isDown && isGrounded && isStarted)
        {
            rb.AddForce(new Vector2(0f, 350f));
        }
    }
    public void GravityControl()
    {
        if (/*Input.GetMouseButtonDown(0) ||  &&*/  !isDown && isGrounded && isStarted)
        {
            rb.gravityScale = 3;
            isDown = true;
        }
        else if (/*Input.GetMouseButtonDown(0) || &&*/ isDown && isGrounded && isStarted)
        {
            rb.gravityScale = -3;
            isDown = false;
        }
    }
}
