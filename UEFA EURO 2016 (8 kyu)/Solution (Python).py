def uefa_euro_2016(teams, scores):
    football_match = f"At match {teams[0]} - {teams[1]}, "
    if scores[0] == scores[1]:
        return football_match + "teams played draw."
    football_team_winner = teams[0] if scores[0] > scores[1] else teams[1]
    return football_match + f"{football_team_winner} won!"