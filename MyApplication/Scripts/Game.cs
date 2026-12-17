using System;
using System.Diagnostics;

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
    private bool myTurn = true;
    private static int maxMana = 10;
    public int currentMana = 0;
    private int turnCounter = 1;

    //Reference
    CardPlay actions = new CardPlay();
  
    //Coin flip mechanic to decide the turn order
    public int TurnOrder()
    {   
        Random rnd = new Random();
        int coin_flip = rnd.Next(1,3);

        return coin_flip;
    }    

    //End game after 15 turns
    public void EndGame()
    {
        if(turnCounter == 15 )
        {
            isPlaying = false;
        }
        else
        {
            turnCounter++;
        }
    }

    public void IsDead(Player player)
    {
        if(player.player_hp == 0)
        {
            isPlaying = false;
        }    
    }

    //Mana generation for each turn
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

    public void IsMyTurn(Player player)
    {
        if (myTurn)
        {
            ManaGeneration(player);
            actions.PlayCard(player.myHand, player);
        }
        else
        {
            myTurn = false;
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
            p2.player_mana = 1;
        }
        else
        {
            p1.player_mana = 1;
        }

        //Check the cards in hand at the start
        // Console.WriteLine("!====PLAYERRRR====!");
        // foreach(Card card in p1.myHand)
        // {
        //     Console.WriteLine(card);
        // }

        // Console.WriteLine("!====ENEMEYYYY====!");
        // foreach(Card card in p2.myHand)
        // {
        //     Console.WriteLine(card);
        // }

        //Game loop
        while (isPlaying)
        {  
            //Drawing cards and gen mana /Counts them twice
            IsMyTurn(p1);
            IsMyTurn(p2);            
            
            //Start game 
            
            
        
            //Play cards based on turn order
                //p1 Turn
                actions.PlayCard(p1.myHand, p1);
                //p2 turn


                //->No more action pass turn, opponent now plays
                //-> Special condition
                //-> Who plays what?


            //Debug time
            //Who am I
            // Console.WriteLine("I am " + p1.player_name + " and i go " + p1.player_order
            // + " I have " + p1.player_mana + " mana "
            // + " this is " + turnCounter + " turn "
            // );
            // Console.WriteLine("I am " + p2.player_name + " and i go " + p2.player_order
            // + " I have " + p2.player_mana + " mana "
            // + " this is " + turnCounter + " turn "
            // );
            
            //End game conditions
            EndGame();
            IsDead(p1);
            IsDead(p2);
        }
    }

    //Play cards
}