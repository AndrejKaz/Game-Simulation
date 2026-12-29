public class RandomizeGames
{
    private readonly Random random = new Random();

    public int RandomHP() => random.Next(1, 101);      
    public int RandomMana() => random.Next(0, 11);     
    public int RandomHandSize() => random.Next(1, 8);  

    public List<Card> RandomHand(List<Card> deck)
    {
        int size = Math.Min(RandomHandSize(), deck.Count);
        List<Card> hand = deck.GetRange(0, size);
        deck.RemoveRange(0, size);
        return hand;
    }
}