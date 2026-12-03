using UnityEngine;

public class PlayerLoadin : MonoBehaviour
{

    [SerializeField] private GameObject m_player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_player.transform.position = GetComponent<Transform>().position;
    }
}
