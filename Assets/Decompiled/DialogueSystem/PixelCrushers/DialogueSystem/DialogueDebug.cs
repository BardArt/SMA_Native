using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public static class DialogueDebug
	{
		public enum DebugLevel
		{
			None,
			Error,
			Warning,
			Info
		}

		public const string Prefix = "Dialogue System";

		public static DebugLevel Level { get; set; }

		public static bool LogInfo => Level >= DebugLevel.Info && Debug.isDebugBuild;

		public static bool LogWarnings => Level >= DebugLevel.Warning && Debug.isDebugBuild;

		public static bool LogErrors => Level >= DebugLevel.Error && Debug.isDebugBuild;

		static DialogueDebug()
		{
			Level = DebugLevel.Warning;
		}
	}
}
