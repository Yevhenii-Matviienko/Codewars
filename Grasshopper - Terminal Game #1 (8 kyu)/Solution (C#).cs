public class Hero {
    public string Name { get; set; }
    public string Position { get; set; } = "00";
    public float Health { get; set; } = 100f;
    public float Damage { get; set; } = 5f;
    public int Experience { get; set; } = 0;
  
    public Hero(string name = "Hero") {
        Name = name;
    }
}