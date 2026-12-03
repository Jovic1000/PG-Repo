using Unity.VisualScripting;
using UnityEngine;

public class Ending : MonoBehaviour
{

    [SerializeField] GameObject m_endingUI;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            Debug.Log("Collide");
            Instantiate(m_endingUI);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
