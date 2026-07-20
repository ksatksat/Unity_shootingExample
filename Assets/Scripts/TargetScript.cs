using UnityEngine;
using System.Collections;

public class TargetScript : MonoBehaviour
{
    float speed, amount;
    IEnumerator coroutine;

    public void ShakeTarget()
    {
        Debug.Log("Shaking");
        coroutine = Shake(5f, 5f);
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
            transform.localPosition = new Vector3(x, y, originalPosition.z);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPosition;
    }
}
