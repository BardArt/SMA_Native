using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandPelvisTo : SequencerCommand
	{
		public void Start()
		{
			try
			{
				bool parameterAsBool = GetParameterAsBool(3, defaultValue: true);
				PelvisMovementController pelvisMovementController = ((!parameterAsBool) ? base.Sequencer.Listener.GetComponentEnRoot<PelvisMovementController>(includeInactive: true) : base.Sequencer.Speaker.GetComponentEnRoot<PelvisMovementController>(includeInactive: true));
				if (pelvisMovementController == null)
				{
					Debug.LogError("PelvisMovementController no existe en objeto.", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				if (pelvisMovementController == null)
				{
					Debug.LogWarning("no EXISTE pelvis en " + base.Sequencer.Listener.name);
					return;
				}
				float parameterAsFloat = GetParameterAsFloat(0, 0f);
				float parameterAsFloat2 = GetParameterAsFloat(1, 0f);
				float parameterAsFloat3 = GetParameterAsFloat(2, 0f);
				pelvisMovementController.ControlForze(new Vector3(parameterAsFloat, parameterAsFloat2, parameterAsFloat3));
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
