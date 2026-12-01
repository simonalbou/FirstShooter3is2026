using UnityEngine;

public class MinMaxBasedElevator : MonoBehaviour
{
    public float travelTime;
    public GameObject limitA;
    public GameObject limitB;

    //public Vector3 someVector;
    //public Color someColor;
    public AnimationCurve movementCurve;

    //Vector3 positionA, positionB; // fonctionnellement identique aux déclarations ci-dessous
    Vector3 positionA;
    Vector3 positionB;

    // Update is called once per frame
    void Update()
    {
        positionA = limitA.transform.position;
        positionB = limitB.transform.position;

        Vector3 desiredPosition = Vector3.zero;
        // objectif : trouver la valeur de desiredPosition

        // wayBackProgress représente un aller-retour complet.
        // à 0, on part du point A.
        // à 0.5, on est sur B.
        // à 1, on est revenu sur A.
        float wayBackProgress = Time.time % travelTime; // entre 0 et travel time
        wayBackProgress /= travelTime; // entre 0 et 1

        // étant donné l'info du ratio sur un aller-retour complet,
        // on en déduit la progression entre A et B.
        // C'est à dire, un float tel que 0 = A, 1 = B.
        float progress = wayBackProgress * 2.0f;
        if (progress > 1) progress = 2.0f - progress;

        float smoothProgress = movementCurve.Evaluate(progress);

        desiredPosition = Vector3.LerpUnclamped(positionA, positionB, smoothProgress);

        transform.position = desiredPosition;
    }
}
