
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
    public List<Card> opponentHand { get; set; }
    public List<Card> opponentTrash { get; set; }
    public List<Card> currentlyPlayed { get; set; }
    public int gameId { get; set; }

    //Storage for vectors
    //Store vector info after every card that has been played
    public Vectors(float pHP, float oHP, int pMana, int oMana, int totMana, List<Card> hand, List<Card> trash, List<Card> ohand, List<Card> otrash, List<Card> currPlayed, int id)
    {
        playerHp = pHP;
        opponentHp = oHP;
        playerMana = pMana;
        opponentMana = oMana;
        maxMana = totMana;
        playerHand = hand;
        playerTrash = trash;
        opponentHand = ohand;
        opponentTrash = otrash;
        currentlyPlayed = currPlayed;
        gameId = id;
    }
}