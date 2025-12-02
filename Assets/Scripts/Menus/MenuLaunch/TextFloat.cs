using UnityEngine;
using TMPro;

public class TextFloat : MonoBehaviour
{
    public float amplitude = 10f; // hauteur du mouvement
    public float speed = 2f;      // vitesse
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        transform.localPosition = startPos + Vector3.up * Mathf.Sin(Time.time * speed) * amplitude;
    }
}
