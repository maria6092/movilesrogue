using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public BoardManager Board;

    public int Strength = 1;
    public int Defense = 0;
    public int Speed = 1;

    // Costes de energía de cada acción
    public int MoveCost = 100;
    public int AttackCost = 100;
    public int WaitCost = 100;


    [HideInInspector] public int Energy = GameManager.ActionThreshold;

    private Vector2Int m_Cell;

    public Vector2Int Cell => m_Cell;

    public void Spawn(BoardManager board, Vector2Int cell)
    {
        Board = board;
        MoveTo(cell);
    }

    public void AddStats(int strength, int defense, int speed)
    {
        Strength += strength;
        Defense += defense;
        Speed += speed;
        GameManager.Instance.UpdateStatsText();
    }

    void Update()
    {
        if (GameManager.Instance.GameOver) return;

        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // Esperar
        if (kb.spaceKey.wasPressedThisFrame)
        {
            GameManager.Instance.EndPlayerAction(WaitCost);
            return;
        }

        Vector2Int dir = Vector2Int.zero;
        if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame) dir = Vector2Int.up;
        else if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame) dir = Vector2Int.down;
        else if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) dir = Vector2Int.left;
        else if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) dir = Vector2Int.right;

        if (dir == Vector2Int.zero) return;

        Vector2Int target = m_Cell + dir;
        BoardManager.CellData data = Board.GetCellData(target);
        if (data == null || !data.Passable) return;

        CellObject obj = data.ContainedObject;

        if (obj == null)
        {
            MoveTo(target);
            GameManager.Instance.EndPlayerAction(MoveCost);
        }
        else if (obj.PlayerWantsToEnter())
        {
            MoveTo(target);
            obj.PlayerEntered();
            GameManager.Instance.EndPlayerAction(MoveCost);
        }
        else if (obj is Enemy)
        {
            // El enemigo bloquea el paso: el golpe cuenta como un ataque
            GameManager.Instance.EndPlayerAction(AttackCost);
        }
        // Si es un muro, no se gasta nada
    }

    void MoveTo(Vector2Int cell)
    {
        m_Cell = cell;
        transform.position = Board.CellToWorld(cell);
    }
}