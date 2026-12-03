using Unity.VisualScripting;
using UnityEngine;

public class Play : MonoBehaviour
{
    [SerializeField] private GameObject m_menuUI;
    [SerializeField] private GameManager m_manager;
    [SerializeField] private Camera m_camera;

    public void OnPlay()
    {
        m_menuUI.SetActive(false);
        m_manager.Init();
    }

}
