using UnityEngine;

public class BulletScript : MonoBehaviour
{
    Vector3 shootDir;
    //public GameObject target;
    //TargetScript targetScript;
    public BulletManager bulletManager;
    BulletManager bulletManagerScript;

    //private void Awake()
    //{
    //    //targetScript = target.GetComponent<TargetScript>();
    //    bulletManagerScript = bulletManagerGO.GetComponent<BulletManager>();
    //}
    //private void Start()
    //{
    //    bulletManagerScript = bulletManagerGO.GetComponent<BulletManager>();
    //}

    public void Setup(Vector3 shootDir)
    {
        this.shootDir = shootDir * -1f;
        transform.eulerAngles = new Vector3(0f, 0f, GetAngleFromVectorFloat(shootDir) + 90f);
        Destroy(gameObject, 10f);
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

    void FixedUpdate()
    {
        float moveSpeed = 2f;
        transform.position += shootDir * moveSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //targetScript.ShakeTarget();
        bulletManagerScript.ShakeTargetFromBulletManager();
        gameObject.SetActive(false);
        Destroy(gameObject, 3f);
    }
}
