using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinMovement : MonoBehaviour
{
    float liveTime = 3f;
    void Start()
    {
        
    }
    void Update()
    {
        transform.position += Vector3.left * Time.deltaTime;
        StartCoroutine(DestroyAfterDelay(liveTime));
    }
    IEnumerator DestroyAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(this.gameObject);
    }
}
