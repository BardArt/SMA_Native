using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.FuncionesRegistradas
{
	public class DebugLogFunciones : CustomUpdatedMonobehaviourBase
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("DebugLog", this, typeof(DebugLogFunciones).GetMethod("DebugLog"));
			Lua.RegisterFunction("DebugLogError", this, typeof(DebugLogFunciones).GetMethod("DebugLogError"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("DebugLog");
			Lua.UnregisterFunction("DebugLogError");
		}

		public bool DebugLog(string log)
		{
			if (string.IsNullOrEmpty(log))
			{
				return false;
			}
			Debug.Log(log, this);
			return true;
		}

		public bool DebugLogError(string log)
		{
			if (string.IsNullOrEmpty(log))
			{
				return false;
			}
			Debug.LogWarning(log, this);
			return true;
		}
	}
}
