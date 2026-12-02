using UnityEngine;

public class Background : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float scrollSpeed = 3f;
    private float height;
    private Transform[] backgrounds;


    void Start()
    {

        backgrounds = new Transform[3];

        for (int i = 0; i<transform.childCount; i++)
        {
            backgrounds[i] = transform.GetChild(i);
        }


        height = backgrounds[0]
            .GetComponent<SpriteRenderer>()
            .bounds.size.y;

    }

    // Update is called once per frame
    void Update()
    {
        foreach (Transform bg in backgrounds)
        {
            bg.position += Vector3.down
                * scrollSpeed * Time.deltaTime;

            if (bg.position.y <= -height)
            {
                bg.position += Vector3.up * height * 2;
            }
        }
    }
}
