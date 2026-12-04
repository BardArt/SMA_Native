using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandAchiquitarOjos : SequencerCommand
	{
		public void Start()
		{
			try
			{
				FemaleChar componentInParent = base.Sequencer.Speaker.GetComponentInParent<FemaleChar>();
				if (!(componentInParent == null))
				{
					OjosExpresionController componentInChildren = componentInParent.GetComponentInChildren<OjosExpresionController>();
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

		public static void Gestuar(OjosExpresionController ojosController, float weight, float duracion)
		{
			RegistroDeFuncionesDeGestos.Ojos.Gestuar(ojosController, OjosExpresionController.Tipo.achiquitar, weight, duracion);
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
