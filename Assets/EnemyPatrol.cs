using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    public GameObject gameOverImage;

    private Vector3 target;

    void Start()
    {
        target = pointB.position;
        gameOverImage.SetActive(false);
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, pointA.position) < 0.1f)
            target = pointB.position;
        else if (Vector3.Distance(transform.position, pointB.position) < 0.1f)
            target = pointA.position;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Game Over!");
            gameOverImage.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}