using System;
using UnityEngine;
using UnityEngine.Tilemaps;

[DefaultExecutionOrder(-1)]
public class Board : MonoBehaviour
{
    public Tilemap tilemap { get; private set; }
    public Piece activePiece { get; private set; }
    public TetrominoData nextTetrominoData;

    public TetrominoData[] tetrominoes;
    public Vector2Int boardSize = new Vector2Int(10, 20);
    public Vector3Int spawnPosition = new Vector3Int(-1, 8, 0);

    [SerializeField]
    private Tilemap nextPiecePreviewTilemap;

    public event EventHandler OnGameOver;
    public event EventHandler<EventLinePos> OnLineFull;

    public class EventLinePos: EventArgs
    {
       public Vector3Int POSITION;
    }
    public  bool isGameOver { get; private set; }
    public RectInt Bounds
    {
        get
        {
            Vector2Int position = new Vector2Int(-boardSize.x / 2, -boardSize.y / 2);
            return new RectInt(position, boardSize);
        }
    }

    private void Awake()
    {
        tilemap = GetComponentInChildren<Tilemap>();
        activePiece = GetComponentInChildren<Piece>();

        for (int i = 0; i < tetrominoes.Length; i++) {
            tetrominoes[i].Initialize();
        }
    }

    private void Start()
    {
        GenerateNextTetromino();
        SpawnPiece();
    }

    public void SpawnPiece()
    {
        // Используем уже заготовленную nextTetrominoData

        if (isGameOver) return;
        TetrominoData data = nextTetrominoData;

        activePiece.Initialize(this, spawnPosition, data);

        if (IsValidPosition(activePiece, spawnPosition))
        {
            Set(activePiece);
            // После спавна — сразу готовим новую "следующую"
            GenerateNextTetromino();
        }
        else
        {
            GameOver();
        }
    }
    private void GenerateNextTetromino()
    {
        int random = UnityEngine.Random.Range(0, tetrominoes.Length);
        nextTetrominoData = tetrominoes[random];
        UpdateNextPiecePreview();
    }

    public void UpdateNextPiecePreview()
    {
        if (nextPiecePreviewTilemap == null) return;

        nextPiecePreviewTilemap.ClearAllTiles();

       // if (nextTetrominoData == null) return;

        // Центрируем фигуру в preview-области
        Vector3Int previewPosition = Vector3Int.zero; // можно сдвинуть, если нужно

        foreach (var cell in nextTetrominoData.cells)
        {
            Vector3Int drawPos = previewPosition + (Vector3Int)cell;
            nextPiecePreviewTilemap.SetTile(drawPos, nextTetrominoData.tile);
        }
    }
    public void GameOver()
    {
        // tilemap.ClearAllTiles();
        if (isGameOver) return;
        isGameOver = true;
        OnGameOver?.Invoke(this, EventArgs.Empty);
    }

    public void RestartGame()
    {
        isGameOver = false;
    }

    public void Set(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + piece.position;
            tilemap.SetTile(tilePosition, piece.data.tile);
        }
    }

    public void Clear(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + piece.position;
            tilemap.SetTile(tilePosition, null);
        }
    }

    public bool IsValidPosition(Piece piece, Vector3Int position)
    {
        RectInt bounds = Bounds;

        // The position is only valid if every cell is valid
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int tilePosition = piece.cells[i] + position;

            // An out of bounds tile is invalid
            if (!bounds.Contains((Vector2Int)tilePosition)) {
                return false;
            }

            // A tile already occupies the position, thus invalid
            if (tilemap.HasTile(tilePosition)) {
                return false;
            }
        }

        return true;
    }

    public void ClearLines()
    {
        RectInt bounds = Bounds;
        int row = bounds.yMin;

        // Clear from bottom to top
        while (row < bounds.yMax)
        {
            // Only advance to the next row if the current is not cleared
            // because the tiles above will fall down when a row is cleared
            if (IsLineFull(row)) {
                LineClear(row);
            } else {
                row++;
            }
        }
    }

    public bool IsLineFull(int row)
    {
        RectInt bounds = Bounds;
        Vector3Int pos = Vector3Int.zero;
        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            pos = position;
            // The line is not full if a tile is missing
            if (!tilemap.HasTile(position)) {
                return false;
            }
        }

        Vector3Int lineCenter = new Vector3Int((int)bounds.center.x, row, 0);
        OnLineFull?.Invoke(this, new EventLinePos {POSITION = lineCenter });
        return true;
    }

    public void LineClear(int row)
    {
        RectInt bounds = Bounds;

        // Clear all tiles in the row
        for (int col = bounds.xMin; col < bounds.xMax; col++)
        {
            Vector3Int position = new Vector3Int(col, row, 0);
            tilemap.SetTile(position, null);
        }

        // Shift every row above down one
        while (row < bounds.yMax)
        {
            for (int col = bounds.xMin; col < bounds.xMax; col++)
            {
                Vector3Int position = new Vector3Int(col, row + 1, 0);
                TileBase above = tilemap.GetTile(position);

                position = new Vector3Int(col, row, 0);
                tilemap.SetTile(position, above);
            }

            row++;
        }
    }

}
