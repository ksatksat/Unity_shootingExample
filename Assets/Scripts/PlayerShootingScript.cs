using UnityEngine;

public class PlayerShootingScript : MonoBehaviour
{
    public Transform bulletPrefab, gunEndPoint;
    float nextShoot, fireRate, userInput, rotationSpeed;
    Quaternion rotation;

    void Start()
    {
        fireRate = 1f;
        nextShoot = 0f;
        rotationSpeed = 100f;
    }

    void FixedUpdate()
    {
        if (Input.GetButton("Fire1") && Time.time > nextShoot)
        {
            nextShoot = Time.time + fireRate;
            PlayerShootProjectiles();
        }
        userInput = Input.GetAxis("Horizontal");
        rotation = Quaternion.Euler(0f, 0f, userInput * rotationSpeed * Time.deltaTime * -1);
        transform.rotation *= rotation;
    }

    private void PlayerShootProjectiles()
    {
        Transform bulletTransform = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Vector3 shootDir = (transform.position - gunEndPoint.position).normalized;
        bulletTransform.GetComponent<Bullet>().Setup(shootDir);
    }
}
