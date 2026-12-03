using UnityEngine;

public class GameManager : MonoBehaviour
{

    [SerializeField] private ShapeSpawner m_land;
    [SerializeField] private MazeGeneration m_maze;
    [SerializeField] private GameObject m_startMenu;

    private void Start()
    {
        m_startMenu.SetActive(true);
    }

    public void Init()
    {
        m_land.GenerateLand();
        m_maze.Init();
    }
}
