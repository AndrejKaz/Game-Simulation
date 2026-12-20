
public class CardTrash()
{
    public Stack<Card> player_trash = new Stack<Card>();

    public void ToTrash(Card card)
    {
        player_trash.Push(card);

    }
}