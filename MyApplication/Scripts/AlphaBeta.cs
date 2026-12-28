using System.Globalization;
using System.Numerics;

public class AlphaBeta()
{
    public float maxVal(Node node, float a, float b, Player p1, Player p2)
    {
        float value = float.MinValue;

        if(node == null) return value;

        if(node.Children.Count == 0 && node != null)
        {
            return node.NodeValue(p1, p2);
        }

        foreach(Node child in node.Children)
        {
            float childVal = minVal(child, a, b, p1, p2);

            if(childVal > value)
            {
                value = childVal;
            }

            //We stop search if we find something bigger
            if(childVal >= b)
            {
                return value;
            }

            if(childVal > a)
            {
                a = value;
            }
        }

        return value;
    }

    public float minVal(Node node, float a, float b, Player p1, Player p2)
    {
        float value = float.MaxValue;

        if(node == null) return value; 

        if(node.Children.Count == 0 && node != null)
        {
            return node.NodeValue(p1, p2);
        }

        foreach(Node child in node.Children)
        {
            float childVal = maxVal(child, a, b, p1, p2);
            
            if(childVal< value)
            {
                value = childVal;
            }

            if(childVal <= a)
            {
                return value;
            }

            if(childVal < b)
            {
                b = value;
            }
        }           

        return value;
    }

    //Search for the best value, then we need to play that card
    public Card? search(Node node, float best, Player p1, Player p2)
    {
        best = float.MinValue;

        Card? chosenCard = null;
    
        foreach(Node child in node.Children)
        {
            //Child val for the node that we are searching
            float childVal = minVal(child, best, float.MaxValue, p1, p2);

            if(childVal > best)
            {
                best = childVal;
                chosenCard = child.chosenCard;
            }
        }
        
        return chosenCard;
    }
}