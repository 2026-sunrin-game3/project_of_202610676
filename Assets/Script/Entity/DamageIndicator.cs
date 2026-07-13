using System.Collections;
using UnityEngine;

public class DamageIndicator : MonoBehaviour
{
    const float riseSpeed = 1.5f;
    const float lifetime = 0.8f;

    TextMesh text;

    public static void Spawn(Vector3 position, float damage, bool isCrit = false)
    {
        position += new Vector3(Random.Range(-0.2f, 0.2f), 0.5f, 0f);

        GameObject go = new GameObject("DamageIndicator");
        go.transform.position = position;

        TextMesh mesh = go.AddComponent<TextMesh>();
        mesh.text = Mathf.RoundToInt(damage).ToString();
        mesh.characterSize = 0.15f;
        mesh.fontSize = 48;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = isCrit ? new Color(1f, 0.3f, 0.2f) : Color.white;

        go.GetComponent<MeshRenderer>().sortingOrder = 100;

        if (isCrit)
        {
            go.transform.localScale = Vector3.one * 1.4f;
        }

        go.AddComponent<DamageIndicator>().Init(mesh);
    }

    void Init(TextMesh textMesh)
    {
        text = textMesh;
        StartCoroutine(Animate());
    }

    IEnumerator Animate()
    {
        float timer = 0;
        Vector3 startPos = transform.position;
        Color startColor = text.color;

        while (timer < lifetime)
        {
            timer += Time.deltaTime;
            float t = timer / lifetime;

            transform.position = startPos + Vector3.up * riseSpeed * t;
            text.color = new Color(startColor.r, startColor.g, startColor.b, 1 - t);

            yield return null;
        }

        Destroy(gameObject);
    }
}
