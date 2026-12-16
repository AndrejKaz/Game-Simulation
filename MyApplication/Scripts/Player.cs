using System.Dynamic;

public class Player
{
    //Player class which is used by both player and the enemy
    public string player_name { get; private set; }
    public int player_mana { get; set; }
    public int player_order { get; set; }
    public int player_hp { get; set; }
    //If player has a status effec then they should play cleanse card.
    public string status_effect { get; set; }
    public List<Card> myDeck = new List<Card>();
    public List<Card> myHand = new List<Card>();

    public Player(String name, int mana, int turn_order, int hp, string effect, List<Card> deck, List<Card> hand)
    {
        player_name = name;
        player_mana = mana;
        player_order = turn_order;
        player_hp = hp;
        status_effect = effect;
        myDeck = deck;
        myHand = hand;
    }
}