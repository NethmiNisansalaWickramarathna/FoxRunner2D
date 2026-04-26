using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    public float scrollSpeed = 5f;
    public float width = 17.5f; // Oyage image eke niwaradi width eka

    void Update()
    {
        // 1. Digatama wamata move wenawa
        transform.Translate(Vector3.left * scrollSpeed * Time.deltaTime);

        // 2. Loop Logic
        // Image eka sampurnayenma screen eken wamata giyama 
        // (Center pivot nisa Width eke bāgayak screen eken pitata yanna ona)
        if (transform.position.x <= -(width / 2))
        {
            // Image eka peliye anthimatama geniyanna
            float newPosX = transform.position.x + (3 * width);
            transform.position = new Vector3(newPosX, transform.position.y, transform.position.z);
        }
    }
}