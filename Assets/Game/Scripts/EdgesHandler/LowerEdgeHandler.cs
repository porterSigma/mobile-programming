using UnityEngine;

public class LowerEdgeHandler : MonoBehaviour
{
    private Camera m_Camera = null;

    private BoxCollider m_BoxCollider = null;

    private void Awake()
    {
        m_Camera = Camera.main;
        m_BoxCollider = GetComponent<BoxCollider>();
    }

    private void Start()
    {
        m_BoxCollider.transform.position = new Vector3(0, -(m_Camera.orthographicSize + transform.localScale.y / 2), 0);
        m_BoxCollider.size = new Vector3(m_Camera.orthographicSize * m_Camera.aspect * 2, 1, 1);
    }
}
