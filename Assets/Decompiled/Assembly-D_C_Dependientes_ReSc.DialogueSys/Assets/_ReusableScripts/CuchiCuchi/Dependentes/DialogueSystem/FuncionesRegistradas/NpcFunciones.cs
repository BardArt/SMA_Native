using System;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.FuncionesRegistradas
{
	public class NpcFunciones : CustomUpdatedMonobehaviourBase
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("NpcExisteEmMemoria", this, typeof(NpcFunciones).GetMethod("NpcExisteEmMemoria"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("NpcExisteEmMemoria");
		}

		public bool NpcExisteEmMemoria()
		{
			Debug.LogException(new NotImplementedException(), this);
			return false;
		}
	}
}
