using UnityEngine;

public class SimpleController : MonoBehaviour
{
    #region variables publiques

    #region values

    [Header("Values")]
    [Range(0, 15)]
    public float speed;
    [Tooltip("Vitesse de la rotation de caméra, en degrés par seconde.")]
    public float cameraSensitivity;

    #endregion values

    #region references

    [Header("References")]
    public Transform rootTransform;
    public Transform headTransform;
    public Transform spawnPoint;
    public Transform ballFolder;
    public GameObject projectilePrefab;

    #endregion references

    #endregion variables publiques

    void Update()
    {
        MovementUpdate();
        RotationUpdate();
        ShootUpdate();  
    }

    void MovementUpdate()
    {
        Vector3 movement = Vector3.zero;

        /**
        if (Input.GetKey(KeyCode.W)) movement.z++;
        if (Input.GetKey(KeyCode.S)) movement.z--;
        if (Input.GetKey(KeyCode.A)) movement.x--;
        if (Input.GetKey(KeyCode.D)) movement.x++;
        /**/

        movement.x = Input.GetAxis("Horizontal");
        movement.z = Input.GetAxis("Vertical");

        if (movement == Vector3.zero) return;

        // si on atteint cette ligne, c'est qu'on a bien un mouvement non-nul

        if (movement.magnitude > 1) movement = movement.normalized;

        rootTransform.Translate(movement * speed * Time.deltaTime, Space.Self);
    }

    void RotationUpdate()
    {
        float bodyRotation = Input.GetAxis("Mouse X");
        rootTransform.Rotate(
            Vector3.up, 
            bodyRotation * cameraSensitivity * Time.deltaTime);

        float headRotation = Input.GetAxis("Mouse Y");
        headTransform.Rotate(
            Vector3.right,
            -1f * headRotation * cameraSensitivity * Time.deltaTime);
    }

    void ShootUpdate()
    {
        // vérifier que l'utilisateur appuie sur espace
        // GetButtonDown vérifie l'action telle que définie dans les Project Settings,
        // là où GetKeyDown aurait vérifié le hardware (touche du clavier spécifique)
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Debug.Log("pew pew");

        // récupère le prefab et instancie-le
        GameObject newBall = Instantiate(projectilePrefab, spawnPoint.position, spawnPoint.rotation);
        newBall.name = "My Projectile";
        newBall.transform.SetParent(ballFolder);
    }
}
