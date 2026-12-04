using System.Reflection;

namespace PixelCrushers.DialogueSystem
{
	public static class NWNTools
	{
		public static void RegisterNWScriptFunction(object target, MethodInfo function)
		{
			Lua.RegisterFunction("NWScript", target, function);
		}
	}
}
