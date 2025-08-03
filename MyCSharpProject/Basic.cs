namespace basic
{
    public static class Print
    {
        public static void print(string message)
        {
            System.Console.Write(message);
        }
        public static string input()
        {
            int message = Console.Read();
            char c = (char)message;
            string str = c.ToString();
            return str;
        }
    }
}