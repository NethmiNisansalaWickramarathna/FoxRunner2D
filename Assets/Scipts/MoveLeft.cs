using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 10f; // Background eke speed ekatama meka danna

    void Update()
    {
        // 1. Wamaṭa move wenna
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        // 2. Screen eken eliyata giyahama Delete (Destroy) wenna
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}