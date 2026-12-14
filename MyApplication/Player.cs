using System.Dynamic;

public class Player
{
    //Player class which is used by both player and the enemy
    
    public string player_name { get; private set; }
    public int player_mana { get; private set; }
    public int player_turn { get; private set; }
    public int player_hp { get; private set; }

    public Player(String name, int mana, int turn_count, int hp)
    {
        player_name = name;
        player_mana = mana;
        player_turn = turn_count;
        player_hp = hp;
    }
}