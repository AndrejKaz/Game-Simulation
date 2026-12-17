
public class CardPlay()
{
    Trash trashManager = new Trash();
    
    public void PlayCard(List<Card> hand, Player player)
    {
        foreach(Card card in hand)
        {
            //That card was played
            trashManager.ToTrash(card);           
        }

    }

    //This gotta be through vectors this way is incorrect
    private float OptimalPlay(Card card, Player p1, Player p2)
    {
        int card_val = card.card_damage + card.card_sustain + card.card_utility;

        //NOT THE ACTUAL FORMULA I AM ONLY USING THIS FOR TESTING
        float played_card = (p1.player_hp/100 - p2.player_hp/100) - ((card.card_cost - card_val));

        return played_card;
    }

}