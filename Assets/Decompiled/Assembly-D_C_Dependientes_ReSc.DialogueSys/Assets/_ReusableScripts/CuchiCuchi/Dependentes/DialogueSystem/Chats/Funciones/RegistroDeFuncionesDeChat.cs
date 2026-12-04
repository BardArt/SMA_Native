using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Chats.Funciones
{
	public class RegistroDeFuncionesDeChat : CustomUpdatedMonobehaviourBase
	{
		public const string descritaVisualmente = "DescritaVisualmente";

		public const string generalmente = "General";

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("ConoceMainCharacter", this, GetType().GetMethod("ConoceMainCharacter"));
			Lua.RegisterFunction("RegistrarComoDescritoVisualmente", this, GetType().GetMethod("RegistrarComoDescritoVisualmente"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("ConoceMainCharacter");
			Lua.UnregisterFunction("RegistrarComoDescritoVisualmente");
		}

		public bool ConoceMainCharacter(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<MemoriaDeCharacterGeneralPermanente>().ConoceACurrentMainCharacter();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return true;
			}
		}

		public void RegistrarComoDescritoVisualmente(string id)
		{
			try
			{
				Guid id2 = Guid.Parse(id);
				MemoriaDeCharacterBase.Registrar(Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<MemoriaDeCharacterGeneralTemporal>(), "DescritaVisualmente", "General", data: true);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}
	}
}
