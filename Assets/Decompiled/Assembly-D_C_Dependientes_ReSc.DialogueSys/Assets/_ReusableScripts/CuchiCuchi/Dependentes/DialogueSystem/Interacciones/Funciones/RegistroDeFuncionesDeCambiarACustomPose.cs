using System;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime.IK;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.CustomPoses;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.UI;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Interacciones.Funciones
{
	public class RegistroDeFuncionesDeCambiarACustomPose : CustomMonobehaviour
	{
		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("EsConsentidoCargarPoseCustom", this, GetType().GetMethod("EsConsentidoCargarPoseCustom"));
			Lua.RegisterFunction("PoseCargadaCustomSePuedeEjecutar", this, GetType().GetMethod("PoseCargadaCustomSePuedeEjecutar"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("EsConsentidoCargarPoseCustom");
			Lua.UnregisterFunction("PoseCargadaCustomSePuedeEjecutar");
		}

		private void LoadCustomPoseFileACustomInteraction()
		{
			string asString = DialogueLua.GetVariable("SELECTED_CUSTOM_POSE_NAME").AsString;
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
			SaveLoadPoses.Cargar(asString, out var image, ref data);
			try
			{
				if (data.Length == 0)
				{
					Singleton<MainCanvas>.instance.MostrartMsg("Custom Poses", "Invalid Pose File", 3f, waitInFront: true);
					return;
				}
				Character obj = TargetChar.instance?.character;
				if (obj == null)
				{
					throw new ArgumentNullException("currentChar", "currentChar null reference.");
				}
				InteraccionesBasicasDeFemale componentEnRoot = obj.GetComponentEnRoot<InteraccionesBasicasDeFemale>();
				if (componentEnRoot == null)
				{
					throw new ArgumentNullException("m_interacciones", "m_interacciones null reference.");
				}
				componentEnRoot.ObtenerNextCustom(out var nextCustom, out var _);
				SaveLoadCustomPoses.LoadSavedDataAutoDispose(obj, data, nextCustom.GetInteractionID(), null, delegate(GizmosDeSkeleton s)
				{
					s.GetComponentInParent<PoseQueExponePartesVestidas>()?.UpdateInitialPartsBeingExposed();
					s.GetComponentInParent<PrepararCustomPoseOnEditMode>()?.GetComponentsInChildren<LimbIKDeCustomPose>().ForEach(delegate(LimbIKDeCustomPose ik)
					{
						ik.FollowBones();
					});
				});
				DialogueLua.SetVariable("SELECTED_CUSTOM_POSE_CARGADA", true);
			}
			finally
			{
				UnityEngine.Object.Destroy(image);
			}
		}

		public bool EsConsentidoCargarPoseCustom(string id)
		{
			try
			{
				if (DialogueLua.GetVariable("SELECTED_POSE_ES_DETENER").AsBool)
				{
					DialogueLua.SetVariable("SELECTED_POSE_PUEDE_EJECUTARSE", true);
					return true;
				}
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				character.GetComponentInChildren<AnimController>();
				Personalidad componentInChildren = character.GetComponentInChildren<Personalidad>();
				InteraccionesBasicasDeFemale componentInChildren2 = character.GetComponentInChildren<InteraccionesBasicasDeFemale>();
				if (!DialogueLua.GetVariable("SELECTED_CUSTOM_POSE_CARGADA").AsBool)
				{
					LoadCustomPoseFileACustomInteraction();
				}
				componentInChildren2.ObtenerNextCustom(out var nextCustom, out var _);
				ConsentNecesario componentInChildren3 = character.GetComponentInChildren<ConsentNecesario>();
				float menosOffsetMod;
				ParteDelCuerpoHumano menorConsentida;
				float? masNoConsentidaOffsetMod;
				ParteDelCuerpoHumano? masNoConsentida;
				bool flag = RegistroDeFuncionesDeCambioDePose.EsConsentidoEjecutarPose(character, componentInChildren3, nextCustom.GetInteractionID(), modificarResultado: false, out menosOffsetMod, out menorConsentida, out masNoConsentidaOffsetMod, out masNoConsentida, componentInChildren, componentInChildren2);
				if (!flag)
				{
					DialogueLua.SetVariable("CURRENT_POSE_PARTE_MENOS_CONSENTIDA", menorConsentida.ToString());
					if (masNoConsentida.HasValue)
					{
						DialogueLua.SetVariable("CURRENT_POSE_PARTE_MAS_NO_CONSENTIDA", masNoConsentida.Value.ToString());
					}
					else
					{
						DialogueLua.SetVariable("CURRENT_POSE_PARTE_MAS_NO_CONSENTIDA", string.Empty);
					}
				}
				DialogueLua.SetVariable("SELECTED_POSE_PUEDE_EJECUTARSE", flag);
				return flag;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}

		public bool PoseCargadaCustomSePuedeEjecutar(string id)
		{
			try
			{
				if (DialogueLua.GetVariable("SELECTED_POSE_ES_DETENER").AsBool)
				{
					return true;
				}
				Guid id2 = Guid.Parse(id);
				Character character = Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
				character.GetComponentInChildren<AnimController>();
				character.GetComponentInChildren<Personalidad>();
				InteraccionesBasicasDeFemale componentInChildren = character.GetComponentInChildren<InteraccionesBasicasDeFemale>();
				if (!DialogueLua.GetVariable("SELECTED_CUSTOM_POSE_CARGADA").AsBool)
				{
					LoadCustomPoseFileACustomInteraction();
				}
				componentInChildren.ObtenerNextCustom(out var nextCustom, out var _);
				if (!componentInChildren.TryObtenerSiEsValida(nextCustom.GetInteractionID(), out Interaccion interaccion))
				{
					return false;
				}
				return interaccion.PuedeEjecutarse();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
				return false;
			}
		}
	}
}
