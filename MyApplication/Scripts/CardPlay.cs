using System.Linq;
using System.Reflection.Metadata.Ecma335;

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

    public void PlayCard(List<Card> hand, Player player, Player opponent)
    {
        //We calculate the "optimal" card to be played from those in our hand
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
                CardEffect(chosen_card, player, opponent);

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

    //GAMEPLAY CONDITIONS WHEN YOU PLAY A CARD
    //Son... Just go with plain numbers now to see if it works tweak it later for effects
    public void CardEffect(Card card, Player player, Player opponent) //To which player is this card effect targeted to, but chaos breaks this
    {
        switch (card.card_type)
        {
            //Implement status effects, if it gets too big make diff functions
            case "Fury":
                opponent.player_hp -= card.card_damage;
            break;

            //Implement shield here
            case "Calm":
                player.player_hp += card.card_sustain;
            break;

            case "Mind":
                player.player_mana += card.card_utility;
            break;

            case "Void":
                player.player_mana += (opponent.player_mana - card.card_utility); 
            break;

            default: break;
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

    public bool CheckAction(Player player)
    {
        if(player.player_mana == 0)
        {
            player.my_turn = false;
        }

        return player.my_turn;
    }

    private void FuryType(Card card, Player player)
    {
        if(card.card_effect == "Damage")
        {
            player.player_hp -= card.card_damage;

            switch (card.card_status_effect)
            {
                /*
                    Mark lasts for one turn or until you take dmg
                    Use clense to remove mark.
                */
                case "Mark":
                    //The opponent gets marked
                    player.status_effect = card.card_status_effect;
                    
                break;

                /*
                    Opponent bleeds for 5 turns
                    Clense removes bleed
                */
                case "Bleed":
                    player.status_effect = card.card_status_effect;
            
                break;

                /*
                    Stun immedietly stuns the opponent skipping their next turn
                    Clense does not work here. since ->
                    Stun -> Skip NOW, 
                    The player that played stun gets a free turn
                */  

                case "Stun":
                    player.status_effect = card.card_status_effect;
                break;
            }
        }
    }

    private void CalmType(Card card, Player player)

    {
        switch (card.card_effect)
        {
            //Healing yourself
            case "Heal":
                if(player.player_hp == 100)
                {
                    return;
                }
                else
                {
                    player.player_hp += card.card_sustain;
                }
            break;

            //Needs fixing fir 5% opponent dmg, but ig ill need to add shield var to player, and i cant be bothered rn lol
            case "Shield":
                player.player_hp += card.card_sustain;
            break; 

            case "Cleanse":
                //Clense the player if it has s.e. from the following
                if(player.status_effect == "Mark" && player.status_effect == "Bleed")
                {
                    player.status_effect = "None";
                }
                else
                {
                    return;
                }
            break;

            default: break;
        }
    }
    private int MindType(Card card, Player player)
    {
        return player.player_mana += card.card_utility;
    }

    //Needs testing
    private void SpiritType(Card card, Player player)
    {
        for(int i = 0; i < card.card_utility; i++)
        {
            //Add from deck to hand
            player.my_hand.Add(player.my_deck[0]);
            //Remove from deck
            player.my_deck.Remove(player.my_deck[0]);
        }
    }

    private int VoidType(Card card, Player player, Player opponent)
    {
        int stolenMana = card.card_utility;
        
        if(opponent.player_mana == 0)
        {
            stolenMana = 0;
        }
        else if(opponent.player_mana <= stolenMana){
            opponent.player_mana -= stolenMana;
            
            //Min is 0
            if(opponent.player_mana > 0)
            {
                opponent.player_mana = 0;
            }
        }

        return player.player_mana += stolenMana;
    }

    //LOL
    private void ChaosType()
    {
        
    }
}