using UnityEngine;
using UnityEngine.UI;

public class SeedManager : MonoBehaviour
{
    private int m_seed;

    public int GetSeed()
    {
        return m_seed;
    }

    public void SetSeed(Slider newSeed)
    {
        m_seed = ((int)newSeed.value);
    }
}
