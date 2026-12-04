using Assets;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandTavoLookAtV2 : SequencerCommand
	{
		private static LookAtControllerV2.LookAtType evade;

		private static LookAtControllerV2.LookAtType evadeEyes;

		public void Start()
		{
			try
			{
				Character componentInParent = base.Sequencer.Speaker.GetComponentInParent<Character>();
				AnimatorCharacter componentInParent2 = base.Sequencer.Listener.GetComponentInParent<AnimatorCharacter>();
				if (GetParameterAsBool(0, defaultValue: true))
				{
					componentInParent = base.Sequencer.Speaker.GetComponentInParent<Character>();
					componentInParent2 = base.Sequencer.Listener.GetComponentInParent<AnimatorCharacter>();
				}
				else
				{
					componentInParent = base.Sequencer.Listener.GetComponentInParent<Character>();
					componentInParent2 = base.Sequencer.Speaker.GetComponentInParent<AnimatorCharacter>();
				}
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
				if (cameraAtadaTransform == null)
				{
					return;
				}
				float parameterAsFloat = GetParameterAsFloat(1, 1f);
				if (parameterAsFloat == 0f)
				{
					componentInChildren.TryDejarDeMirar(cameraAtadaTransform);
					return;
				}
				float duracion = ((!(base.Sequencer.SubtitleEndTime < 1f)) ? (base.Sequencer.SubtitleEndTime * parameterAsFloat) : parameterAsFloat);
				string parameter = GetParameter(2, "0");
				string parameter2 = GetParameter(3, "0");
				float parameterAsFloat2 = GetParameterAsFloat(4, 1f);
				float parameterAsFloat3 = GetParameterAsFloat(5, 1f);
				switch (parameter)
				{
				case "random":
					evade = (LookAtControllerV2.LookAtType)typeof(LookAtControllerV2.LookAtType).GetEnumRandom();
					break;
				case "randomE":
					evade = (LookAtControllerV2.LookAtType)typeof(LookAtControllerV2.LookAtType).GetEnumRandomIgnoranzoPrimero();
					break;
				default:
					evade = parameter.ToEnum(LookAtControllerV2.LookAtType.fijamente);
					break;
				case "last":
					break;
				}
				switch (parameter2)
				{
				case "random":
					evadeEyes = (LookAtControllerV2.LookAtType)typeof(LookAtControllerV2.LookAtType).GetEnumRandom();
					break;
				case "randomE":
					evadeEyes = (LookAtControllerV2.LookAtType)typeof(LookAtControllerV2.LookAtType).GetEnumRandomIgnoranzoPrimero();
					break;
				default:
					evadeEyes = parameter2.ToEnum(LookAtControllerV2.LookAtType.fijamente);
					break;
				case "last":
					break;
				}
				bool parameterAsBool = GetParameterAsBool(6, defaultValue: true);
				bool parameterAsBool2 = GetParameterAsBool(7, defaultValue: true);
				float parameterAsFloat4 = GetParameterAsFloat(8, 0.75f);
				bool parameterAsBool3 = GetParameterAsBool(9, defaultValue: true);
				float parameterAsFloat5 = GetParameterAsFloat(10, 3f);
				int prioridad = int.MaxValue;
				ControllerPrioridadConfig priConfig = ControllerPrioridadConfig.prioridad;
				componentInChildren.Mirar(parameterAsFloat2, parameterAsFloat3, cameraAtadaTransform, evade, parameterAsBool, evadeEyes, parameterAsBool2, parameterAsFloat4, prioridad, duracion, priConfig, default(Vector3), parameterAsBool3, parameterAsFloat5);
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
