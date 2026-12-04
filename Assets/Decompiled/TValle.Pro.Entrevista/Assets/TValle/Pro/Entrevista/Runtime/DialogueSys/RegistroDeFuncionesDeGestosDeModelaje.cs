using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Controlladores.Gestos;
using Assets.TValle.Pro.Entrevista.Runtime.Modelaje.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje.Modelos;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.UI;
using Assets._ReusableScripts.UI.Modales.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.DialogueSys
{
	public class RegistroDeFuncionesDeGestosDeModelaje : CustomMonobehaviour
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("GestuarModelajeConversante", this, GetType().GetMethod("GestuarModelajeConversante"));
			Lua.RegisterFunction("GestuarStopModelajeConversante", this, GetType().GetMethod("GestuarStopModelajeConversante"));
			Lua.RegisterFunction("StartCustomGestuar", this, GetType().GetMethod("StartCustomGestuar"));
			Lua.RegisterFunction("LoadCustomGestuarConversante", this, GetType().GetMethod("LoadCustomGestuarConversante"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("GestuarModelajeConversante");
			Lua.UnregisterFunction("GestuarStopModelajeConversante");
			Lua.UnregisterFunction("StartCustomGestuar");
			Lua.UnregisterFunction("LoadCustomGestuarConversante");
		}

		public static ControlladorDeGestosDeModelaje ObtenerControlladorGestosDeModelajeDeConversant()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<ControlladorDeGestosDeModelaje>();
		}

		public static CustomGestosDeModelaje ObtenerCustomGestosDeModelajeDeConversant()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<CustomGestosDeModelaje>();
		}

		public static FemaleCharacterModelo ObtenerModeloDeConversant()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<FemaleCharacterModelo>();
		}

		public static FemaleChar ObtenerModeloConversant()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<FemaleChar>(id);
		}

		private void LoadCustomGestureFileACustomGestos()
		{
			string asString = DialogueLua.GetVariable("SELECTED_CUSTOM_GESTURE_NAME").AsString;
			if (string.IsNullOrWhiteSpace(asString))
			{
				if (Application.isEditor)
				{
					Debug.LogWarning("Nombre a cargar es invalido: " + asString, this);
				}
				else
				{
					Debug.LogError("Nombre a cargar es invalido: " + asString, this);
				}
				return;
			}
			string data = string.Empty;
			SaveLoadGestos.Cargar(asString, out var image, ref data);
			try
			{
				if (data.Length == 0)
				{
					Singleton<MainCanvas>.instance.MostrartMsg("Custom Gesture", "Invalid Gesture File", 3f, waitInFront: true);
					return;
				}
				if (TargetChar.instance?.character == null)
				{
					throw new ArgumentNullException("currentChar", "currentChar null reference.");
				}
				try
				{
					GestosFacialesToDisk gestosFacialesToDisk = JsonUtility.FromJson<GestosFacialesToDisk>(data);
					CustomGestosDeModelaje customGestosDeModelaje = ObtenerCustomGestosDeModelajeDeConversant();
					customGestosDeModelaje.StartGestos();
					GestosFacialesShapesToEdit.LoadToCustomGestos(gestosFacialesToDisk.gestos, customGestosDeModelaje);
				}
				catch (Exception ex)
				{
					Debug.LogException(ex, this);
					Singleton<ModalWindow>.instance.AcumularErrores(ex.Message);
				}
				finally
				{
					UnityEngine.Object.Destroy(image);
				}
			}
			finally
			{
				UnityEngine.Object.Destroy(image);
			}
		}

		public void GestuarModelajeConversante(object reaccionObj)
		{
			try
			{
				ControlladorDeGestosDeModelaje controlladorDeGestosDeModelaje = ObtenerControlladorGestosDeModelajeDeConversant();
				FemaleCharacterModelo femaleCharacterModelo = ObtenerModeloDeConversant();
				if (!Enum.TryParse<ControlladorDeGestosDeModelaje.TipoDeExpresion>(reaccionObj.ToString(), out var result))
				{
					Debug.LogException(new InvalidOperationException(), this);
					return;
				}
				ObtenerCustomGestosDeModelajeDeConversant().EndGestos();
				int modelingExpInt = femaleCharacterModelo.GetModelingExpInt();
				controlladorDeGestosDeModelaje.Gestuar(result, Mathf.Lerp(20f, 60f, Mathf.InverseLerp(0f, 2f, modelingExpInt)), modelingExpInt);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void GestuarStopModelajeConversante()
		{
			try
			{
				ObtenerControlladorGestosDeModelajeDeConversant().DetenerOrdenes();
				ObtenerCustomGestosDeModelajeDeConversant().EndGestos();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void StartCustomGestuar()
		{
			try
			{
				PanelDeEditarGestosFaciales panel = Singleton<PanelDeEditarGestosFacialesGetter>.instance.panel;
				panel.SetTarget(ObtenerModeloConversant());
				panel.CrearYDibujar();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void LoadCustomGestuarConversante()
		{
			try
			{
				ObtenerControlladorGestosDeModelajeDeConversant().DetenerOrdenes();
				LoadCustomGestureFileACustomGestos();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}
	}
}
