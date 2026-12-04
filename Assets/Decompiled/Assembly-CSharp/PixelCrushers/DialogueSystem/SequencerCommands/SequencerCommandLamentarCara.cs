using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandLamentarCara : SequencerCommand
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
						Gestuar(componentInChildren, parameterAsFloat, duracion);
					}
				}
			}
			finally
			{
				Stop();
			}
		}

		public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, float weight, float duracion)
		{
			RegistroDeFuncionesDeGestos.Cara.Lamentar.Gestuar(fController, weight, duracion);
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
