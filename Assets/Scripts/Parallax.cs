using System;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    public float speed = 0.05f;
    
    // !impornat - this should be the width of your background
    public float imageWidth = 28.8f;
    
    public Transform[] backgrounds;
    
    void Start()
    {
        // Get children of the object this script is attached to

        backgrounds = new Transform[3];
        backgrounds[0] = transform.GetChild(0);
        backgrounds[1] = transform.GetChild(1);
        backgrounds[2] = transform.GetChild(2);
    }

    private void LateUpdate()
    {
        // for each child, ryn the function
        foreach (Transform bg in backgrounds)
        {
            ScrollBG(bg);
        }
    }
    
    //Scrolls each background child seperately
    private void ScrollBG(Transform bg)
    {
        // move the background
        bg.Translate(Vector2.left * speed * Time.deltaTime);
        
        // check if the background is fully off screen on left
        if (bg.transform.position.x < -imageWidth * 1.5f)
        {
            // move background off screen on right
            Vector2 pos = new Vector2(imageWidth * 1.5f, bg.transform.position.y);
            bg.transform.position = pos;
        }
    }
}
