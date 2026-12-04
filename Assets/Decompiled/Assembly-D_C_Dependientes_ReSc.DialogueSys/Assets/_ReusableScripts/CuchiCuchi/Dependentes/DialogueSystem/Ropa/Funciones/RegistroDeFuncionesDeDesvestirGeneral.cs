using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias.AI.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Ropa.Funciones
{
	public class RegistroDeFuncionesDeDesvestirGeneral : CustomUpdatedMonobehaviourBase
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("EstaDesnudo", this, GetType().GetMethod("EstaDesnudo"));
			Lua.RegisterFunction("DijoEstarDesnudo", this, GetType().GetMethod("DijoEstarDesnudo"));
			Lua.RegisterFunction("RegisDijoEstarDesnudo", this, GetType().GetMethod("RegisDijoEstarDesnudo"));
			Lua.RegisterFunction("AlgunaPrendaConsentida", this, GetType().GetMethod("AlgunaPrendaConsentida"));
			Lua.RegisterFunction("DijoNingunaPrendaConsentida", this, GetType().GetMethod("DijoNingunaPrendaConsentida"));
			Lua.RegisterFunction("RegisDijoNingunaPrendaConsentida", this, GetType().GetMethod("RegisDijoNingunaPrendaConsentida"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("EstaDesnudo");
			Lua.UnregisterFunction("DijoEstarDesnudo");
			Lua.UnregisterFunction("RegisDijoEstarDesnudo");
			Lua.UnregisterFunction("AlgunaPrendaConsentida");
			Lua.UnregisterFunction("DijoNingunaPrendaConsentida");
			Lua.UnregisterFunction("RegisDijoNingunaPrendaConsentida");
		}

		private Character ObtenerCharacter(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
		}

		public bool AlgunaPrendaConsentida(string id)
		{
			try
			{
				return ObtenerCharacter(id).GetComponentInChildren<ConsentNecesario>().AlgunoConsentidoSinJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool DijoNingunaPrendaConsentida(string id)
		{
			try
			{
				return ObtenerCharacter(id).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>().RegistrardaDijoNingunaPrendaConsent();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoNingunaPrendaConsentida(string id)
		{
			try
			{
				ObtenerCharacter(id).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>().RegistrarDijoNingunaPrendaConsent();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public bool EstaDesnudo(string id)
		{
			try
			{
				return ObtenerCharacter(id).GetComponentInChildren<IRopaManager>().CantidadPiezasCubriendo((RopaCubre)(-1), ignorarOcultas: true) <= 0;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool DijoEstarDesnudo(string id)
		{
			try
			{
				return ObtenerCharacter(id).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>().RegistrardaDijoEstarDesnuda();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public void RegisDijoEstarDesnudo(string id)
		{
			try
			{
				ObtenerCharacter(id).GetComponentInChildrenNotNull<MemoriaDeRegistroDePeticionesDeQuitarRopa>().RegistrarDijoEstarDesnuda();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}
	}
}
