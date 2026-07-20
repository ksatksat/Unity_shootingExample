using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Vector3 shootDir;

    public void Setup(Vector3 shootDir)
    {
        //without "* -1" bullet goes backwards
        this.shootDir = shootDir * -1;
        transform.eulerAngles = new Vector3(0f, 0f, GetAngleFromVectorFloat(shootDir) + 90f);
        Destroy(gameObject, 10f);
    }

    void FixedUpdate()
    {
        float moveSpeed = 20f;
        transform.position += shootDir * moveSpeed * Time.deltaTime;
    }

    ///this was equation taken from CodeMonkey
    ///https://www.youtube.com/watch?v=Nke5JKPiQTw
    ///it is to make bullet look at direction of gun barrel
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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        collision.gameObject.GetComponent<Renderer>().material.color = Color.red;
        Destroy(gameObject);
    }
}
