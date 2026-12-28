
//Class to calc the leaf val 
public class Node
{
    //Var for tree
    public List<Node> Children = new List<Node>();

    //Var for leaf node
    private float cardVal1 = 0;
    private float cardVal2 = 0;
    public float cardSum = 0;
    private float leafValue { get; set; } = 0;
    public Node myNode { get; set; }
    public Card chosenCard = new Card();
    
    //Constructor so i can make nodes
    public Node(Node node, Card card, float value)
    {
        myNode = node;
        chosenCard = card;
        leafValue = value;  
    }

    //Get val for just 1 card
    private float CardValue(Card card, Player player)
    {
        //Calc the number of card copies based on your card type
        int num_type = player.my_deck.Where(c => c.card_type == card.card_type).Sum(c => c.card_copies);
            
        cardVal1 = (card.card_damage + card.card_sustain + card.card_utility) * card.card_copies;
        
        //1 card in hand none in deck
        cardVal2 = cardVal1 / Math.Max(num_type, 1);

        return cardVal2;
    }

    //Get val for entire hand
    private float HandVal(Player player)
    {
        if(player.my_hand.Count == 0) return 0;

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
        //Leaves keep the value saved in CreateNodes
        if(Children.Count == 0 && myNode != null) return leafValue;

        leafValue = (CalcHP(p1) - CalcHP(p2)) + (HandVal(p1) - HandVal(p2)) + (CalcMana(p1) - CalcMana(p2));

        return leafValue;
    }
    
    //Make the tree
    public void CreateNodes(Player player)
        {
            foreach(Card card in player.my_hand.ToList())
            {
                if(card.card_cost > player.player_mana) continue;

                Node child = new Node(this, card, 0);
                Children.Add(child);

                Console.WriteLine("Card that is played: " + card);
                Console.WriteLine("CHILD COUNT: " + Children.Count);

                //play a card
                int i = player.my_hand.IndexOf(card);
                player.my_hand.RemoveAt(i);
            }
        }
}