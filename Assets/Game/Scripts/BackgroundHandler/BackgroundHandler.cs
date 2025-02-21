using UnityEngine;

public class BackgroundHandler : MonoBehaviour
{
    private Camera m_Camera = null;

    private SpriteRenderer m_SpriteRenderer = null;

    private void Awake()
    {
        m_Camera = Camera.main;
        m_SpriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (m_Camera != null && m_SpriteRenderer != null)
        {
            float screenHeight = 2f * m_Camera.orthographicSize;
            float screenWidth = screenHeight * m_Camera.aspect;

            Vector2 spriteSize = m_SpriteRenderer.sprite.bounds.size;

            float scaleX = screenWidth / spriteSize.x;
            float scaleY = screenHeight / spriteSize.y;

            transform.localScale = new Vector3(scaleX, scaleY, 1);

            m_SpriteRenderer.enabled = true;
        }  
    }
}
