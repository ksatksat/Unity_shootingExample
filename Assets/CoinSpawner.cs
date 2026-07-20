using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    bool isSpawned = false;
    Transform tr;
    public GameObject go;
    void Start()
    {
        tr = this.transform;
    }
    void Update()
    {
        if(!isSpawned)
        {
            int waitTime = Random.Range(1, 3);
            StartCoroutine(Spawn(waitTime));
            go.transform.position = new Vector3(Random.Range(-4, 4), Random.Range(-4, 4), Random.Range(-4, 4));
        }
    }
    IEnumerator Spawn(int waitTime)
    {
        isSpawned = true;
        yield return new WaitForSeconds(waitTime);
        Instantiate(go);
        isSpawned = false;
    }
}
