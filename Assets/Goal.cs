using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour
{
    public GameObject winImage;

    void Start()
    {
        if (winImage != null)
            winImage.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("You Win!");

            if (SceneManager.GetActiveScene().buildIndex == 0)
            {
                // Scene1 → go to Scene2
                SceneManager.LoadScene(1);
            }
            else
            {
                // Scene2 → final win
                winImage.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }
}