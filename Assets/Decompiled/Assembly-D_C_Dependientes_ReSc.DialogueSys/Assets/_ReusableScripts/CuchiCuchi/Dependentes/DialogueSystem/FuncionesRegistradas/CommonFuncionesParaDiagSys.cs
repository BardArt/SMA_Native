using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.FuncionesRegistradas
{
	public class CommonFuncionesParaDiagSys : CustomUpdatedMonobehaviourBase
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("IsLegacyGoTo", this, GetType().GetMethod("IsLegacyGoTo"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("IsLegacyGoTo");
		}

		public bool IsLegacyGoTo()
		{
			try
			{
				Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
				ICharacterNavegable characterNavegable = Singleton<CharacteresActivos>.instance.Obtener<Character>(id)?.GetComponentEnRoot<ICharacterNavegable>();
				return Singleton<ConfiguracionGeneralDeGamePlay>.instance.current.useLegacyGoTo || characterNavegable == null;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return true;
			}
		}
	}
}
