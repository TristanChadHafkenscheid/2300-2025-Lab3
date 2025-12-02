using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyFirstScript : MonoBehaviour
{
    // Variables

    public string myMessage = "content content content";
    public int number1 = 1;
    public float number2 = 2.5f;
    public bool myBool = true;






    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if(number1 > number2)
        { // do this

            Debug.Log(myMessage);

        } else

        {

            Debug.LogError("FALSE!!");
        }

        
    }
}
