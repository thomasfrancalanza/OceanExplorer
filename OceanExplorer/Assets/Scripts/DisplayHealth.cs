using UnityEngine;
using TMPro;

public class HealthDisplay : MonoBehaviour
{
    TMP_Text healthText;
    Player player;

    void Start()
    {
        healthText = GetComponent<TMP_Text>();
        player = FindFirstObjectByType<Player>();
    }

    void Update()
    {
        healthText.text = "Health: " + player.GetHealth();
    }
}
