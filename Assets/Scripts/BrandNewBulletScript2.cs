using UnityEngine;

public class BrandNewBulletScript2 : MonoBehaviour
{
    public void Setup(Vector3 shootDir)
    {
        Rigidbody2D rb2d = GetComponent<Rigidbody2D>();
        float moveSpeed = 30f;
        rb2d.AddForce(shootDir * moveSpeed, ForceMode2D.Impulse);
        transform.eulerAngles = new Vector3(0f, 0f, GetAngleFromVectorFloat(shootDir));
        Destroy(gameObject, 8f);
    }

    public float GetAngleFromVectorFloat(Vector3 dir)
    {
        dir = dir.normalized;
        float n = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (n < 0)
        {
            n += 360f;
        }
        return n;
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        BrandNewTargetScript brandNewTargetScript = collider.GetComponent<BrandNewTargetScript>();
        if (brandNewTargetScript != null)
        {
            brandNewTargetScript.ShakeTarget();
            Destroy(gameObject);
        }
    }
}
