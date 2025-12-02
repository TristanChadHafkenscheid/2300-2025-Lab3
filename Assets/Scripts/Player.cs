using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public float speed = 3f;
    private Animator anim;
    public int coins;
    public int potions;
    public int maxCoins = 10;
    public TMP_Text scoreDisplay;

    private void Start()
    {
        anim = GetComponent<Animator>();
        scoreDisplay.text = "Score: " + coins.ToString();
    }
   
    void Update()
    {
        float translation = Input.GetAxis("Vertical");

        transform.Translate(0, translation * speed * Time.deltaTime, 0);

        if (translation != 0)
        {
            anim.SetBool("Moving", true);
        }
        else
        {
            anim.SetBool("Moving", false);
        }
        
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            RestartGame();
        }

        if (collision.CompareTag("Coin"))
        {
            coins++;
            Debug.Log("Coins " + coins);
            scoreDisplay.text = "Score: " + coins.ToString();

            if (coins >= maxCoins)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        if (collision.CompareTag("Potion"))
        {
            potions++;
            Debug.Log("Potions " + potions);
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}