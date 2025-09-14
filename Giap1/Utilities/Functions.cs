using System.Security.Cryptography;
using System.Text;

namespace Giap1.Utilities
{
    public class Functions
    {
        public static string TitleSlug (string type,string title,string id)
        {
            return type +"-"+ SlugGenerator.SlugGenerator.GenerateSlug(title) +"-" + id.ToString() + ".html";
        }
        public static string MD5Hash(string text)
        {
            MD5 d5 = new MD5CryptoServiceProvider();
            d5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(text));
            byte[] result = d5.Hash;
            StringBuilder str = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
                str.Append(result[i].ToString("x2"));
            return str.ToString();
        }

        public static string MD5Password(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            string str = MD5Hash(text);
            for (int i = 0; i < 5; i++)
                str = MD5Hash(str + str);
            return str;
        }
    }
    
}
