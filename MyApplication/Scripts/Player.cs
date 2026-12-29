using System.Dynamic;

public class Player
{
    //Player class which is used by both player and the enemy
    public string player_name { get; private set; }
    public int player_mana { get; set; }
    public int player_order { get; set; }
    public float player_hp { get; set; }
    public float p_player_hp { get; set; } //The preivous players hp
    public float player_shield { get; set; }
    //If player has a status effec then they should play cleanse card.
    public string status_effect { get; set; }
    public bool my_turn { get; set; }
    public List<Card> my_deck = new List<Card>();
    public List<Card> my_hand = new List<Card>();
    public List<Card> my_trash = new List<Card>();

    public Player(String name, int mana, int turn_order, int hp, string effect, List<Card> deck, List<Card> hand, bool turn, List<Card> trash, float shield)
    {
        player_name = name;
        player_mana = mana;
        player_order = turn_order;
        player_hp = hp;
        status_effect = effect;
        my_deck = deck;
        my_hand = hand;
        my_turn = turn;
        p_player_hp = 100; //Def val 
        my_trash = trash;
        player_shield = shield;
    }
}