using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq.Expressions;

//NEED TO FIX:
/*
    Math around the cards -> Semi done
    Trash shuffle -> ADD 2 diff trashes
    Stun mechanic -> This also needs to be tweaked
    Simulate 10000
*/

public class Game()
{
    //Var
    private bool isPlaying = true;
    private static int maxMana = 10;
    private static int maxHand = 7;
    public int currentMana = 0;
    public int turnCounter = 1;
    private bool drawForTurn = false;
    private bool manaGenerated = false;
    //Reference
    CardPlay actions = new CardPlay();
  
    //Coin flip mechanic to decide the turn order
    private int TurnOrder()
    {   
        Random rnd = new Random();
        int coin_flip = rnd.Next(1,3);

        return coin_flip;
    }    

    //If hand size > 7 cards trash lowest val
    private void TrashHand(Player player, Player opponent)
    {
        Node root = new Node(null, null, 0);

        while (player.my_hand.Count > maxHand)
        {
            int index = 0;
            float value = float.MaxValue;

            for (int i = 0; i < player.my_hand.Count; i++)
            {
                
                player.my_hand.RemoveAt(i);
                float current = root.NodeValue(player, opponent);

                if (current > value)
                {
                    value = current;
                    index = i;
                }
            }
            player.my_hand.RemoveAt(index);
        }
    }

    //Draw for turn -> Can use for spirit draw
    public void DrawCards(Player player)
    {
        if(player.my_deck.Count == 0) return;

        player.my_hand.Add(player.my_deck[0]);
        player.my_deck.Remove(player.my_deck[0]);
    }

    //Check if one of the players is dead
    private void IsDead(Player player)
    {
        if(player.player_hp <= 0)
        {
            isPlaying = false;
        }    
    }

    //Mana generation for each turn !NEEDS UPDATE!
    private int ManaGeneration(Player player)
    {
        player.player_mana += 1;

        if(player.player_mana == maxMana)
        {
            player.player_mana = maxMana;
        }

        return player.player_mana;
    }

    private void ShuffleTrash(Player player)
    {
        DeckManager deckManager = new DeckManager();

        if(player.my_deck.Count == 0)
        {
            List<Card> trashDeck = player.my_trash;
            player.my_deck = deckManager.ShuffleDeck(trashDeck);
            player.my_trash.Clear(); 
        }
    }

    public void PlayGame(Player p1, Player p2)
    {
        //Decide turn order and mana generation
        p1.player_order = TurnOrder();
        p2.player_order = p1.player_order == 1 ? 2 : 1;  // -> If first condition true go second else go first

        //Goofy ahh implementation
        if(p1.player_order == 1)
        {
            p1.my_turn = true;
            p2.player_mana = 1;
        }
        else
        {
            p2.my_turn = true;
            p1.player_mana = 1;
        }

        //Check the cards in hand at the start
        Console.WriteLine("!====PLAYERRRR====!");
        foreach(Card card in p1.my_hand)
                {
                    Console.WriteLine(
                        "Card type: " + card.card_type +
                        " card cost: " + card.card_cost +
                        " card dmg: " + card.card_damage +
                        " card util: " + card.card_utility +
                        " card sus: " + card.card_sustain +
                        " card s_e: " + card.card_status_effect
                    );
                }

        Console.WriteLine("!====ENEMEYYYY====!");
        foreach(Card card in p2.my_hand)
                {
                    Console.WriteLine(
                        "Card type: " + card.card_type +
                        " card cost: " + card.card_cost +
                        " card dmg: " + card.card_damage +
                        " card util: " + card.card_utility +
                        " card sus: " + card.card_sustain +
                        " card s_e: " + card.card_status_effect
                    );
                }

        Console.WriteLine("!!!===GAME===!!!");
        //Game loop
        while (isPlaying)
        {
            if (p1.my_turn)
            {
                Console.WriteLine("PLAYER");
                //Start phase
                if(manaGenerated == false)
                {
                    p1.player_mana = ManaGeneration(p1);
                    manaGenerated = true;
                }

                Console.WriteLine("CURRENT PLAYER 1 MANA: " + p1.player_mana);

                if(p1.my_deck.Count == 0)
                {
                    ShuffleTrash(p1);
                }

                if (drawForTurn)
                {
                    DrawCards(p1);
                }

                //Main phase
                if (actions.CheckAction(p1))
                {
                    actions.PlayCard(p1.my_hand, p1, p2);
                    IsDead(p2);
                }
                else //End phase
                {
                    p1.my_turn = false;
                    drawForTurn = true;
                    manaGenerated = false;
                    Console.WriteLine("TURN COUNTER BEFORE PASS: " + turnCounter);
                    turnCounter++;
                    Console.WriteLine("TURN COUNTER AFTER PASS: " + turnCounter);
                    TrashHand(p1, p2);
                    Console.WriteLine("NUM OF CARDS IN HAND: " + p1.my_hand.Count);
                    p1.p_player_hp = p1.player_hp;
                    p2.my_turn = true;
                }
            }
            else
            {
                Console.WriteLine("ENEMY");
                //Start phase
                if(manaGenerated == false)
                {
                    p2.player_mana = ManaGeneration(p2);
                    manaGenerated = true;
                }

                Console.WriteLine("CURRENT PLAYER 2 MANA: " + p2.player_mana);

                if(p2.my_deck.Count == 0)
                {
                    ShuffleTrash(p2);
                }

                if (drawForTurn)
                {
                    DrawCards(p2);
                }

                //Main phase
                if (actions.CheckAction(p2))
                {
                    actions.PlayCard(p2.my_hand, p2, p1);
                    IsDead(p1);
                }
                else //End phase
                {
                    p2.my_turn = false;
                    drawForTurn = true;
                    manaGenerated = false;
                    Console.WriteLine("TURN COUNTER BEFORE PASS: " + turnCounter);
                    turnCounter++;
                    Console.WriteLine("TURN COUNTER AFTER PASS: " + turnCounter);
                    TrashHand(p2, p1);
                    Console.WriteLine("NUM OF CARDS IN HAND: " + p2.my_hand.Count);
                    p2.p_player_hp = p2.player_hp;
                    p1.my_turn = true;
                }
            }
            
            //End game conditions
            Console.WriteLine("PLAYER 1 DECK SIZE: " + p1.my_deck.Count);
            Console.WriteLine("PLAYE 1 HP: " + p1.player_hp);
            Console.WriteLine("PLAYER 2 DECK SIZE: " + p2.my_deck.Count);
            Console.WriteLine("PLAYE 2 HP: " + p2.player_hp);
        }    
    }
}