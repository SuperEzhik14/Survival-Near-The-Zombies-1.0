namespace ClassLibrary1
{
    public static class Text
    {
        public static string ConvertNum4(int num)
        {

            string str = num.ToString();
            string str2 = "";
            for (int i = str.Length; i < 4; i++)
            {
                str2 += " ";
            }
            str2 += str;
            return str2;
        }
    }
}
