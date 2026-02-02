using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using YG;

public class Piece : MonoBehaviour
{
    public Board board { get; private set; }
    public TetrominoData data { get; private set; }
    public Vector3Int[] cells { get; private set; }
    public Vector3Int position { get; private set; }
    public int rotationIndex { get; private set; }

    public float stepDelay = 1f;
    public float moveDelay = 0.1f;
    public float lockDelay = 0.5f;
    public float leftAndRightDelay = 0.05f;
    float delay;
    private float stepTime;
    private float moveTime;
    private float lockTime;

    [SerializeField] Joystick joystick;
    [SerializeField]
    private InputHandler inputHandler;
    bool isMobile;

    private void Start()
    {
        isMobile = YG2.envir.isMobile;

      


    }
    public void Initialize(Board board, Vector3Int position, TetrominoData data)
    {
        this.data = data;
        this.board = board;
        this.position = position;

        rotationIndex = 0;
        stepTime = Time.time + stepDelay;
        moveTime = Time.time + moveDelay;
        lockTime = 0f;

        if (cells == null) {
            cells = new Vector3Int[data.cells.Length];
        }

        for (int i = 0; i < cells.Length; i++) {
            cells[i] = (Vector3Int)data.cells[i];
        }

       
    }

    private void Update()
    {
        if (board.isGameOver) return;
        board.Clear(this);

        lockTime += Time.deltaTime;

        // === Вращение ===
        if (inputHandler.GetRotateLeft())
        {
            Rotate(-1);
        }
        else if (inputHandler.GetRotateRight())
        {
            Rotate(1);
        }

        // === Хард-дроп ===
        if (inputHandler.GetHardDrop())
        {   
            HardDrop();
         
        }

        // === Движение ===
        if (Time.time > moveTime)
        {
            HandleMoveInputs();
            

        }

        if (Time.time > stepTime)
        {
            Step();
            AudioManager.Instance.PlaySfx(0);
        }

        board.Set(this);

        // Сбрасываем однократные действия
        inputHandler.ResetFrameInput();
    }
  
    private void HandleMoveInputs()
    {

        float horizontal = isMobile ? joystick.Horizontal : Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // === Движение вниз ===
        if (vertical < 0 || MoveDownButton.isHolding)
        {
            if (Move(Vector2Int.down))
            {
                stepTime = Time.time + stepDelay;
                AudioManager.Instance.PlaySfx(0);
            }
        }

        // === Движение влево/вправо ===
        delay += Time.deltaTime;

        if (delay > leftAndRightDelay)
        {
            if (horizontal < 0)
            {
                if (Move(Vector2Int.left))
                {
                    AudioManager.Instance.PlaySfx(2);
                    delay = 0;
                }
            }
            else if (horizontal > 0)
            {
                if (Move(Vector2Int.right))
                {
                    AudioManager.Instance.PlaySfx(2);
                    delay = 0;
                }
            }
        }
    }

    private void Step()
    {
        stepTime = Time.time + stepDelay;

        // Step down to the next row
        Move(Vector2Int.down);

        // Once the piece has been inactive for too long it becomes locked
        if (lockTime >= lockDelay) {
            Lock();
        }
    }

    private void HardDrop()
    {
        while (Move(Vector2Int.down)) {
            continue;
        }
        Vector3 effectPosition = GetTilesWorldCenter();
        Lock();
        Color color = Color.white;
        if (data.tile is Tile tile && tile.sprite != null)
        {
            color = SpriteUtils.GetSpriteAverageColor(tile.sprite);
        }
        AudioManager.Instance.PlaySfx(3);
       
        VisualManager.Instance.CreateFx(0, effectPosition, color);
    }

    private void Lock()
    {
        board.Set(this);
        board.ClearLines();
        board.SpawnPiece();


    }
  
    private bool Move(Vector2Int translation)
    {
        Vector3Int newPosition = position;
        newPosition.x += translation.x;
        newPosition.y += translation.y;

        bool valid = board.IsValidPosition(this, newPosition);

        // Only save the movement if the new position is valid
        if (valid)
        {
            
            position = newPosition;
            moveTime = Time.time + moveDelay;
            lockTime = 0f; // reset
        }

        return valid;
    }

    private void Rotate(int direction)
    {
        // Store the current rotation in case the rotation fails
        // and we need to revert
        int originalRotation = rotationIndex;

        // Rotate all of the cells using a rotation matrix
        rotationIndex = Wrap(rotationIndex + direction, 0, 4);
        ApplyRotationMatrix(direction);
        AudioManager.Instance.PlaySfx(1);
        // Revert the rotation if the wall kick tests fail
        if (!TestWallKicks(rotationIndex, direction))
        {
            rotationIndex = originalRotation;
            ApplyRotationMatrix(-direction);
        }
    }

    private void ApplyRotationMatrix(int direction)
    {
        float[] matrix = Data.RotationMatrix;

        // Rotate all of the cells using the rotation matrix
        for (int i = 0; i < cells.Length; i++)
        {
            Vector3 cell = cells[i];

            int x, y;

            switch (data.tetromino)
            {
                case Tetromino.I:
                case Tetromino.O:
                    // "I" and "O" are rotated from an offset center point
                    cell.x -= 0.5f;
                    cell.y -= 0.5f;
                    x = Mathf.CeilToInt((cell.x * matrix[0] * direction) + (cell.y * matrix[1] * direction));
                    y = Mathf.CeilToInt((cell.x * matrix[2] * direction) + (cell.y * matrix[3] * direction));
                    break;

                default:
                    x = Mathf.RoundToInt((cell.x * matrix[0] * direction) + (cell.y * matrix[1] * direction));
                    y = Mathf.RoundToInt((cell.x * matrix[2] * direction) + (cell.y * matrix[3] * direction));
                    break;
            }

            cells[i] = new Vector3Int(x, y, 0);
        }
    }

    private bool TestWallKicks(int rotationIndex, int rotationDirection)
    {
        int wallKickIndex = GetWallKickIndex(rotationIndex, rotationDirection);

        for (int i = 0; i < data.wallKicks.GetLength(1); i++)
        {
            Vector2Int translation = data.wallKicks[wallKickIndex, i];

            if (Move(translation)) {
                return true;
            }
        }

        return false;
    }

    private int GetWallKickIndex(int rotationIndex, int rotationDirection)
    {
        int wallKickIndex = rotationIndex * 2;

        if (rotationDirection < 0) {
            wallKickIndex--;
        }

        return Wrap(wallKickIndex, 0, data.wallKicks.GetLength(0));
    }

    private int Wrap(int input, int min, int max)
    {
        if (input < min) {
            return max - (min - input) % (max - min);
        } else {
            return min + (input - min) % (max - min);
        }
    }


    public Vector3 GetTilesWorldCenter()
    {
        if (cells == null || cells.Length == 0) return transform.position;

        Vector3 sum = Vector3.zero;
        foreach (var cell in cells)
        {
            Vector3Int tilePosition = cell + position;
            Vector3 worldPos = board.tilemap.CellToWorld(tilePosition);
            sum += worldPos;
        }
        return sum / cells.Length;
    }

}
