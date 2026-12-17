
public class Trash()
{   
    Stack<Card> trash = new Stack<Card>();
    
    public void ToTrash(Card card)
    {   
    

        //Card was played at a specific index (Just go with 0 now)
        trash.Push(card);

        Console.WriteLine(trash.Count);
    }

}