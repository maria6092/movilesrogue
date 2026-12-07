using UnityEngine;

public class Enemy : CellObject
{
    public int Health = 3;
    public int Damage = 3;
    public int Defense = 0;
    public int Speed = 1;

    // Costes de energía
    public int MoveCost = 100;
    public int AttackCost = 100;

    [HideInInspector] public BoardManager Board;

    private int m_Energy;

    void Start()
    {
        GameManager.Instance.TurnManager.OnTick += TickHappened;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.TurnManager.OnTick -= TickHappened;
    }

    public override void Remove()
    {
        GameManager.Instance.TurnManager.OnTick -= TickHappened;
        base.Remove();
    }

    // El jugador choca contra el enemigo: es un ataque
    public override bool PlayerWantsToEnter()
    {
        int damage = Mathf.Max(1, Board.Player.Strength - Defense);
        Health -= damage;

        if (Health <= 0)
        {
            Board.GetCellData(m_Cell).ContainedObject = null;
            GameManager.Instance.TurnManager.OnTick -= TickHappened;
            Destroy(gameObject);
        }

        return false;
    }

    void TickHappened()
    {
        m_Energy += Speed * GameManager.EnergyPerSpeed;

        // Un enemigo rápido puede actuar más de una vez por acción del jugador
        while (m_Energy >= GameManager.ActionThreshold && !GameManager.Instance.GameOver)
        {
            m_Energy -= Act();
        }
    }

    // Realiza una acción y devuelve su coste de energía
    int Act()
    {
        Vector2Int diff = Board.Player.Cell - m_Cell;
        int dx = Mathf.Abs(diff.x);
        int dy = Mathf.Abs(diff.y);

        // Pegado al jugador: ataca
        if (dx + dy == 1)
        {
            int damage = Mathf.Max(1, Damage - Board.Player.Defense);
            GameManager.Instance.ChangeFood(-damage);
            return AttackCost;
        }

        Vector2Int stepX = new Vector2Int(System.Math.Sign(diff.x), 0);
        Vector2Int stepY = new Vector2Int(0, System.Math.Sign(diff.y));

        // Primero intenta el eje con más distancia; si está bloqueado, el otro
        if (dx >= dy)
        {
            if (!TryMove(stepX)) TryMove(stepY);
        }
        else
        {
            if (!TryMove(stepY)) TryMove(stepX);
        }

        return MoveCost;
    }

    bool TryMove(Vector2Int step)
    {
        if (step == Vector2Int.zero) return false;

        Vector2Int target = m_Cell + step;
        BoardManager.CellData data = Board.GetCellData(target);
        if (data == null || !data.Passable || data.ContainedObject != null)
            return false;

        Board.GetCellData(m_Cell).ContainedObject = null;
        data.ContainedObject = this;
        m_Cell = target;
        transform.position = Board.CellToWorld(target);
        return true;
    }
}