using System.Dynamic;

public class Player
{
    //Player class which is used by both player and the enemy
    public string player_name { get; private set; }
    public int player_mana { get; set; }
    public int player_order { get; set; }
    public int player_hp { get; set; }

    public Player(String name, int mana, int turn_order, int hp)
    {
        player_name = name;
        player_mana = mana;
        player_order = turn_order;
        player_hp = hp;
    }
}