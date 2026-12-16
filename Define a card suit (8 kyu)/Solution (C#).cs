using System.Collections.Generic;

namespace Solution {
    public partial class Kata {
        private static readonly Dictionary<char, string> card_suits = new() {
            ['♣'] = "clubs",
            ['♦'] = "diamonds",
            ['♥'] = "hearts",
            ['♠'] = "spades"
        };

        public static string DefineSuit(string card) => card_suits[card[card.Length - 1]];
    }
}