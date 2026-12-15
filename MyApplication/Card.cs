using System.Dynamic;

public class Card
{
    //In json add number of copies
    public string card_type { get; set; }
    public string card_sub_type { get; set; }
    public int card_cost { get; set; }
    public int card_utility { get; set; }
    public int card_damage { get; set; }
    public int card_sustain { get; set; }
    public int card_priority { get; set; }
    public string card_effect { get; set; }

    public Card(string type, string sub_type, int cost, int util, int dmg, int sustain, string effect ,int prio)
    {
        card_type = type;
        card_sub_type = sub_type;
        card_cost = cost;
        card_utility = util;
        card_damage = dmg;
        card_sustain = sustain;
        card_effect = effect;
        card_priority = prio;
    }
}