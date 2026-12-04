using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Modelaje.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Modelaje;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.UI;
using Assets._ReusableScripts.UI.Modales.Globales;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.DialogueSys
{
	public class RegistroDeFuncionesDeMakeover : AplicableCustomMonobehaviour
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("StartCustomMakeover", this, GetType().GetMethod("StartCustomMakeover"));
			Lua.RegisterFunction("LoadCustomMakeoverConversante", this, GetType().GetMethod("LoadCustomMakeoverConversante"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("StartCustomMakeover");
			Lua.UnregisterFunction("LoadCustomMakeoverConversante");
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

		public static AlteradoresDeAparienciaFemenina ObtenerAlteradoresDeConversant()
		{
			Guid id = Guid.Parse(DialogueLua.GetVariable("ConversantID").AsString);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id).GetComponentInChildren<AlteradoresDeAparienciaFemenina>();
		}

		private void LoadCustomMakeoverFileACharacter()
		{
			string asString = DialogueLua.GetVariable("SELECTED_CUSTOM_MAKEOVER_NAME").AsString;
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
			SaveLoadMakeover.Cargar(asString, out var image, ref data);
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
					MakeoverToDisk makeoverToDisk = JsonUtility.FromJson<MakeoverToDisk>(data);
					PanelDeEditarMakeover.SetValoresToAlteradores(alteradores: ObtenerAlteradoresDeConversant(), model: makeoverToDisk.makeover);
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
		}

		public void GestuarStopModelajeConversante()
		{
		}

		public void StartCustomMakeover()
		{
			try
			{
				PanelDeEditarMakeover panel = Singleton<PanelDeEditarMakeoverGetter>.instance.panel;
				panel.SetTarget(ObtenerModeloConversant());
				panel.CrearYDibujar();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public void LoadCustomMakeoverConversante()
		{
			try
			{
				LoadCustomMakeoverFileACharacter();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			PanelDeEditarMakeover panel = Singleton<PanelDeEditarMakeoverGetter>.instance.panel;
			panel.SetTarget(TargetChar.current as FemaleChar);
			panel.CrearYDibujar();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Show Editar Makeover Panel"
			};
		}
	}
}
