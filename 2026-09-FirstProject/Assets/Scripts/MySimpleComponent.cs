using UnityEngine; // cette ligne met a disposition la librairie Unity

public class MySimpleComponent : MonoBehaviour
{
    int someInt = 42;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("hello world");

        MyTestFunction();

        Debug.Log("ça y est on a fini");

        bool myCondition = (3 < 4);
        if (myCondition)
        {
            Debug.Log("c'est vrai");

        }

        Debug.Log(someInt);


        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("ceci apparait 1x par frame");
    }

    void MyTestFunction()
    {
        Debug.Log("my name is "+ name);
    }
}
