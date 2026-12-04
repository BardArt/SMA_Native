using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandExagerarGestos : SequencerCommand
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
						float parameterAsFloat = GetParameterAsFloat(0, 1f);
						float duracion = base.Sequencer.SubtitleEndTime * parameterAsFloat;
						Exagerar(componentInChildren, duracion);
					}
				}
			}
			finally
			{
				Stop();
			}
		}

		public static void Exagerar(ControlladorDeGestosFacialesEmocionales fController, float duracion)
		{
			RegistroDeFuncionesDeGestos.Cara.Exagerar(fController, duracion);
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
