using UnityEngine;

public class HorizontalMoverSimple : MonoBehaviour
{
    public float speed = 3f;
    public float range = 6f;

    private Vector3 startPos;
    private int direction = 1;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * direction * Time.deltaTime);

        float dist = transform.position.x - startPos.x;

        if (dist >= range)
            direction = -1;
        else if (dist <= -range)
            direction = 1;
    }
}
