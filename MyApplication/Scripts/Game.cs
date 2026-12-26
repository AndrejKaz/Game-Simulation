using System;
using System.Diagnostics;
using System.Linq.Expressions;

//NEED TO FIX:
/*
    Mana counter -> When turn gets passed total mana resets
    Playing of cards
        Their effects -> Mostly done
        Vectors
        Randomisation for first 10% games
        Special conditions -> Mostly done
        SONION :)
        MANA GEN AND TURN COUNTER PROBLEM
*/

public class Game()
{
    //Var
    private bool isPlaying = true;
    private static int maxMana = 10;
    public int currentMana = 0;
    public int turnCounter = 1;
    private int maxTurns = 30;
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

    //End game after 30 turns in total
    private bool EndGame()
    {
        if(turnCounter == maxTurns)
        {
            isPlaying = false;
        }

        return isPlaying;
    }
    
    //Draw for turn -> Can use for spirit draw
    public void DrawCards(Player player)
    {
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
        currentMana = player.player_mana + 1;

        if(currentMana > maxMana)
        {
            currentMana = maxMana;
        }

        player.player_mana = currentMana;
        return currentMana;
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

        // //Check the cards in hand at the start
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
                    Console.WriteLine("NUM OF CARDS IN HAND: " + p2.my_hand.Count);
                    p2.p_player_hp = p2.player_hp;
                    p1.my_turn = true;
                }
            }
            
            //End game conditions
            EndGame();
            Console.WriteLine("PLAYE 1 HP: " + p1.player_hp);
            Console.WriteLine("PLAYE 2 HP: " + p2.player_hp);
        }    
    }
}