using System.Text.Json;

public class DeckManager
{
    //Variables
    private static int startingHand = 5;

    //The deck consists of all cards
    public List<Card> deck = new List<Card>();
    //Cards in hand
    public List<Card> hand = new List<Card>();
    private int deckSize = 0;  
    private static Random rand = new Random();
         
    
    //This function only runs once then the deck gets shuffled every single game for both players
    public List<Card> CreateDeck()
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

        return deck;
    }

    //Random shuffle ig with type is fine for some reason couldnt get it to work with an empty array
    public List<Card> ShuffleDeck(List<Card> deck)
    {     
        for(int i = 0; i < deckSize; i++)
        {
            int j = rand.Next(0, deckSize);
            Card temp = deck[i];
            deck[i] = deck[j];
            deck[j] = temp;
        }       

        return deck; 
    }

    //Draw 5 cards, lol didnt add hand ref
    public List<Card> StartingHand(List<Card> deck, List<Card> hand)
    {
        if(hand.Count == 0)
        {
            for(int i = 0; i < startingHand; i++)
            {
                hand.Add(deck[0]);
                deck.RemoveAt(0);
            }
        }
        return hand;
    }
}