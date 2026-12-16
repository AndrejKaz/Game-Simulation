using System.Text.Json;

public class DeckManager
{
    //Variables
    public static int startingHand = 5;

    //The deck consists of all cards
    public List<Card> deck = new List<Card>();
    
    //This function only runs once then the deck gets shuffled every single game for both players
    public void CreateDeck()
    {
        //See how to actually make the deck using json
        //Get the json data
        string card_data = "CardData.json";
        string data = File.ReadAllText(card_data);

        //I have the data in a list -> based on num of copies append to the deck
        List<Card> cards = JsonSerializer.Deserialize<List<Card>>(data)!;
        
        //Its stupid 2 for loops but it works ig
        foreach(Card card in cards)
        {
            for(int card_copy = 1; card_copy <= card.card_copies; card_copy++)
            {
                deck.Add(card);
            }
        }
        
        deck.ToArray();

        Console.WriteLine(deck.Count);
    }

    public void DrawCards()
    {
        
    }

    public void ShuffleDeck()
    {
        
    }

}