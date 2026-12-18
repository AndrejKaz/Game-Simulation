using System;
using System.Diagnostics;
using System.Linq.Expressions;

//NEED TO FIX:
/*
    Mana counter -> When turn gets passed total mana resets
    Playing of cards
        Their effects
        Vectors
        Randomisation for first 10% games
        Special conditions
        SONION :(
*/

public class Game()
{
    //Var
    private bool isPlaying = true;
    private static int maxMana = 10;
    public int currentMana = 0;
    private int turnCounter = 0;
    private int maxTurns = 30;

    //Reference
    CardPlay actions = new CardPlay();
  
    //Coin flip mechanic to decide the turn order
    public int TurnOrder()
    {   
        Random rnd = new Random();
        int coin_flip = rnd.Next(1,3);

        return coin_flip;
    }    

    //End game after 30 turns in total
    public bool EndGame()
    {
        if(turnCounter == maxTurns)
        {
            isPlaying = false;
        }

        return isPlaying;
    }

    public void IsDead(Player player)
    {
        if(player.player_hp == 0)
        {
            isPlaying = false;
        }    
    }

    //Mana generation for each turn !NEEDS UPDATE!
    private int ManaGeneration(Player player)
    {
        //Gen 1 mana per turn
        if(turnCounter < 10)
        {
            currentMana = player.player_mana + 1;
        }
        else
        {
            currentMana = maxMana;
        }        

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

        //Check the cards in hand at the start
        // Console.WriteLine("!====PLAYERRRR====!");
        // foreach(Card card in p1.my_hand)
        // {
        //     Console.WriteLine(card);
        // }

        // Console.WriteLine("!====ENEMEYYYY====!");
        // foreach(Card card in p2.my_hand)
        // {
        //     Console.WriteLine(card);
        // }

        //Game loop
        while (isPlaying)
        {
            //Drawing cards and gen mana /Counts them twice

            //Start game 
            if(p1.my_turn)
            {   
                turnCounter++;
                //Mana gain
                p1.player_mana = ManaGeneration(p1);
                

                //Cards in hand, player that plays cards, opponent
                actions.PlayCard(p1.my_hand, p1, p2);
                
                //See if you have more actions to do if not pass turn
                actions.CheckAction(p1); 

                if(p1.my_turn == false)
                {
                    p2.my_turn = true; //Pass the next turn after checking for no more actions
                }
            }
            else
            {
                turnCounter++;
                //Mana gain
                p2.player_mana = ManaGeneration(p2);

                //Cards in hand, player that plays cards, opponent
                actions.PlayCard(p2.my_hand, p2, p1);
                
                //See if you have more actions to do if not pass turn
                actions.CheckAction(p2); 

                if(p2.my_turn == false)
                {
                    p1.my_turn = true; //Pass the next turn after checking for no more actions
                }
            }
            
            //End game conditions
            EndGame();
            Console.WriteLine("TURN COUNTER: " + turnCounter);
            Console.WriteLine("PLAYE 1 HP: " + p1.player_hp);
            Console.WriteLine("PLAYE 2 HP: " + p2.player_hp);
            IsDead(p1);
            IsDead(p2);
        }
    }

    //Play cards
}