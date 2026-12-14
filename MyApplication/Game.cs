using System;

public class Game()
{
    //Var
    private bool isPlaying = true;
    private static int maxMana = 10;
    private int currentMana = 0;
    private int turnCounter = 1;
    
    //Coin flip mechanic to decide the turn order
    public int TurnOrder()
    {   
        Random rnd = new Random();
        int coin_flip = rnd.Next(1,3);

        return coin_flip;
    }    

    //End game after 15 turns
    public void endGame()
    {
        if(turnCounter == 15)
        {
            isPlaying = false;
        }
        else
        {
            turnCounter++;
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

        while (isPlaying)
        {  
            //Drawing cards and gen mana /Counts them twice
            p1.player_mana = ManaGeneration(p1);
            p2.player_mana = ManaGeneration(p2);


            //Play cards based on turn order
                //->No more action pass turn, opponent now plays
                //-> Special condition
                //-> Who plays what?


            //Debug time
            //Who am I
            Console.WriteLine("I am " + p1.player_name + " and i go " + p1.player_order
            + " I have " + p1.player_mana + " mana "
            + " this is " + turnCounter + " turn "
            );
            Console.WriteLine("I am " + p2.player_name + " and i go " + p2.player_order
            + " I have " + p2.player_mana + " mana "
            + " this is " + turnCounter + " turn "
            );
            
            endGame();
        }
    }
}