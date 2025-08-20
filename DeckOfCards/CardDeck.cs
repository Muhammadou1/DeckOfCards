using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeckOfCards
{
    public class CardDeck
    {
      // create a list of cards object
      public List<Card> cardCollection = new List<Card>();

        public void CreateCardDeck()
        {
            //create a new collection of cards
            // loop through the suits and ranks to create a card object for each combination
            // add it to the cardCollection
            // call the static properties from the Card class to get the suits and ranks
            cardCollection = new List<Card>();
            foreach (var suit in Card.SuitCollection)
            {
                foreach(var rank in Card.RankCollection)
                {
                    Card card = new Card();
                    card.Suit = suit;
                    card.Rank = rank.Value;
                    card.Color = Card.ColorCollection[suit];
                    cardCollection.Add(card);
                }
            }
        }
        public void ShuffleCardDeck()
        {
            // create a random number genarator
            // loop through the cardCollection in reverse order
            // generate random index from 0 to i
            // shuffle the cardCollection using the Fisher-Yates shuffle algorithm(Swapping)

            Random rand = new Random();
            for(int i = cardCollection.Count - 1; i > 0; i--)
            {
                int j = rand.Next(0, i + 1);
                Card tempCard = cardCollection[i];
                cardCollection[i] = cardCollection[j];
                cardCollection[j] = tempCard;
            }

        }

        public List<Card> SortCardDeck(List<Card> sortList)
        {
            ////using LINQ
            //var sorted = sortList.OrderBy(card => Card.SuitCollection.IndexOf(card.Suit))
            //    .ThenByDescending(card => Card.RankCollection.First(x => x.Value == card.Rank).Key).ToList();
            //return sorted;

            // Create a new list to hold the sorted cards
            // loop through the suitCollection inside sortList
            // create a list for suitCard
            // and grab each card in suit, then add to the suitCard
            //  create a list for orderByRank 
            // loop through each rank collection value in card in descending order and grab the rankCard, add to orderByRank
            // add the orderByRank to the sortedCards

            List<Card> sortedCards = new List<Card>();
            foreach (var suit in Card.SuitCollection)
            {
                List<Card> suitCard = new List<Card>();
                foreach (var card in sortList)
                {
                    if (card.Suit == suit)
                    {
                        suitCard.Add(card);
                    }
                }
                List<Card> orderByRank = new List<Card>();
                //for (int rank = Card.RankCollection.Count; rank >= 1; rank--) 
                for (int rank = 1; rank <= Card.RankCollection.Count; rank++)

                {
                    string rankValueLookUp = Card.RankCollection[rank];
                    foreach (var rankValues in suitCard)
                    {
                        if (rankValues.Rank == rankValueLookUp)
                        {
                            orderByRank.Add(rankValues);
                        }
                    }
                }
                foreach (var cards in orderByRank)
                {
                    sortedCards.Add(cards);
                }
            }
            return sortedCards;
        }

        public void DisplayCardDeck(List<Card> displayCard)
        {
           foreach(Card card in displayCard)
            {
                //Console.WriteLine(card.Color);
                //Console.WriteLine(card.Suit);
                //Console.WriteLine(card.Rank);

                Console.WriteLine($"{card.Color}  {card.Suit}  {card.Rank}");
            }
        }
    }
}
