RMays.Blackjack

What does this program do?

... I'm not sure yet.
I want to write a program that finds the best decision to make in Blackjack given:
- Dealer's up card
- Player's current points
- Count of each card remaining in the deck

Possible decisions
- Stand
- Hit
- Double down
- Surrender
- Split

Game options:
- Too many to list here; some examples:
  - 8 decks
  - Splitting aces only once
  - Split aces only get 1 additional card
  - Can split non-Aces up to 3 times
  - Dealer stands on all 17s (S17)
  - Even money insurance when player has blackjack and dealer has an ace
  - Early surrender

Future things:
- Figure out how different card counting strategies would do
  - High / Low system (+1 for low cards, -1 for high cards, some deviations based on count)
- Maybe find a better way to count cards?
  - Assume: We know how many decks are remaining, to the nearest 0.5


Algorithm:
Initialize the deck (8 deck shoe):
 32x 2
 32x 3
 32x 4
 32x 5
 32x 6
 32x 7
 32x 8
 32x 9
128x T
 32x A
Pop a random card; this is the dealer's up card.
Pop two random cards; this is the players' hand.
Pop a random card (hidden); this is the dealer's 2nd card.

NEW: Ignore the following block.  (This can be figured out later; it's 'insurance' and 'even money'.)
If the dealer's up card is an Ace, ...
  If the player has blackjack,
    The player can pay 'even money' instead of insurance.
    If the player announces 'even money'.
      If the dealer now has Blackjack:
        The player wins 2 units.
        The next hand is dealt
    Otherwise (player doesn't announce 'even money'),
      If the dealer has Blackjack:
        The player loses their bet
        The next hand is dealt.
  Else if the player does NOT have blackjack:
    The player can buy insurance.
    If the player wants to buy insurance:
      The player pays 0.5 units.
      If the dealer has 21:
        The player wins 1.5 units.
        The player loses their original bet.
        The next hand is dealt.
    Otherwise (player doesn't want insurance):
      If the dealer has Blackjack:
        The player loses their bet
        The next hand is dealt.

Player then makes decisions until they BUST (points are over 21), STAND (refuse any more cards), or DOUBLE DOWN.
  Hit: Player gets another card.
  Stand: Player's turn is done.
  Double down (only if player has exactly 2 cards): Player pays 1, they get one card, then their turn is done.
  Split: (only if player has exactly 2 cards AND they are the same value):
    Player pays 1, splits their two cards into two new hands, and is dealt two new cards.  They play both hands separately.
  Surrender: (only if player has exactly 2 cards):
    Dealer's cards are revealed.  If they DON'T have 21, then the player gets 0.5 units.  Then the hand is over.
Dealer then
  H17: Dealer hits on soft 17, and stands on 18+.
  S17: Dealer stands on 17+.
If player's points are over 21, they lose (player wins 0).
Otherwise:
  If dealer's points are over 21, player wins 2.
  If dealer's points are the same as the player's, player wins 1.

