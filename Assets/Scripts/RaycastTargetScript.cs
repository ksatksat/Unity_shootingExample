using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastTargetScript : MonoBehaviour
{
    float speed, amount;
    IEnumerator coroutine;

    public void ShakeTarget()
    {
        Debug.Log("Shaking");
        coroutine = Shake(0.5f, 0.5f);
        StartCoroutine(coroutine);
    }

    IEnumerator Shake(float duration, float magnitude)
    {
        Debug.Log("Shaking target");
        Vector3 originalPosition = transform.localPosition;
        float elapsed = 0.0f;
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            transform.localPosition = new Vector3(originalPosition.x + x, originalPosition.y + y, originalPosition.z);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPosition;
    }
}
