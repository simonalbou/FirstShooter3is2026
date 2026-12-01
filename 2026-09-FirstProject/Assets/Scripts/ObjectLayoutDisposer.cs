using UnityEngine;

public class ObjectLayoutDisposer : MonoBehaviour
{
    public GameObject[] cubes;

    void Version_1()
    {
        int i = 0;
        while (i < cubes.Length)
        {
            // bouger sur le côté
            cubes[i].transform.Translate(Vector3.right * i);

            // bouger un cube sur deux vers le haut
            if (i % 2 == 0)
            {
                cubes[i].transform.Translate(Vector3.up * 2);
            }

            i++;
        }
    }

    // ternaire : structure conditionnelle pour déterminer une valeur
    // (condition) ? resultatSiTrue : resultatSiFalse;
    void Start()
    {
        for (int i = 0; i < cubes.Length; i++)
        {
            float verticalMovement = (i%2 == 0) ? 2 : 0;
            cubes[i].transform.Translate(i, verticalMovement, 0);
        }
    }
}
