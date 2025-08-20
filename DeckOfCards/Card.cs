using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeckOfCards
{
    public class Card
    {
        // create card properties
        public string Rank { get; set; }
        public string Color { get; set; }
        public string Suit { get; set; }

        // create a static collection of colors using a dictionary of key value pairs
        public static Dictionary<string, string> ColorCollection = new Dictionary<string, string>
        {
            {"Spades", "Black" },
            {"Diamonds", "Red" },
            {"Clubs", "Black" },
            {"Hearts", "Red" },
        };

        // create a static collection suit using a list of strings
        public static List<string> SuitCollection = new List<string>
        {
            {"Spades"},
            {"Hearts"},
            {"Clubs"},
            {"Diamonds"},

        };

        // create a static collection of card ranking using a dictionary of key value pairs
        public static Dictionary<int, string> RankCollection = new Dictionary<int, string>
        {
            {1, "A"},
            {2, "2"},
            {3, "3"},
            {4, "4"},
            {5, "5"},
            {6, "6"},
            {7, "7"},
            {8, "8"},
            {9, "9"},
            {10, "10"},
            {11, "J"},
            {12, "Q"},
            {13, "K"},
        };

     

      

    }
    
    


    
}
