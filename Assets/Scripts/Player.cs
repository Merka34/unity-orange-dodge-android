using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteR;
    [SerializeField] GameManager gameManager;
    public float moveSpeed;
    Rigidbody2D rb;


    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0) && !gameManager.getGameOvered())
        {
            _animator.SetBool("isRunning", true);
            Vector3 touchPos =  Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (touchPos.x < gameObject.transform.position.x)
            {
                rb.AddForce(Vector2.left * moveSpeed);
                _spriteR.flipX = false;
            }
            else
            {
                rb.AddForce(Vector2.right * moveSpeed);
                _spriteR.flipX = true;
            }
        }
        else
        {
            _animator.SetBool("isRunning", false);
            rb.velocity = Vector2.zero;
        }



        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Misil")
        {
            //SceneManager.LoadScene("Game");
            gameManager.GameOver();
        }
        else if (collision.gameObject.tag == "Coin")
        {
            //rb.gravityScale = 0;
            gameManager.AddCoin();
            //animator.SetBool("isPicked", true);
            Destroy(collision.gameObject);
        }
    }

}
