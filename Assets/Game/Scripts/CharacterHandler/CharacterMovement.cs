using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    [SerializeField]
    private float m_Speed = 5f;

    [SerializeField]
    private float edge = 0.7f;

    private Camera m_Camera = null;
    private Animator m_Animator = null;
    private SpriteRenderer m_SpriteRenderer = null;

    private float horizontalLimit;

    private static int Animator_Walk = Animator.StringToHash("WALK");

    void Awake()
    {
        m_Camera = Camera.main;
        m_Animator = GetComponent<Animator>();
        m_SpriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (m_Camera == null)
        {
            Debug.Log("Camera not found");
        }
        else
        {
            horizontalLimit = m_Camera.orthographicSize * m_Camera.aspect - edge;
            transform.position = new Vector3(0, -m_Camera.orthographicSize + edge, 0);
        }
        if (m_SpriteRenderer != null)
        {
            m_SpriteRenderer.enabled = true;
        }
    }

    void FixedUpdate()
    {
        float horizontal = 0f;
        
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector2 touchPos = touch.position;

            float screenWidth = Screen.width;
            float screenHeight = Screen.height;

            if (touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved)
            {
                if (touchPos.x < screenWidth * 0.15f && touchPos.y < screenHeight * 0.33f)
                {
                    horizontal = -1f;
                }
                else if (touchPos.x > screenWidth * 0.85f && touchPos.y < screenHeight * 0.33f)
                {
                    horizontal = 1f;
                }
            }
        }
        else
        {
            horizontal = Input.GetAxis("Horizontal");
        }

        if (transform.position.x > horizontalLimit)
        {
            if (horizontal > 0) horizontal = 0;
        }
        else if (transform.position.x < -horizontalLimit)
        {
            if (horizontal < 0) horizontal = 0;
        }

        float horizontalOffset = m_Speed * Time.fixedDeltaTime * horizontal;

        Vector3 offset3d = new Vector3(horizontalOffset, 0, 0);

        transform.position += offset3d;

        transform.position = new Vector3(transform.position.x, -m_Camera.orthographicSize + edge, 0f);

        if (m_Animator != null)
        {
            bool bWalk = true;
            bool bDir = true;

            bDir = (horizontal >= 0);
            bWalk = horizontal != 0;

            m_SpriteRenderer.flipX = !bDir;

            m_Animator.SetBool(Animator_Walk, bWalk);
        }
    }

    public void ChangeSpeed(float newSpeed)
    {
        m_Speed = newSpeed;
    }

    public float GetSpeed()
    {
        return m_Speed;
    }
}
