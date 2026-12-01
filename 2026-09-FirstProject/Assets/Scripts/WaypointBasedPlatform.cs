using UnityEngine;

public class WaypointBasedPlatform : MonoBehaviour
{
    public float moveSpeed;
    public GameObject platform;
    public Transform platformTransform;
    public GameObject[] waypoints;

    int lastKnownWaypoint;
    float lastWaypointTimestamp;
    Vector3 positionA;
    Vector3 positionB;

    bool paused;
    float customTime; // écoulement du temps, mais influencé par la pause

    void TutorialOnLoops()
    {
        bool myCondition = true;
        bool myOtherCondition = true;

        if (myCondition)
        {
            // DoStuff();
        }

        else if (myOtherCondition)
        {
            // DoStuff();
        }

        else
        {
            // DoStuff();
        }

        while (myCondition)
        {
            // DoStuff();

            // WARNING: toujours s'assurer que la condition peut redevenir fausse !
        }

        int counter = 0;
        while (counter < 20)
        {
            // DoStuff();

            counter++;
        }

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (i == 3)
            {
                continue; // arrête l'itération en cours, en sautant le code restant
            }

            if (i == 6)
            {
                break; // arrête l'itération en cours ET toute la boucle. On sort.
            }

            Debug.Log(waypoints[i].transform.position);
            waypoints[i].transform.Translate(Vector3.up);
        }

        // je veux afficher la position du troisième waypoint
        Debug.Log(waypoints[2].transform.position);

        // je veux afficher la taille de la liste
        Debug.Log(waypoints.Length);

        Debug.Log(waypoints[waypoints.Length].transform.position);
            // erreur

        Debug.Log(waypoints[waypoints.Length - 1].transform.position);
            // ça marche, et pointe sur le dernier élément (8)
    }

    void Start()
    {
        lastKnownWaypoint = 0;
        lastWaypointTimestamp = 0f;
        customTime = 0f;

        paused = false;
    }

    void Update()
    {
        InputUpdate();
        MovementUpdate();
    }

    void InputUpdate()
    {
        // vérifier la barre espace
        // si j'appuie dessus, je mets le jeu sur pause
        // (ou j'arrête la pause)

        bool isKeyJustPressed = Input.GetKeyDown(KeyCode.Space);
        if (isKeyJustPressed)
        {
            paused = !paused;
        }
    }

    void MovementUpdate()
    {
        // je ne veux procéder au mouvement que si on est pas sur pause
        if (paused) return;

        // écoulement manuel du temps, seulement si le jeu n'est pas en pause
        customTime += Time.deltaTime;

        // on détermine l'index du point de destination actuel : c'est celui de notre point de départ +1
        int destination = (lastKnownWaypoint + 1) % waypoints.Length;
        // ligne commentée : les deux approches sont fonctionnellement identiques
        // (soit modulo, soit condition)
        //if (destination == waypoints.Length) destination = 0;

        // on détermine les positions de départ et d'arrivée pour la section actuelle
        positionA = waypoints[lastKnownWaypoint].transform.position;
        positionB = waypoints[destination].transform.position;

        // quelle distance à parcourir sur ce segment ?
        float dist = Vector3.Distance(positionA, positionB);

        // combien de temps dois-je mettre pour aller d'un point au suivant ?
        float travelTimeBetweenTwoPoints = dist / moveSpeed;
        // depuis combien de temps ai-je démarré le point actuel ?

        float timeSinceStartedThisWaypoint = customTime - lastWaypointTimestamp;
        // par conséquent, à quel ratio du déplacement actuel en est-on ? (entre 0 et 1)
        float progress = timeSinceStartedThisWaypoint / travelTimeBetweenTwoPoints;

        // connaissant le ratio, les points de départ et d'arrivée, je bouge ma plateforme
        Vector3 desiredPosition = Vector3.LerpUnclamped(positionA, positionB, progress);
        platform.transform.position = desiredPosition;

        // la section actuelle est-elle finie ? si oui, on passe à la suivante
        if (progress >= 1)
        {
            // on s'intéresse désormais au waypoint suivant
            lastKnownWaypoint++;
            // on fait attention, le point #10 n'existe pas, on doit revenir à 0
            if (lastKnownWaypoint == waypoints.Length) lastKnownWaypoint = 0;

            // on marque en mémoire le temps auquel on a fait ce changement
            // (reset du chronomètre)
            lastWaypointTimestamp = customTime;
        }
    }
}
