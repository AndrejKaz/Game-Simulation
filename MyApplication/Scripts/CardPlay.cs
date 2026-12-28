using System.Formats.Tar;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;

public class CardPlay()
{   
    //FIX CARD EFFECTS

    public AlphaBeta alphaBeta = new AlphaBeta();
    public CardTrash cardTrash = new CardTrash();
    public List<Card> currently_played = new List<Card>();
    private bool setMarkDmg = false;
    private int count = 0;
    private Card? chosen_card;

    //Play cards based on rules
    public void PlayCard(List<Card> hand, Player player, Player opponent)
    {
        //Build the tree and search it once
        Node root = new Node(null, null, 0);
        root.CreateNodes(player);
        Console.WriteLine(root);

        //Search fot the "optimal" card 
        chosen_card = alphaBeta.search(root, float.MinValue, player, opponent);

        //Lethal check and clense check -> IT does not work
        foreach(Card card in player.my_hand)
        {
            if(card.card_damage >= opponent.player_hp)
            {
                chosen_card = card;
            }

            if((player.status_effect == "Mark" || player.status_effect == "Bleed") && card.card_effect == "Clense")
            {
                chosen_card = CleanseEffect(player);
            }
        }

        player.player_mana -= chosen_card.card_cost;
        CardEffect(chosen_card, player, opponent);
        cardTrash.ToTrash(chosen_card); //Fix trash
        currently_played.Add(chosen_card);
        Console.WriteLine("Current card thats being played: " + currently_played[^1]);
        hand.Remove(chosen_card);
    }

    //Fixed the gameplay of cards
    private void CardEffect(Card card, Player player, Player opponent)
    {
        switch (card.card_type)
        {
            case "Fury":
                FuryType(card, opponent, card.card_effect);
                break;
            case "Calm":
                CalmType(card, player, card.card_effect);
                break;
            case "Mind":
                MindType(card, player, card.card_effect);
                break;
            case "Spirit":
                SpiritType(card, player, card.card_effect);
                break;
            case "Void":
                VoidType(card, player, opponent, card.card_effect);
                break;
            case "Chaos":
                ChaosType(card, player, opponent);
                break;
            default:
                break;
        }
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

    private void FuryType(Card card, Player player, string effect)
    {
        if(effect == "Damage")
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

                case "Stun":
                    //Opponent gets stunned
                    player.status_effect = card.card_status_effect;
                    StatusEffect(player, 1);
                break;
            }
        }
    }

    private void CalmType(Card card, Player player, string effect)
    {
        switch (effect)
        {
            //Healing yourself
            case "Heal":
                
                player.player_hp += card.card_sustain;
                
                if(player.player_hp >= 100)
                {
                    player.player_hp = 100;
                }

                if(player.player_hp > 90 && player.player_hp < 100)
                {
                    //Dont play heal cards
                }

            break;

            //Needs fixing fir 5% opponent dmg, but ig ill need to add shield var to player, and i cant be bothered rn lol
            case "Shield":
                player.player_hp += card.card_sustain;
            break; 

            case "Cleanse":
                //Clense the player if it has s.e. from the following
                player.status_effect = "None";          
            break;

            default: break;
        }
    }

    private int MindType(Card card, Player player, string effect)
    {
        if(effect == "Mana gain")
        {
            return player.player_mana += card.card_utility;
        }
        return player.player_mana;
    }

    //Its fine now
    private void SpiritType(Card card, Player player, string effect)
    {
        if(effect != "Draw") return;

        for(int i = 0; i < card.card_utility; i++)
        {
            if(player.my_deck.Count == 0) break;

            //Add from deck to hand
            player.my_hand.Add(player.my_deck[0]);

            //Remove from deck
            player.my_deck.Remove(player.my_deck[0]);
        }
    }

    private int VoidType(Card card, Player player, Player opponent, string effect)
    {
        if(effect == "Mana steal")
        {
            int stolenMana = Math.Max(0, Math.Min(card.card_utility, opponent.player_mana));
            opponent.player_mana -= stolenMana;
            return player.player_mana += stolenMana;
        }
        return player.player_mana;
    }

    //The effect does not trigger
    private void ChaosType(Card card, Player player, Player opponent)
    {
        string[] sub_type = card.card_sub_type.Split("/");
        string[] effect = card.card_effect.Split("/");

        int i = 0;

        foreach(string type in sub_type)
        {
            switch(type)
            {
                case "Fury":
                    //Check whats the current effect
                    if(effect[i] == "Damage") FuryType(card, opponent, effect[i]);
                break;

                case "Calm":
                    if(effect[i] == "Heal" || effect[i] == "Shield") CalmType(card, player, effect[i]);

                break;

                case "Mind":
                    if(effect[i] == "Mana Gain") MindType(card, player, effect[i]);        
            
                break;

                case "Void":
                    if(effect[i] == "Mana Steal") VoidType(card, player, opponent, effect[i]);
                break;

                case "Spirit":
                    if(effect[i] == "Draw") SpiritType(card, player, effect[i]);
                break;
            }
            i++;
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

            case "Stun":
                player.my_turn = false;
            break;
            default: break;
        }

    }

    //Cleanse condition play give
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