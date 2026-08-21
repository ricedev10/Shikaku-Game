using UnityEngine;

public class Grid : MonoBehaviour
{
    public int Width;
    public int Height;
    public Vector2 Padding;

    [SerializeField] private Transform m_cellPrefab;

    private void Awake()
    {
        CreateGrid();
    }

    private void CreateGrid()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                Transform cell = Instantiate(m_cellPrefab, transform);
                cell.position = new Vector3(
                    x + Padding.x * x,
                    y + Padding.y * y,
                    0);
                cell.name = (x + y * Height).ToString();
            }
        }
    }
}
