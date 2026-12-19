public static class Kata {
    public static string Quote(string fighter) => fighter.ToLowerInvariant() switch {
        "george saint pierre" => "I am not impressed by your performance.",
        _ => "I'd like to take this chance to apologize.. To absolutely NOBODY!"
    };
}