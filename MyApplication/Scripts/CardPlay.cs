using System.Formats.Tar;
using System.Linq;
using System.Reflection.Metadata.Ecma335;

public class CardPlay()
{   
    /*
        Stun card eff
    */

    public CardTrash cardTrash = new CardTrash();
    public List<Card> currently_played = new List<Card>();
    List<float> storedValue = new List<float>();
    private int card_val = 0; //Value for a single card
    private float total_val = 0; //Total card value
    private float max_val = 0; //Max card value
    private bool canBePlayed = false;
    private int index = 0;
    private bool setMarkDmg = false;
    private int count = 0;
    private Card? chosen_card;
    private Card? lethal_card;
    private bool lethalPlay = false;

    //Play cards based on rules
    public void PlayCard(List<Card> hand, Player player, Player opponent)
    {
        //Clear every time
        storedValue.Clear();
        canBePlayed = false;
        chosen_card = null;     
        lethal_card = null;       
        lethalPlay = false;       
        max_val = 0f;

        //We calculate the "optimal" card to be played from those in our hand
        foreach(Card card in hand)
        {
            //Calculate optimal play and save it
            OptimalCard(card, player);

            //Lethal check
            if(card.card_damage >= opponent.player_hp && player.player_mana >= card.card_cost)
            {
                lethalPlay = true;
                lethal_card = card;
            }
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
                //Default card which is the most "optimal" to play
                max_val = storedValue.Max();
                index = storedValue.IndexOf(max_val);
                chosen_card = hand[index];
                canBePlayed = true; 

                //Clense condition first
                if(player.status_effect == "Mark" || player.status_effect == "Bleed")
                {
                    Card? cleanse = CleanseEffect(player);
                    if(cleanse != null)
                    {
                        Console.WriteLine("I AM CLEANSED");
                        chosen_card = cleanse;
                    }
                }

                //Lethal check
                if(lethal_card != null && lethalPlay)
                {
                    Console.WriteLine("YOURE DEAD");
                    chosen_card = lethal_card;
                }
                
            }
        }

        // -> Then play that card, add it to trash and remove it from hand
        if(player.player_mana >= chosen_card.card_cost)
        {
            if (canBePlayed)
            {        
                //Update player mana

                CardEffect(chosen_card, player, opponent);

                //Send to trash
                cardTrash.ToTrash(chosen_card);

                //This cards was played this turn -> When the turn gets passed this is empty
                currently_played.Add(chosen_card);
                Console.WriteLine("Current card thats being played: " + currently_played[^1]);

                //Remove selected card from hand 
                hand.Remove(chosen_card); 
            }
            else return;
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
                FuryType(card, opponent);
            break;

            //Implement shield here
            case "Calm":
                CalmType(card, player);
            break;

            case "Mind":
                MindType(card, player);
            break;

            case "Spirit":
                SpiritType(card, player);
            break;

            case "Void":
                VoidType(card, player, opponent);
            break;

            case "Chaos":
                ChaosType(card, player, opponent);
            break;

            default: break;
        }
    }

    //Calculate the card every time
    private void OptimalCard(Card card, Player player)
    {
        if(card.card_cost > player.player_mana)
        {
            storedValue.Add(-1f);   
            return;
        }

        //Calculate the value of a card !!NOT THE ACTUAL FORMULA IT NEEDS TO BE BETTER!!
        card_val = card.card_damage + card.card_sustain + card.card_utility;
        total_val = card_val/card.card_cost;
        //Assign it to a total_value list where i can find the max value that satisfies mana condition
        storedValue.Add(total_val);
    }

    //If the player mana is 0 then pass turn, update for all card costs if they are > than the player mana cost
    public bool CheckAction(Player player)
    {
        bool playCard = player.my_hand.Any(card => card.card_cost <= player.player_mana);

        if(playCard == false)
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

            if (setMarkDmg)
            {
                //Additional dmg
                player.player_hp -= card.card_damage;
            }
            
            //These are the effects that are applied when the card is being played
            //Later i need to check whihc status effects effect the player
            switch (card.card_status_effect)
            {
                /*
                    Mark lasts for one turn or until you take dmg
                    Use clense to remove mark.
                */
                case "Mark":
                    //The opponent gets marked
                    player.status_effect = card.card_status_effect;
                    StatusEffect(player, 4);
                break;

                /*
                    Opponent bleeds for 5 turns
                    Clense removes bleed
                */
                case "Bleed":
                    //Opponent gets bleed
                    player.status_effect = card.card_status_effect;
                    StatusEffect(player, 10);
                break;

                /*
                    Stun immedietly stuns the opponent skipping their next turn
                    Clense does not work here. since ->
                    Stun -> Skip NOW, 
                    The player that played stun gets a free turn
                */  

                // case "Stun":
                //     //Opponent gets stunned
                //     player.status_effect = card.card_status_effect;
                //     StatusEffect(player, 0);
                // break;
            }
        }
    }

    private void CalmType(Card card, Player player)

    {
        switch (card.card_effect)
        {
            //Healing yourself
            case "Heal":
                //DONT PLAY HEAL CARDS ON 100 HP
                player.player_hp += card.card_sustain;
                
                if(player.player_hp >= 100)
                {
                    player.player_hp = 100;
                }

            break;

            //Needs fixing fir 5% opponent dmg, but ig ill need to add shield var to player, and i cant be bothered rn lol
            case "Shield":
                player.player_hp += card.card_sustain;
            break; 

            case "Cleanse":
                //Clense the player if it has s.e. from the following
                if(player.status_effect == "Mark" || player.status_effect == "Bleed")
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
    private void ChaosType(Card card, Player player, Player opponent)
    {
        string[] parts = card.card_sub_type.Split('/');

        foreach (string sub in parts)
        {
            switch (sub)
            {
                case "Fury":  FuryType(card, opponent);  break;
                case "Calm":  CalmType(card, player);    break;
                case "Mind":  MindType(card, player);    break;
                case "Spirit":SpiritType(card, player);  break;
                case "Void":  VoidType(card, player, opponent); break;
                default: break;
            }
        }
    }

    //Check evey turn for a status effect NEED TO FIX FOR STUN
    public void StatusEffect(Player player, int status_effect_count)
    {
        switch (player.status_effect)
        {
            case "Mark":
                if(count <= status_effect_count)
                {
                    count++;
                    Console.WriteLine("You have been marked");
                    setMarkDmg = true;
                }
                else
                {
                    player.status_effect = "None";
                    setMarkDmg = false;
                    count = 0;
                }
            break; 

            case "Bleed":
                //5% dmg over time
                float bleed_dmg = player.player_hp / 20;

                Console.WriteLine("YOU ARE BLEEDING");
                
                //Over the next 5 turns bleed the player that has "Bleed" on them
                if(count <= status_effect_count)
                {
                    player.player_hp -= bleed_dmg;
                    count++;
                }
                else
                {
                    count = 0;
                    player.status_effect = "None";
                }
            break;

            // case "Stun":
            //     player.my_turn = false;
            // break;
            default: break;
        }

    }

    //Cleanse condition play
    private Card CleanseEffect(Player player)
    {
        foreach(Card card in player.my_hand)
        {
            if(card.card_effect == "Cleanse" && player.player_mana >= card.card_cost)
            {
                Console.WriteLine("I AM CLENSED");
                return card;
            }
        }
        
        return null;
    }
}