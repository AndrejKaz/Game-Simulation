
public class CardTrash()
{
    public Stack<Card> player_trash = new Stack<Card>();

    public void ToTrash(Card card)
    {
        player_trash.Push(card);
        Console.WriteLine("I HAVE THIS MANY CARDS IN TRASH: " + player_trash.Count);
    }

}