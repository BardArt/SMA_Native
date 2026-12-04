using Assets;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Checkers.Abstracts;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandPointAtObstacle : SequencerCommand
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
				FingerPointAtInteraction componentInChildren2 = componentInParent.GetComponentInChildren<FingerPointAtInteraction>();
				if (componentInChildren2 == null)
				{
					return;
				}
				InteraccionChecker[] array = (componentInParent.GetComponentInChildren<IInteraccionesDeCharacter>().ObtenerBase(DialogueLua.GetVariable("SELECTED_POSE_ID").AsInt)?.instancia).GetComponent<InteraccionCheckers>()?.checkersRoot?.GetComponentsInChildren<InteraccionChecker>(includeInactive: true);
				if (array == null || array.Length == 0)
				{
					return;
				}
				Transform obstacle = null;
				Vector3 zero = Vector3.zero;
				Vector3 worldPosition = Vector3.zero;
				bool flag = false;
				foreach (InteraccionChecker interaccionChecker in array)
				{
					flag = flag || interaccionChecker.DoCheck(componentInParent, out obstacle, out worldPosition);
				}
				if (flag)
				{
					zero = obstacle.InverseTransformPoint(worldPosition);
					float parameterAsFloat = GetParameterAsFloat(0, 1f);
					if (parameterAsFloat == 0f)
					{
						componentInChildren2.StopPointAt();
						componentInChildren.TryDejarDeMirar(obstacle);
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
					componentInChildren.Mirar(parameterAsFloat2, parameterAsFloat3, obstacle, evade, parameterAsBool, evadeEyes, parameterAsBool2, parameterAsFloat4, prioridad, duracion, priConfig, zero);
					componentInChildren2.StartPointAt(obstacle, zero, duracion, parameterAsFloat4, parameterAsFloat4);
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
