using System;

public class Game()
{
    public static bool isPlaying = true;
    
    public int TurnOrder()
    {   
        Random rnd = new Random();
        int coin_flip = rnd.Next(1,3);
        return coin_flip;
    }    

    private int ManaGeneration()
    {
        int mana_incr = 0;
        mana_incr += 1;
        return mana_incr;
    }

    public void PlayGame(Player p1, Player p2)
    {
        while (isPlaying)
        {
            Console.WriteLine(p1.player_name);
            Console.WriteLine(p2.player_name);
            isPlaying = false;
        }
    }
}