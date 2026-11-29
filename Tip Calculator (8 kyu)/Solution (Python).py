import math

def calculate_tip(amount, rating):
    rating_tips = {"terrible": 0, "poor": 5, "good": 10, "great": 15, "excellent": 20}
    rating_lowercase = rating.lower()
    if rating_lowercase in rating_tips:
        return math.ceil(amount * rating_tips[rating_lowercase] / 100)
    return "Rating not recognised"