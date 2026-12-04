using System.IO;

public class HandleTextFile
{
	public static void WriteTextFile(string filePath, string text)
	{
		File.WriteAllText(filePath, text);
	}
}
