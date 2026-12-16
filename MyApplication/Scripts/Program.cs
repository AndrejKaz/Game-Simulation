//Main class

class Program()
{
    public static void Main(string[] args)
    {
        //Initilize player: Name, Mana, Turn order, HP
        Player player = new Player("Player", 0, 0, 100, "None");
        //Initilize enemy
        Player enemy = new Player("Enemy", 0, 0, 100, "None");


        //Call Game class
        // var my_game = new Game();
        // my_game.PlayGame(player, enemy);
        DeckManager deckManager = new DeckManager();
        deckManager.CreateDeck();
        deckManager.ShuffleDeck(deckManager.deck);
        deckManager.DrawCards();


        //Shuffled cards in deck
        // for(int i = 0; i < 50; i++)
        // {
        //     Console.WriteLine(deckManager.deck[i]);
        // }

        //Starting hand
        for(int i = 0; i < 5; i++)
        {
            Console.WriteLine(deckManager.hand[i]);
        }


    }
}
