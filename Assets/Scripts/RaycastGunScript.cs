using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastGunScript : MonoBehaviour
{
    [SerializeField] Transform gunEndPos, gunPos;
    float nextShoot, fireRate, userInput, rotationSpeed;
    Quaternion rotation;

    private void Start()
    {
        nextShoot = 0f;
        fireRate = 1f;
        rotationSpeed = 100f;
    }

    private void FixedUpdate()
    {
        if (Input.GetButton("Fire1") && Time.time > nextShoot)
        {
            Debug.Log("Shooting");
            nextShoot = Time.time + fireRate;
            Vector3 shootDir = (gunPos.position - gunEndPos.position).normalized;
            BulletRayCastScript.Shoot(gunEndPos.position, shootDir * -1);
        }
        userInput = Input.GetAxis("Horizontal");
        rotation = Quaternion.Euler(0f, 0f, userInput * rotationSpeed * Time.deltaTime * -1);
        transform.rotation *= rotation;
    }
}
