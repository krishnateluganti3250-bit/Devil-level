using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;
    public float duration = 0.2f;
    public float magnitude = 0.2f;

    void Awake()
    {
        Instance = this;
    }

    public void Shake()
    {
        StartCoroutine(DoShake());
    }

    System.Collections.IEnumerator DoShake()
    {
        Vector3 originalPos = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            transform.localPosition = new Vector3(x, y, originalPos.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos;
    }
}