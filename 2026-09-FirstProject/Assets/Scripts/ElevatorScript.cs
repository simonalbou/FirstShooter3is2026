using UnityEngine;
using UnityEngine.UIElements;

public class ElevatorScript : MonoBehaviour
{
    public float speed = 0.0f;
    public float maxheight = 0.0f;
    float startingHeight = 0.0f;
    float currentHeight =0.0f;
    bool movingDown = false;

    Vector3 totalMovementVector = Vector3.up;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // récupère la position d'origine sur l'axe Y
        startingHeight = transform.position.y;
        
    }

    // Update is called once per frame
    void Update()
    {
        DirectionUpdate(); // dois-je bouger vers le haut ou le bas ?
        MovementUpdate(); // application du mouvement réel        
    }

    void DirectionUpdate()
    {
        Debug.Log (movingDown);

        /*Compare la hauteur maximale à laquelle l'ascenceur peut aller avec sa position actuelle 
        et dit si l'ascenceur est déjà arrivé en haut dans ce cycle.*/
        if (currentHeight >= startingHeight + maxheight)
            movingDown = true;
        

        /*Compare la position de base de l'ascenceur avec sa position actuelle, 
        et dit si l'ascenceur est déjà arrivé en bas dans ce cycle.*/
        else if (currentHeight <= startingHeight)
            movingDown = false;
    }

    void MovementUpdate()
    {
        /**

        //Si l'ascenceur est déjà arrivé en bas, et est plus bas que sa hauteur maximale,
        // fait monter l'ascenceur
        if(movingDown == false)
        {
            totalMovementVector = Vector3.up*speed*Time.deltaTime;
            if (currentHeight < startingHeight + maxheight)
            {
                transform.Translate(totalMovementVector);
                
                // récupère la position actuelle sur l'axe Y
                currentHeight = transform.position.y;
            }
        }

        
        //Si l'ascenceur est déjà arrivé en haut, et qu'il est plus haut que sa position de base, 
        //fait descendre l'ascenceur
        if(movingDown == true)
        {
            totalMovementVector = Vector3.down*speed*Time.deltaTime;
            if (currentHeight > startingHeight)
            {
                transform.Translate(totalMovementVector);
                
                // récupère la position actuelle sur l'axe Y
                currentHeight = transform.position.y;
            }
        }
        /**/

        // application du movement
        bool isWithinBounds = currentHeight < startingHeight + maxheight;
        if (movingDown)
            isWithinBounds = currentHeight > startingHeight; // on attrivue l'autre valeur si l'ascenseur va vers le bas
        
        if (!isWithinBounds)
            return;

        // calcul du vector
        Vector3 direction = Vector3.up; // valeur par défaut : si l'ascenseur va vers le haut
        if (movingDown) direction = Vector3.down; // on attrivue l'autre valeur si l'ascenseur va vers le bas
        totalMovementVector = direction * speed * Time.deltaTime;

        transform.Translate(totalMovementVector);
        
        // récupère la position actuelle sur l'axe Y
        currentHeight = transform.position.y;
    }
}
