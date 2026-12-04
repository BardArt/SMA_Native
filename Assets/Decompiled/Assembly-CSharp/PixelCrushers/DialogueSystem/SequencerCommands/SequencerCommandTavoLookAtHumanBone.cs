using System;
using Assets;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandTavoLookAtHumanBone : SequencerCommand
	{
		public void Start()
		{
			try
			{
				FemaleChar componentInParent = base.Sequencer.Speaker.GetComponentInParent<FemaleChar>();
				AnimatorCharacter componentInParent2 = base.Sequencer.Listener.GetComponentInParent<AnimatorCharacter>();
				if (componentInParent == null || componentInParent2 == null)
				{
					return;
				}
				LookAtControllerV2 componentInChildren = componentInParent.GetComponentInChildren<LookAtControllerV2>();
				if (componentInChildren == null)
				{
					return;
				}
				GetParameterAsBool(1);
				if (!Enum.TryParse<HumanBodyBones>(GetParameter(0, "LeftEye"), out var result))
				{
					Debug.LogError("No se pudo convertir " + GetParameter(0, "") + " a humanbone", this);
					return;
				}
				Transform boneTransform = componentInParent2.bodyAnimator.GetBoneTransform(result);
				if (boneTransform == null)
				{
					Debug.LogError("No se pudo encontrar bone: " + result, componentInParent2.bodyAnimator);
					return;
				}
				float parameterAsFloat = GetParameterAsFloat(2, 1f);
				if (parameterAsFloat == 0f)
				{
					componentInChildren.TryDejarDeMirar(boneTransform);
					return;
				}
				float duracion = base.Sequencer.SubtitleEndTime * parameterAsFloat;
				string parameter = GetParameter(3, "0");
				string parameter2 = GetParameter(4, "0");
				float parameterAsFloat2 = GetParameterAsFloat(5, 1f);
				float parameterAsFloat3 = GetParameterAsFloat(6, 1f);
				LookAtControllerV2.LookAtType evade = parameter.ToEnum(LookAtControllerV2.LookAtType.fijamente);
				LookAtControllerV2.LookAtType evadeEyes = parameter2.ToEnum(LookAtControllerV2.LookAtType.fijamente);
				bool parameterAsBool = GetParameterAsBool(7, defaultValue: true);
				bool parameterAsBool2 = GetParameterAsBool(8, defaultValue: true);
				float parameterAsFloat4 = GetParameterAsFloat(9, 0.5f);
				int prioridad = 100;
				ControllerPrioridadConfig priConfig = ControllerPrioridadConfig.prioridad;
				componentInChildren.Mirar(parameterAsFloat2, parameterAsFloat3, boneTransform, evade, parameterAsBool, evadeEyes, parameterAsBool2, parameterAsFloat4, prioridad, duracion, priConfig);
			}
			finally
			{
				Stop();
			}
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
