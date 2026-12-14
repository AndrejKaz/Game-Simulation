//Main class

class Program()
{
    public static void Main(string[] args)
    {
        //Initilize player
        Player player = new Player("Player", 0, 0, 100);

        //Initilize enemy
        Player enemy = new Player("Enemy", 0, 0, 100);

        //Call Game class
        var my_game = new Game();
        my_game.PlayGame(player, enemy);
    }
}