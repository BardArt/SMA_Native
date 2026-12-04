using System;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandOcultarPiezasCubriendo : SequencerCommand
	{
		public void Start()
		{
			try
			{
				bool parameterAsBool = GetParameterAsBool(2, defaultValue: true);
				ConjuntoDeRopaLoader conjuntoDeRopaLoader = ((!parameterAsBool) ? base.Sequencer.Listener.GetComponentEnRoot<ConjuntoDeRopaLoader>(includeInactive: true) : base.Sequencer.Speaker.GetComponentEnRoot<ConjuntoDeRopaLoader>(includeInactive: true));
				if (conjuntoDeRopaLoader == null)
				{
					Debug.LogError("ConjuntoDeRopaLoader no existe en objeto.", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				string[] array = GetParameter(0, string.Empty).Replace(" ", "").Split('|');
				RopaCubre ropaCubre = RopaCubre.None;
				for (int i = 0; i < array.Length; i++)
				{
					if (Enum.TryParse<RopaCubre>(array[i], out var result))
					{
						ropaCubre |= result;
					}
				}
				bool parameterAsBool2 = GetParameterAsBool(1);
				conjuntoDeRopaLoader.OcultarPiezasCubriendo(ropaCubre, parameterAsBool2);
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
