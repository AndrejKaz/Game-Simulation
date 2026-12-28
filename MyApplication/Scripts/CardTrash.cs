public class CardTrash()
{
    public List<Card> player_trash = new List<Card>();

    public void ToTrash(Card card)
    {
        player_trash.Add(card);
    }
}