using System.Text.Json;

public class DeckManager
{
    //Variables
    public static int startingHand = 5;

    //The deck consists of all cards
    public List<Card> deck = new List<Card>();
    public List<Card> hand = new List<Card>();
    private int deckSize = 0;
    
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

        deckSize = deck.Count;  
        Console.WriteLine(deckSize);
    }

    //Random shuffle ig with type is fine for some reason couldnt get it to work with an empty array
    public void ShuffleDeck<T>(List<T> deck)
    {
        for(int i = deckSize - 1; i > 0; i--)
        {
            Random rand = new Random(); 
            int j = rand.Next(1, deckSize);
            T temp = deck[i];
            deck[i] = deck[j];
            deck[j] = temp;
        }        
    }

    public void DrawCards()
    {
        if(hand.Count == 0)
        {
            for(int i = 0; i <= startingHand; i++)
            {
                hand.Add(deck[i]);
                deck.RemoveAt(i);
            }
        }
        //Spirit draw
        //Turn draw
    }
}