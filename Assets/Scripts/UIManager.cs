using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using System;

public class UIManager : MonoBehaviour
{
    public GameObject dieScreen;
    public GameObject gameScreen;

    public GameObject player;
    public Player _player;
    private Rigidbody2D _playerRB;
    public GameObject firstBlock;

    private CreateWalls _createWalls;
    private BackGround _backGround;
    public int sayı;

    public TMP_Text recordText;
    void Start()
    {
        if (!PlayerPrefs.HasKey("Record"))
        {
            PlayerPrefs.SetInt("Record", 0);
        }
        else
        {
            recordText.text = "record : " + PlayerPrefs.GetInt("Record").ToString();
        }
        sayı = UnityEngine.Random.Range(3, 6);
        _createWalls = GetComponent<CreateWalls>();
        _player = player.GetComponent<Player>();
        _playerRB = player.GetComponent<Rigidbody2D>();
        _backGround = GetComponent<BackGround>();
        _createWalls.CreateReal();
        _player.isStarted = false;
        foreach (GameObject wall in _createWalls.ListWalls)
        {
            wall.GetComponent<Wall>().speed = 0;
        }

    }
    public void StartGame()
    {
        foreach (GameObject wall in _createWalls.ListWalls)
        {
            wall.GetComponent<Wall>().speed = 9f ;
        }
        firstBlock.GetComponent<Wall>().speed = 9f;
        _playerRB.gravityScale = 3f;
        _player.isStarted = true;
        gameScreen.SetActive(true);
        _player.GetComponent<SpriteRenderer>().color = new Color(1, 0, 1, 1);
    }
    public void Die()
    {
        if(_player.collisionCount > PlayerPrefs.GetInt("Record"))
        {
            PlayerPrefs.SetInt("Record", _player.collisionCount);
            recordText.text = "record : " + PlayerPrefs.GetInt("Record").ToString();
        }
        foreach (GameObject wall in _createWalls.ListWalls)
        {
            //wall.GetComponent<Wall>().speed = 0;
        }
        gameScreen.SetActive(false);
        dieScreen.SetActive(true);
        player.SetActive(false);
    }
    public void Restart()
    {
        sayı = UnityEngine.Random.Range(3, 6);
        dieScreen.SetActive(false);
        player.SetActive(true) ;
        player.GetComponentInChildren<SpriteRenderer>().color = new(1f, 0f, 1f, 1f);
        player.transform.position = new Vector2(-6.09f, 1.03f);
        firstBlock.transform.position = new Vector2(7.3965f, -2.96f);
        foreach(GameObject wall in _createWalls.ListWalls)
        {
            if (wall.gameObject != null)
            {
                Destroy(wall);
            }
        }
        _createWalls.CreateReal();
        _player.collisionCount = 0;
        _playerRB.gravityScale = 3f;
        _player.isDown = true;
        _player.collisionCountUpdate = 0;
        gameScreen.SetActive(true);
        _player.currentColorRed = true;
    }

}
