using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        string path = @"c:\Users\admin\Documents\dayne\QuanLyAnNinhTratTu\QuanLyAnNinhTratTu\Views\VuViecTTXH\Edit.cshtml";
        string[] lines = File.ReadAllLines(path, Encoding.UTF8);
        
        string testLine = "";
        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Contains("ThÃªm m"))
            {
                testLine = lines[i];
                break;
            }
            if (lines[i].Contains("Vi pháº¡m"))
            {
                testLine = lines[i];
                break;
            }
            if (lines[i].Contains("Chá» n loáº¡i"))
            {
                testLine = lines[i];
                break;
            }
        }

        Console.WriteLine("Original corrupted: " + testLine);

        int[] codepages = { 1252, 1258, 28591 }; // 1252 (Western), 1258 (Vietnamese), 28591 (ISO-8859-1)
        foreach (var cp in codepages)
        {
            try
            {
                Encoding enc = Encoding.GetEncoding(cp);
                byte[] bytes = enc.GetBytes(testLine);
                string fixedStr = Encoding.UTF8.GetString(bytes);
                Console.WriteLine($"CodePage {cp}: " + fixedStr);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CodePage {cp} Error: " + ex.Message);
            }
        }
    }
}
