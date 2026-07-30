using UnityEngine;
using UnityEngine.SceneManagement;

public class BorderScript : MonoBehaviour
{
    public float failTime = 3f;

    private float timer;

    private bool isTouching;

    private void Update()
    {
        if (isTouching)
        {
            timer += Time.deltaTime;

            if (timer >= failTime)
            {
                GameOver();
            }
        }
        else
        {
            timer = 0;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Fruits")) return;

        Rigidbody2D rb = other.attachedRigidbody;

        if (rb.linearVelocity.magnitude < 0.1f)
        {
            isTouching = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Fruits")) return;

        isTouching = false;
    }

    void GameOver()
    {
        Debug.Log("GAME OVER");

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}