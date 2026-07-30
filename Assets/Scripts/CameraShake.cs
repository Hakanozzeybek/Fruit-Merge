using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public static CameraShake instance;

    private Vector3 originalPos;

    private void Awake()
    {
        instance = this;

        originalPos = transform.position;
    }

    public void Shake(float duration, float magnitude)
    {
        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            Vector3 randomPos =
                originalPos +
                (Vector3)Random.insideUnitCircle * magnitude;

            transform.position = randomPos;

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.position = originalPos;
    }
}