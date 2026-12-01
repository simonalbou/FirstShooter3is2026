using UnityEngine;

[System.Serializable]
public enum AttackType
{
    Physical = 0,
    Ranged = 1,
    Magic = 2
}

public class ObjectMover : MonoBehaviour
{
    public AttackType myAttackType;

    // les deux versions reviennent au même :
    // elles sont sérialisées, c'est à dire accessibles dans l'inspector

    //[SerializeField] float speed = 3.0f;
    public float speed = 3.0f;
    public Space myReferential;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("my speed is " + speed.ToString());
        
        //public int someValue; // interdit, erreur

        // Opérations mathématiques possibles :
        /*
        speed = 7.0f; // assignation
        speed = speed + 1.0f; // elle devient égale à 8
        speed += 2.0f; // elle devient égale à 10
        speed -= 1.0f; // elle vaut maintenant 9
        speed *= 0.5f; // elle vaut maintenant 4.5
        speed /= 2.0f; // elle vaut maintenant 2.25
        */

        /*
        float myFloat = 3.5f;
        string myText = "hello world";
        bool myFact = true;

        Debug.Log("my float value is " + myFloat.ToString());
        Debug.Log("my text value is " + myText);
        Debug.Log("my bool value is " + myFact.ToString());
        */
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("my speed is " + speed.ToString());

        //Debug.Log(transform.position.y.ToString());

        //transform.position.y += speed;

        Vector3 myMovement =
            Vector3.up
            * speed
            * Time.deltaTime;

        /*
        Vector3 myMovement = new Vector3();
        myMovement.x = 0;
        myMovement.y = speed * Time.deltaTime;
        myMovement.z = 0;
        */

        transform.Translate(myMovement, myReferential);
    }
}
