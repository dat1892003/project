using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using TMPro;
public class click : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private bool over = false;
    public float flyForce = 5f; // lực bay lên
    private Rigidbody2D rb;
    public AudioSource audioSource;
    public GameObject gameover;
    public Animator animator;
    public TextMeshProUGUI gui;
    private int score = 0;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))          
        {
            animator.SetBool("jump", true);
            if (over == false)
            {
                gameover.SetActive(false);
                rb.linearVelocity = Vector2.zero;
                audioSource.Play();
                rb.AddForce(Vector2.up * flyForce, ForceMode2D.Impulse);                
            }
            else {
                Time.timeScale = 1;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
        else
        {
            animator.SetBool("jump",false);
        }
    }

        
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("UI"))
        {
            Time.timeScale = 0f;
            over = true;
            gameover.SetActive(true);
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Point"))
        {
            score=score+1;
            Debug.Log(score);
            gui.SetText(score.ToString());
        }
    }
}
