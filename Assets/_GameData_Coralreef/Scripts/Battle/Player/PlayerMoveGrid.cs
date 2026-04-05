using Unity.VisualScripting;
using UnityEngine;

public class PlayerMoveGrid : MonoBehaviour
{
    [SerializeField]
    private int gridNum_x = 5;
    [SerializeField]
    private int gridNum_y = 5;
    [SerializeField]
    private float gridWidth = 1f;
    [SerializeField]
    private float gridHeight = 1f;
    private int[] currentPlayerGrid = new int[2];
    [SerializeField]
    private int initialPlayerGrid_x = 3;
    [SerializeField]
    private int initialPlayerGrid_y = 3;
    private Vector3 pos;

    public bool CanMove = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPlayerGrid[0] = initialPlayerGrid_x;
        currentPlayerGrid[1] = initialPlayerGrid_y;
        Debug.Log($"currentPlayerGrid: {currentPlayerGrid[0]}, {currentPlayerGrid[1]}");
        pos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (CanMove)
        {
            Move();
        }
        
    }

    void Move()
    {
        //左上が1，1
        if (Input.GetKeyDown(KeyCode.W))
        {
            if (currentPlayerGrid[1] <= 1) return;
            currentPlayerGrid[1] -= 1;
            pos.y += gridHeight;
            transform.position = pos;
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            if (currentPlayerGrid[1] >= gridNum_y) return;
            currentPlayerGrid[1] += 1;
            pos.y -= gridHeight;
            transform.position = pos;
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            if (currentPlayerGrid[0] <= 1) return;
            currentPlayerGrid[0] -= 1;
            pos.x -= gridWidth;
            transform.position = pos;
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            if (currentPlayerGrid[0] >= gridNum_x) return;
            currentPlayerGrid[0] += 1;
            pos.x += gridWidth;
            transform.position = pos;
        }
    }
}
