using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletRayCastScript
{
    public static void Shoot(Vector3 shootPosition, Vector3 shootDirection)
    {
        Debug.Log("BulletRayCastScript");
        RaycastHit2D rayCastHit2D = Physics2D.Raycast(shootPosition, shootDirection);
        if (rayCastHit2D.collider != null)
        {
            //hit!
            RaycastTargetScript raycastTargetScript = rayCastHit2D.collider.GetComponent<RaycastTargetScript>();
            if (raycastTargetScript != null)
            {
                raycastTargetScript.ShakeTarget();
            }
        }
    }
}
