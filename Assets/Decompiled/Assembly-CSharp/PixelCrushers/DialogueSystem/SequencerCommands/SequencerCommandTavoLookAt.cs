using Assets;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandTavoLookAt : SequencerCommand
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
				Transform cameraAtadaTransform = componentInParent2.cameraAtadaTransform;
				if (cameraAtadaTransform == null)
				{
					cameraAtadaTransform = componentInParent2.bones.eyeL.transform;
				}
				if (cameraAtadaTransform == null)
				{
					cameraAtadaTransform = componentInParent2.bones.head.transform;
				}
				if (!(cameraAtadaTransform == null))
				{
					float parameterAsFloat = GetParameterAsFloat(0, 1f);
					if (parameterAsFloat == 0f)
					{
						componentInChildren.TryDejarDeMirar(cameraAtadaTransform);
						return;
					}
					float duracion = base.Sequencer.SubtitleEndTime * parameterAsFloat;
					string parameter = GetParameter(1, "0");
					string parameter2 = GetParameter(2, "0");
					float parameterAsFloat2 = GetParameterAsFloat(3, 1f);
					float parameterAsFloat3 = GetParameterAsFloat(4, 1f);
					LookAtControllerV2.LookAtType evade = parameter.ToEnum(LookAtControllerV2.LookAtType.fijamente);
					LookAtControllerV2.LookAtType evadeEyes = parameter2.ToEnum(LookAtControllerV2.LookAtType.fijamente);
					bool parameterAsBool = GetParameterAsBool(5, defaultValue: true);
					bool parameterAsBool2 = GetParameterAsBool(6, defaultValue: true);
					float parameterAsFloat4 = GetParameterAsFloat(7, 0.75f);
					int prioridad = 100;
					ControllerPrioridadConfig priConfig = ControllerPrioridadConfig.prioridad;
					componentInChildren.Mirar(parameterAsFloat2, parameterAsFloat3, cameraAtadaTransform, evade, parameterAsBool, evadeEyes, parameterAsBool2, parameterAsFloat4, prioridad, duracion, priConfig);
				}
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
