public class TurnManager
{
    public event System.Action OnTick;
    private int m_TurnCount = 1;

    public void Tick()
    {
        m_TurnCount++;
        OnTick?.Invoke();
    }
}