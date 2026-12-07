def guess_blue(blue_start, red_start, blue_pulled, red_pulled):
    blue_marbles_left = blue_start - blue_pulled
    red_marbles_left = red_start - red_pulled
    return blue_marbles_left / (blue_marbles_left + red_marbles_left)