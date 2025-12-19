using System.Collections;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Player : MonoBehaviour
{
    [SerializeField] float speed = 10f;

    Vector2 playerPosition;

    Camera mainCamera;

    void Start()
    { 
        mainCamera = Camera.main;
    }

    void Move()
    {
        float horizontal = Input.GetAxis("Horizontal");

        Vector2 movement = new Vector2(horizontal, 0f) * speed * Time.deltaTime;

        transform.Translate(movement);
    }

    private void WrapPlayer()
    {
        Vector3 viewportPosition = mainCamera.WorldToViewportPoint(transform.position);

        if (viewportPosition.x > 1f)
        {
            viewportPosition.x = 0f;
        }
        else if (viewportPosition.x < 0f)
        {
            viewportPosition.x = 1f;
        }

        transform.position = mainCamera.ViewportToWorldPoint(viewportPosition);
    }

    void Update()
    {
        Move();
        WrapPlayer();
    }
}