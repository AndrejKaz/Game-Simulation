using System.Diagnostics.Tracing;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

public class GameManager
{
    //Make 1000 games to be random at all times
    private int numSimulations = 10000;
    private int randomGames = 1000;
    private int enemyWins = 0;
    private int playerWins = 0;
    private int draw = 0;
    
    //Ref
    RandomizeGames randomizeGames = new RandomizeGames();

    public void SimulateGames()
    {    
        StoreGames storeGames = new StoreGames();

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            IncludeFields = true
        };

        //Loop through sim games
        for(int i = 0; i < numSimulations; i++)
        {
            //Deck ref
            DeckManager deckManager = new DeckManager();
            List<Card> deck1 = new List<Card>(deckManager.deck);
            List<Card> deck2 = new List<Card>(deckManager.deck);
            List<Card> trash1 = new List<Card>();
            List<Card> trash2 = new List<Card>();
            List<Card> hand1 = new List<Card>(deckManager.hand);
            List<Card> hand2 = new List<Card>(deckManager.hand);

            //Game ref
            Game my_game = new Game();

            //Create both decks for both players
            deck1 = deckManager.CreateDeck();
            deck2 = deckManager.CreateDeck();

            //Shuffle both decks
            deck1 = deckManager.ShuffleDeck(deck1);
            deck2 = deckManager.ShuffleDeck(deck2);

            //Normal game values
            int playerHP = 100;
            int enemyHP = 100;
            int playerMana = 0;
            int enemyMana = 0;

            if (i < randomGames)
            {
                //Random game
                playerHP = randomizeGames.RandomHP();
                enemyHP = randomizeGames.RandomHP();
                playerMana = randomizeGames.RandomMana();
                enemyMana = randomizeGames.RandomMana();

                hand1 = randomizeGames.RandomHand(deck1);
                hand2 = randomizeGames.RandomHand(deck2);
            }
            else
            {
                //Normal starting hand
                hand1 = deckManager.StartingHand(deck1, hand1);
                hand2 = deckManager.StartingHand(deck2, hand2);
            }

            //Initilize player: Name, Mana, Turn order, HP, their own deck, is it their turn?
            Player player = new Player("Player", playerMana, 0, playerHP, "None", deck1, hand1, false, trash1, 0);
            //Initilize enemy
            Player enemy = new Player("Enemy", enemyMana, 0, enemyHP, "None", deck2, hand2, false, trash2, 0);


            my_game.PlayGame(player, enemy, storeGames);       
            
            if(player.player_hp <= 0)
            {
                enemyWins++;
            }

            else if(enemy.player_hp <= 0)
            {
                playerWins++;
            }
            else
            {
                draw++;
            }
        }

        Console.WriteLine("NUM OF PLAYER WINS: " + playerWins);
        Console.WriteLine("NUM OF ENEMEY WINS: " + enemyWins);
        Console.WriteLine("NUM OF DRAWS: " + draw);
    
        // string json = JsonSerializer.Serialize(storeGames.store, options);
        // File.WriteAllText("vectors.json", json);

        Console.WriteLine("Simulated games with vectors!!!");
        Console.WriteLine("Num of vectors stored: " + storeGames.store.Count);

        File.WriteAllLines("vectors.csv", storeGames.store.Select(v => JsonSerializer.Serialize(new
        {
            v.gameId,
            v.playerHp,
            v.opponentHp,
            v.playerMana,
            v.opponentMana,
            v.maxMana,
            hand = v.playerHand.Select(c => c.card_id),
            trash = v.playerTrash.Select(c => c.card_id),
            played = v.currentlyPlayed.Select(c => c.card_id),
            opphand = v.opponentHand.Select(c => c.card_id),
            opptrash = v.opponentTrash.Select(c => c.card_id),
        })));
    }
}