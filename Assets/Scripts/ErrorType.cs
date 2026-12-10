public class ErrorType
{
    private string name;
    private int damage;

    public string Name
    {
        get {  return name; }
    }

    public int Damage
    {
        get { return damage; }
    }

    public ErrorType(string name, int damage)
    {
        this.name = name;
        this.damage = damage;
    }
}