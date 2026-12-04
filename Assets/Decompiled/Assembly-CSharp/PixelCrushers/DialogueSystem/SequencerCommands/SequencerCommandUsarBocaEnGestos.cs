using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandUsarBocaEnGestos : SequencerCommand
	{
		public void Start()
		{
			try
			{
				FemaleChar componentInParent = base.Sequencer.Speaker.GetComponentInParent<FemaleChar>();
				if (!(componentInParent == null))
				{
					ControlladorDeGestosFacialesEmocionales componentInChildren = componentInParent.GetComponentInChildren<ControlladorDeGestosFacialesEmocionales>();
					if (!(componentInChildren == null))
					{
						float parameterAsFloat = GetParameterAsFloat(1, 1f);
						float parameterAsFloat2 = GetParameterAsFloat(0, 1f);
						float duracion = base.Sequencer.SubtitleEndTime * parameterAsFloat2;
						UsarBoca(componentInChildren, parameterAsFloat, duracion);
					}
				}
			}
			finally
			{
				Stop();
			}
		}

		public static void UsarBoca(ControlladorDeGestosFacialesEmocionales fController, float minWeight, float duracion)
		{
			RegistroDeFuncionesDeGestos.Cara.UsarBoca(fController, minWeight, duracion);
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
