
public class CardTrash()
{
    public Stack<Card> player_trash = new Stack<Card>();

    public void ToTrash(Card card)
    {
        player_trash.Push(card);

        foreach(Card card1 in player_trash)
        {
            Console.WriteLine("I AM IN TRASHHH " + card1);
        }
    }
}