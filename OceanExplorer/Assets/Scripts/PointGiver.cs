using UnityEngine;

public class PointGiver : MonoBehaviour
{
    public int scoreValue = 5;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.gameObject.GetComponent<Player>();

        if (player != null)
        {
            FindFirstObjectByType<GameSession>().AddToScore(scoreValue);
            Destroy(gameObject);
        }
    }
}
