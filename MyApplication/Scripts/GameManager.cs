using System.Diagnostics.Tracing;

public class GameManager
{
    private int numSimulations = 10;
    private int enemyWins = 0;
    private int playerWins = 0;
    private int draw = 0;
    
    public void SimulateGames()
    {    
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
            //If i create a new deck i add another 50 cards so ill just copy it
            deck1 = deckManager.CreateDeck();
            deck2 = deckManager.CreateDeck();

            //Shuffle both decks
            deck1 = deckManager.ShuffleDeck(deck1);   
            deck2 = deckManager.ShuffleDeck(deck2);

            //Draw their starting hand
            hand1 = deckManager.StartingHand(deck1, hand1);
            hand2 = deckManager.StartingHand(deck2, hand2);

            //Initilize player: Name, Mana, Turn order, HP, their own deck, is it their turn?
            Player player = new Player("Player", 0, 0, 100, "None", deck1, hand1, false, trash1);
            //Initilize enemy
            Player enemy = new Player("Enemy", 0, 0, 100, "None", deck2, hand2, false, trash2);
            
            my_game.PlayGame(player, enemy);       
            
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
    }
}