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
*/

public class Game()
{
    //Var
    private bool isPlaying = true;
    private static int maxMana = 10;
    public int currentMana = 0;
    public int turnCounter = 0;
    private int maxTurns = 30;
    private bool drawForTurn = false;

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
        Console.WriteLine("!====PLAYERRRR====!");
        foreach(Card card in p1.my_hand)
        {
            Console.WriteLine(card);
        }

        Console.WriteLine("!====ENEMEYYYY====!");
        foreach(Card card in p2.my_hand)
        {
            Console.WriteLine(card);
        }

        Console.WriteLine("!!!===GAME===!!!");
        //Game loop
        while (isPlaying)
        {

            //I SURE stun does not work
            // if(p1.status_effect == "Stun")
            // {
            //     Console.WriteLine("p1 WAS STUNNED");
            //     p1.my_turn = false;
            // }

            // if(p2.status_effect == "Stun")
            // {
            //     Console.WriteLine("p2 WAS STUNNED");
            //     p2.my_turn = false;
            // }

           

            //Start game 
            if(p1.my_turn)
            {   
                Console.WriteLine("!====PLAYERRRR====!");
                Console.WriteLine("P1 CARDS IN HAND AT START OF TURN: " + p1.my_hand.Count);
                Console.WriteLine("I GO: " + p1.player_order);

                //Skip the first draw for the turn
                if(drawForTurn == true && turnCounter > 0)
                {
                   DrawCards(p1); 
                }

                turnCounter++;

                //Mana gain
                p1.player_mana = ManaGeneration(p1);
                
                Console.WriteLine("P1 MANA AT THE START OF TURN: " + p1.player_mana);

                //Cards in hand, player that plays cards, opponent
                actions.PlayCard(p1.my_hand, p1, p2);
                
                //See if you have more actions to do if not pass turn
                actions.CheckAction(p1); 

                if(p1.my_turn == false)
                {
                    drawForTurn = true;
                    p2.my_turn = true; //Pass the next turn after checking for no more actions
                }
                Console.WriteLine("P1 MANA AT THE END OF TURN: " + p1.player_mana);
                Console.WriteLine("P1 CARDS IN HAND AT END OF TURN: " + p1.my_hand.Count);
            }
            else
            {
                Console.WriteLine("!====ENEMEYYYY====!");
                Console.WriteLine("P2 CARDS IN HAND AT START OF TURN: " + p2.my_hand.Count);
                Console.WriteLine("I GO: " + p2.player_order);

                //Skip the first draw for the turn
                if(drawForTurn == true && turnCounter > 0)
                {
                   DrawCards(p2); 
                }

                turnCounter++;
                //Mana gain
                p2.player_mana = ManaGeneration(p2);

                Console.WriteLine("P2 MANA AT THE START OF TURN: " + p2.player_mana);

                //Cards in hand, player that plays cards, opponent
                actions.PlayCard(p2.my_hand, p2, p1);

                //See if you have more actions to do if not pass turn
                actions.CheckAction(p2); 

                if(p2.my_turn == false)
                {
                    drawForTurn = true;
                    p1.my_turn = true; //Pass the next turn after checking for no more actions
                }

                Console.WriteLine("P2 MANA AT THE END OF TURN: " + p2.player_mana);
                Console.WriteLine("P2 CARDS IN HAND AT END OF TURN: " + p2.my_hand.Count);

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
}