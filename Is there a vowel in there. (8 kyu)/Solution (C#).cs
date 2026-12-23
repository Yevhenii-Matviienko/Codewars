public class Kata {
    public static object[] IsVow(int[] a) {        
        object[] result = new object[a.Length];
        for (int index = 0; index < a.Length; index++) {
            char symbol = (char)a[index];
            if (symbol == 'a' || symbol == 'e' || symbol == 'i' || symbol == 'o' || symbol == 'u') {
                result[index] = symbol.ToString();  
            }
            else {
                result[index] = a[index]; 
            }         
        }
        return result;
    }
}