using TMPro;
using Unity.VisualScripting;
using UnityEngine;


public class SeedCounter : MonoBehaviour
{

    [SerializeField] private SeedManager m_seedM;
    [SerializeField] private TextMeshProUGUI m_text;

    // Update is called once per frame
    void Update()
    {
        m_text.SetText(m_seedM.GetSeed().ToString());
    }
}
