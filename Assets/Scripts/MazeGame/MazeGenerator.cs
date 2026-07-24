using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using Unity.VisualScripting;

public class MazeGenerator : MonoBehaviour
{

    public enum CellType
    {
        Wall,
        Path
    }
    [SerializeField] private Transform topRightBound;
    [SerializeField] private Transform bottomLeftBound;
    [SerializeField] private float wallGap = 1f;
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject collectableItem;
    [SerializeField] private float collectableItemChance;

    private int mazeWidth;
    private int mazeHeight;


    private CellType[,] mazeGrid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        mazeWidth = Mathf.RoundToInt((topRightBound.position.x - bottomLeftBound.position.x) / wallGap);
        mazeHeight = Mathf.RoundToInt((topRightBound.position.y - bottomLeftBound.position.y) / wallGap);
        mazeGrid = new CellType[mazeWidth, mazeHeight];
        GenerateMaze();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void GenerateMaze()
    {
        int searchLimit = 1000;
        int searchNum = 0;
        for (int x = 0; x < mazeWidth; x++)
        {
            for (int y = 0; y < mazeHeight; y++)
            {
                mazeGrid[x, y] = CellType.Wall;
            }
        }

        int startX = mazeWidth / 2;
        int startY = mazeHeight / 2;
        mazeGrid[startX, startY] = CellType.Path;

        Vector2Int nextGenPos = FindEvenWalledPos();
        while (nextGenPos.x != -1 || searchNum > searchLimit)
        {
            DrawRandomPath(nextGenPos);
            mazeGrid[nextGenPos.x, nextGenPos.y] = CellType.Path;
            nextGenPos = FindEvenWalledPos();
            searchNum++;
        }
        if (searchNum > searchLimit)
        {
            Debug.Log("Something went wrong");
        }

        mazeGrid[startX, startY] = CellType.Wall;

        for (int x = 0; x < mazeWidth; x++)
        {
            for (int y = 0; y < mazeHeight; y++)
            {
                if (mazeGrid[x, y] != CellType.Wall)
                {
                    Instantiate(wallPrefab, new Vector3((x+0.5f) * wallGap + bottomLeftBound.position.x, (y+0.5f) * wallGap + bottomLeftBound.position.y, 0), Quaternion.identity);
                }
                else
                {
                    if (Random.Range(0f, 1f) < collectableItemChance)
                    {
                        Instantiate(collectableItem, new Vector3((x+0.5f) * wallGap + bottomLeftBound.position.x, (y+0.5f) * wallGap + bottomLeftBound.position.y, 0), Quaternion.identity);
                    }
                }
            }
        }
    }

    void DrawPathSegment(Vector2Int start, Vector2Int end)
    {
        mazeGrid[start.x, start.y] = CellType.Path;
        mazeGrid[end.x, end.y] = CellType.Path;
        mazeGrid[(start.x + end.x)/2, (start.y + end.y)/2] = CellType.Path;
    }

    bool IsValidPos(Vector2Int position)
    {
        return 0 <= position.x && position.x < mazeWidth &&
                0 <= position.y && position.y < mazeHeight;
    }

    void DrawRandomPath(Vector2Int start)
    {
        if (mazeGrid[start.x, start.y] == CellType.Path)
            return;
        int nextDir = Random.Range(0, 3);
        
        switch (nextDir)
        {
            case 0:
                if (IsValidPos(start + Vector2Int.right * 2))
                {
                    DrawPathSegment(start, start + Vector2Int.right * 2);
                    DrawRandomPath(start + Vector2Int.right * 2);
                }
                break;
            
            case 1:
                if (IsValidPos(start + Vector2Int.left * 2))
                {
                    DrawPathSegment(start, start + Vector2Int.left * 2);
                    DrawRandomPath(start + Vector2Int.left * 2);
                }
                break;
            case 2:
                if (IsValidPos(start + Vector2Int.up * 2))
                {
                    DrawPathSegment(start, start + Vector2Int.up * 2);
                    DrawRandomPath(start + Vector2Int.up * 2);
                }
                break;
            
            case 3:
                if (IsValidPos(start + Vector2Int.down * 2))
                {
                    DrawPathSegment(start, start + Vector2Int.down * 2);
                    DrawRandomPath(start + Vector2Int.down * 2);
                }
                break;
            
            default:
                return;
        }
    }

    Vector2Int FindEvenWalledPos()
    {
        for (int x = 0; x < mazeWidth; x+=2)
        {
            for (int y = 0; y < mazeHeight; y+=2)
            {
                if (mazeGrid[x, y] == CellType.Wall)
                {
                    return new Vector2Int(x, y);
                }
            }
        }
        return new Vector2Int(-1, -1); // None left, impossible value
    }

}
