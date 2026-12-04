using System;
using System.IO;

namespace Assets.TValle.Tools.Runtime.Moddding
{
	public static class Directorys
	{
		public const string companyName = "TValle Games";

		public const string productName = "Some Modeling Agency";

		public const string modsFolderName = "Mods";

		public const string clothingFolderName = "Clothing";

		public const string scriptingFolderName = "Scripts";

		public static readonly string clothingModsPath;

		public static readonly string scriptingModsPath;

		public static readonly string clothingModsTypePath;

		private static readonly char[] m_invalid;

		static Directorys()
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
			clothingModsPath = Path.Combine(folderPath, "TValle Games", "Some Modeling Agency", "Mods", "Clothing");
			scriptingModsPath = Path.Combine(folderPath, "TValle Games", "Some Modeling Agency", "Mods", "Scripts");
			clothingModsTypePath = string.Format("{{{0}.{1}}}", typeof(Directorys).FullName, "clothingModsPath");
			m_invalid = Path.GetInvalidPathChars();
		}

		public static string RemoveInvalid(string srt)
		{
			return srt.Trim(m_invalid);
		}
	}
}
