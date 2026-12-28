
public class Vectors
{
    //Var for vectors
    public float playerHp { get; set; }
    public float opponentHp { get; set; }
    public int playerMana { get; set; }
    public int opponentMana { get; set; }
    public int maxMana { get; set; } //That was achieved this turn
    public List<Card> playerHand { get; set; }
    public List<Card> playerTrash { get; set; }
    public List<Card> currentlyPlayed { get; set; }

    //Storage for vectors
    public List<Vectors> myVector { get; } = new List<Vectors>();
    
    //After each turn update vectors, when game ends store them in something else, thats the output

    //Store vector info after every card that has been played
    public Vectors(float pHP, float oHP, int pMana, int oMana, int totMana, List<Card> hand, List<Card> trash, List<Card> currPlayed)
    {
        playerHp = pHP;
        opponentHp = oHP;
        playerMana = pMana;
        oMana = opponentMana;
        playerHand = hand;
        playerTrash = trash;
        currentlyPlayed = currentlyPlayed;
    }

}