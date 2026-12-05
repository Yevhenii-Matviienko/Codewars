from preloaded import DECK

def define_suit(card):
    card_suits = {"C": "clubs", "D": "diamonds", "H": "hearts", "S": "spades"}
    return card_suits[card[-1]]