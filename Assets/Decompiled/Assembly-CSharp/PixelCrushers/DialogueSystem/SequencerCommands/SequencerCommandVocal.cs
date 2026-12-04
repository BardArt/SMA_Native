using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Discursos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandVocal : SequencerCommand
	{
		public void Start()
		{
			try
			{
				ControladorDeLipSync componentEnRoot = base.Sequencer.Speaker.GetComponentEnRoot<ControladorDeLipSync>();
				if (componentEnRoot == null)
				{
					Debug.LogError("no se encontro ControladorDeLipSync en " + base.Sequencer.Speaker.name, this);
				}
				else
				{
					componentEnRoot.PronunciarForzar(Singleton<DialogueSystemCurrentLine>.instance.formatedTextAndModfied);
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
