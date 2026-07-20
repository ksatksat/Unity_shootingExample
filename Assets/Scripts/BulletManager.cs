using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletManager : MonoBehaviour
{
    TargetScript targetScript;
    public TargetScript target;

    //private void Awake()
    //{
    //    targetScript = target.GetComponent<TargetScript>();
    //}

    //void Start()
    //{
    //    targetScript = target.GetComponent<TargetScript>();
    //}

    void Update()
    {
        
    }

    public void ShakeTargetFromBulletManager()
    {
        Debug.Log("ShakeTargetFromBulletManager()");
        targetScript.ShakeTarget();
    }
}
