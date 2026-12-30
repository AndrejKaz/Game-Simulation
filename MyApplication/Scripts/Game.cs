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
    private int maxTurns = 200; //100 max turns
    private int maxManaTurn = 0;
    private static int gameCount = 0;

    //Reference
    CardPlay actions = new CardPlay();
    //player hp, opponent hp, player mana, opponent mana, max mana, player hand, player trash, currently played cards
    Vectors vectors = new Vectors(0, 0, 0, 0, 0, null, null, null, null, null, 0);
    public StoreGames storeGames = new StoreGames();

    private bool EndGame()
    {
        if(turnCounter > maxTurns)
        {
            isPlaying = false;
        }
        
        if(isPlaying == false)
        {
            storeGames.store.Add(vectors);
        }

        return isPlaying;
    }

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
        while(player.my_hand.Count > maxHand)
        {
            Card worst = player.my_hand.MinBy(c => c.card_damage + c.card_sustain + c.card_utility)!;
            player.my_hand.Remove(worst);
            player.my_trash.Add(worst);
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

        player.player_mana = Math.Min(player.player_mana, maxMana);

        return player.player_mana;
    }

    private void StoreVectors(Player p1, Player p2, StoreGames storeGames)
    {
        storeGames.store.Add(new Vectors(p1.player_hp, p2.player_hp, p1.player_mana, p2.player_mana, maxMana, new List<Card>(p1.my_hand), new List<Card>(p1.my_trash), new List<Card>(p2.my_hand), new List<Card>(p2.my_trash), new List<Card>(actions.currently_played), gameCount));
    }

    private void ShuffleTrash(Player player)
    {
        if(player.my_deck.Count > 0) return;

        DeckManager deckManager = new DeckManager();
        player.my_deck = deckManager.ShuffleDeck(new List<Card>(player.my_trash));
        player.my_trash.Clear();
    }

    public void PlayGame(Player p1, Player p2, StoreGames storeGames)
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

        vectors.gameId = gameCount++;
        //Game loop
        while (isPlaying)
        {
            if (p1.my_turn)
            {
                //Start phase
                if(manaGenerated == false)
                {
                    p1.player_mana = ManaGeneration(p1);
                    manaGenerated = true;
                }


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

                    StoreVectors(p1, p2, storeGames);

                    maxManaTurn = Math.Max(maxManaTurn, p1.player_mana);                    

                    //Store vector after each card that is being played
                    // vectors.gameId = gameCount;
                    // vectors.playerHp = p1.player_hp;
                    // vectors.opponentHp = p2.player_hp;
                    // vectors.playerMana = p1.player_mana;
                    // vectors.opponentMana = p2.player_mana;
                    // vectors.maxMana = maxManaTurn;
                    // vectors.playerHand = p1.my_hand;
                    // vectors.playerTrash = p1.my_trash;
                    // vectors.opponentHand = p2.my_hand;
                    // vectors.opponentTrash = p2.my_trash;
                    // vectors.currentlyPlayed = actions.currently_played;                    

                    IsDead(p2);
                }
                else //End phase
                {
                    p1.my_turn = false;
                    drawForTurn = true;
                    manaGenerated = false;
                    turnCounter++;
                    TrashHand(p1, p2);
                    p1.p_player_hp = p1.player_hp;
                    p2.my_turn = true;
                }
            }
            else
            {
                //Start phase
                if(manaGenerated == false)
                {
                    p2.player_mana = ManaGeneration(p2);
                    manaGenerated = true;
                }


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
                    
                    StoreVectors(p1, p2, storeGames);

                    //Store vector val
                    // vectors.playerHp = p1.player_hp;
                    // vectors.opponentHp = p2.player_hp;
                    // vectors.playerMana = p1.player_mana;
                    // vectors.opponentMana = p2.player_mana;
                    // vectors.maxMana = maxManaTurn;
                    // vectors.playerHand = p1.my_hand;
                    // vectors.playerTrash = p1.my_trash;
                    // vectors.opponentHand = p2.my_hand;
                    // vectors.opponentTrash = p2.my_trash;
                    // vectors.currentlyPlayed = actions.currently_played;

                    IsDead(p1);
                }
                else //End phase
                {
                    p2.my_turn = false;
                    drawForTurn = true;
                    manaGenerated = false;
                    turnCounter++;
                    TrashHand(p2, p1);
                    p2.p_player_hp = p2.player_hp;
                    p1.my_turn = true;
                }
            }
            EndGame();
        }    
        StoreVectors(p1, p2, storeGames);
    }
}