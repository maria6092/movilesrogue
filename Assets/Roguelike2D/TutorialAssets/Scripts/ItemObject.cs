public class ItemObject : CellObject
{
    public string ItemName = "Objeto";
    public int StrengthBonus;
    public int DefenseBonus;
    public int SpeedBonus;

    public override void PlayerEntered()
    {
        GameManager.Instance.Player.AddStats(StrengthBonus, DefenseBonus, SpeedBonus);
        Destroy(gameObject);
    }
}