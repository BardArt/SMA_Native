using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.Emociones;
using Assets._ReusableScripts.CuchiCuchi;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.AI.Runtime.DialogueSystem
{
	public class RegistroDeFuncionesDeMaleAI : CustomMonobehaviour
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("MaleAscoMayorA", this, GetType().GetMethod("MaleAscoMayorA"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("MaleAscoMayorA");
		}

		private EmocionesMasculinas ObtenerEmosDeActor()
		{
			string asString = DialogueLua.GetVariable("ActorID").AsString;
			return ObtenerEmos(asString);
		}

		private EmocionesMasculinas ObtenerEmos(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2).GetComponentInChildren<EmocionesMasculinas>();
		}

		public bool MaleAscoMayorA(float value)
		{
			try
			{
				return ObtenerEmosDeActor().asco.value.total > value;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}
	}
}
