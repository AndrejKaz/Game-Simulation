//Main class

class Program()
{
    public static void Main(string[] args)
    {
        //Initilize player: Name, Mana, Turn order, HP
        Player player = new Player("Player", 0, 0, 100, "None");
        //Initilize enemy
        Player enemy = new Player("Enemy", 0, 0, 100, "None");

        //Card -> type, subtype, cost, util, dmg, protection, prio
        Card card = new Card("Fury", "None", 1, 0, 8, 0, "None",2);



        //Call Game class
        // var my_game = new Game();
        // my_game.PlayGame(player, enemy);
        DeckManager deckManager = new DeckManager();
        deckManager.CreateDeck();
    }
}
