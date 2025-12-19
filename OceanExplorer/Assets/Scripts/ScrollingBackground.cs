using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{

    [SerializeField] float scrollSpeed = -0.02f;
    Material backgroundMaterial;
    Vector2 offset;

    void Start()
    {
        backgroundMaterial = GetComponent<Renderer>().material;
        offset = new Vector2(0f, scrollSpeed);
    }

    void Update()
    { 
        backgroundMaterial.mainTextureOffset += offset * Time.deltaTime;
    }
}
