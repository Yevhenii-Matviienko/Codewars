public static class Kata {
    public static string Leo(int oscar) {
        return oscar switch {
            86 => "Not even for Wolf of wallstreet?!",    
            88 => "Leo finally won the oscar! Leo is happy", 
            > 88 => "Leo got one already!",                   
            _ => "When will you give Leo an Oscar?"         
        };
    }
}