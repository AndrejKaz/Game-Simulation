
//Class to calc the leaf val 
public class Node
{
    //Var for tree
    public List<Node> Children = new List<Node>();
    
    //Var for leaf node
    private float cardVal1 = 0;
    private float cardVal2 = 0;
    private float cardSum = 0;
    public float leafValue = 0;
    
    //Get val for just 1 card
    private float CardValue(Card card, Player player)
    {
        //Calc the number of card copies based on your card type
        int num_type = player.my_deck.Where(c => c.card_type == card.card_type).Sum(c => c.card_copies);
            
        cardVal1 = (card.card_damage + card.card_sustain + card.card_utility) * card.card_copies;
        cardVal2 = cardVal1/num_type;

        return cardVal2;
    }

    //Get val for entire hand
    private float HandVal(Player player)
    {
        cardSum = 0;

        foreach(Card card in player.my_hand)
        {
            cardSum += CardValue(card, player);
        }

        return cardSum/player.my_hand.Count;
    }

    private float CalcHP(Player player)
    {
        return (player.player_hp * player.player_hp)/(player.p_player_hp * 100);
    }

    private float CalcMana(Player player)
    {
        return player.player_mana/10f;
    }

    //Node val
    public float NodeValue(Player p1, Player p2)
    {
        leafValue = (CalcHP(p1) - CalcHP(p2)) + (HandVal(p1) - HandVal(p2)) + (CalcMana(p1) - CalcMana(p2));

        return leafValue;
    }

}