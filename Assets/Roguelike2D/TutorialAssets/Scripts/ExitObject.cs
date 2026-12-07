public class ExitObject : CellObject
{
    public override void PlayerEntered()
    {
        GameManager.Instance.NewLevel();
    }
}