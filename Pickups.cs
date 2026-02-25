using UnityEngine;
using UnityEngine.UI;

public class Pickups : MonoBehaviour
{
    public int coinScore, scoreAmount;
    public GameObject scoreEffect;

    public Text scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = "SCORE : 0 ";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Coin")
        {
            Audiomanager.instance.PlaySfx(0);
            Instantiate(scoreEffect, transform.position, Quaternion.identity);
            coinScore += scoreAmount;
            scoreText.text = "SCORE : " + coinScore;
            Destroy(collision.gameObject);
        }
    }
}
