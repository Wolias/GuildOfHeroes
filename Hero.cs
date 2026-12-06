public class Hero {
    public string Name = string.Empty;
    public int Health;
    public int Level;
    public int Experience;

    
    public Hero(string name, int health) {
        Name = name;
        Health = health;
        Level = 1;
        Experience = 0;
    }
}