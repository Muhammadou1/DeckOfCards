namespace DeckOfCards
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CardDeck cardDeck = new CardDeck();
            cardDeck.CreateCardDeck();
            cardDeck.ShuffleCardDeck();

            List<Card> sortedCard = cardDeck.SortCardDeck(cardDeck.cardCollection);
            cardDeck.DisplayCardDeck(sortedCard);




            //int[] num = [1, 2, 3, 4, 5];

            //for (int i = 0; i < num.Length; i++)
            //{
            //    Console.WriteLine(num[i]);
            //}




            //int[] nums = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            //Random rand = new Random();

            //for(int i = nums.Length - 1; i > 0; i--)
            //{
            //    int j = rand.Next(0, i + 1);

            //    int temp = nums[i];
            //    nums[i] = nums[j];
            //    nums[j] = temp;
            //}
            //Console.WriteLine(string.Join(", ", nums));


        }
    }
}
