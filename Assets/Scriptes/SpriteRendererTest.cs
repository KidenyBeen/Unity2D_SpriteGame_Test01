using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteRendererTest : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    Sprite s;
    int spriteIndex = 0;
    Sprite[] sprites;
    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        s = spriteRenderer.sprite;
        //sprites = Resources.LoadAll<Sprite>("");
    }

    // Update is called once per frame
    void Update()
    {
        //if((Time.frameCount %15) ==0 )
        //{
        //    if (++spriteIndex >= sprites.Length) spriteIndex = 0;
        //    spriteRenderer.sprite = sprites[spriteIndex];
        //}
        print(s.border);
        print(s.bounds);
        print(s.packed);
    }
}
