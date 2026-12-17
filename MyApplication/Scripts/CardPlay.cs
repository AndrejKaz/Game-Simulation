using System.Linq;

public class CardPlay()
{   
    CardTrash cardTrash = new CardTrash();
    List<Card> currently_played = new List<Card>();
    List<float> storedValue = new List<float>();
    private int card_val = 0; //Value for a single card
    private float total_val = 0; //Total card value
    private float max_val = 0; //Max card value
    private bool canBePlayed = false;
    private int index = 0;
    private Card? chosen_card;

    public void PlayCard(List<Card> hand, Player player)
    {
        foreach(Card card in hand)
        {
            //Calculate optimal play and save it
            OptimalCard(card);
        }


        //Update the card val -> This works
        if(storedValue.Count == hand.Count)
        {   
            if(hand.Count == 0)
            {
                return;
            }
            else
            {
                max_val = storedValue.Max();
                index = storedValue.IndexOf(max_val);
                chosen_card = hand[index];
                canBePlayed = true; 
            }
        }

        // -> Then play that card, add it to trash and remove it from hand
        if(player.player_mana >= chosen_card.card_cost)
        {
            if (canBePlayed)
            {
                storedValue.Clear();

                Console.WriteLine(canBePlayed);
                //Update player mana
                player.player_mana -= chosen_card.card_cost;

                cardTrash.ToTrash(chosen_card);
                //This cards was played this turn -> When the turn gets passed this is empty
                currently_played.Add(chosen_card);
                //Remove selected card from hand 
                hand.Remove(chosen_card); 
            }
            else
            {
                return;
            }
            
        }
    }

    //Calculate the card every time
    private void OptimalCard(Card card)
    {
        //Calculate the value of a card !!NOT THE ACTUAL FORMULA IT NEEDS TO BE BETTER!!
        card_val = card.card_damage + card.card_sustain + card.card_utility;
        total_val = card_val/card.card_cost;
        //Assign it to a total_value list where i can find the max value that satisfies mana condition
        storedValue.Add(total_val);
    }

}