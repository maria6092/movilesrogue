using UnityEngine;

public class CellObject : MonoBehaviour
{
    protected Vector2Int m_Cell;

    public virtual void Init(Vector2Int cell)
    {
        m_Cell = cell;
    }

    // Se llama cuando el jugador entra en la casilla
    public virtual void PlayerEntered() { }

    // Devuelve false si bloquea el paso
    public virtual bool PlayerWantsToEnter()
    {
        return true;
    }
    public virtual void Remove()
    {
        Destroy(gameObject);
    }
}