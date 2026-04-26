using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    public float speed = 10f;

    void Update()
    {
        // Vector3.left kiyanne -X direction eka (Wam paththata)
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        // Screen eken eliyata giyama (x < -15) delete karanna nathan memory full wenawa
        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}