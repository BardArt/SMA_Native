using Assets;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandSuprimirTipoDeExpresion : SequencerCommand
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
						ControlladorDeGestosFacialesEmocionales.TipoDeExpresion tipo = GetParameter(0, "0").ToEnum(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia);
						float parameterAsFloat = GetParameterAsFloat(1, 1f);
						float duracion = base.Sequencer.SubtitleEndTime * parameterAsFloat;
						float parameterAsFloat2 = GetParameterAsFloat(2, 1f);
						Suprimir(componentInChildren, tipo, duracion, parameterAsFloat2);
					}
				}
			}
			finally
			{
				Stop();
			}
		}

		public static void Suprimir(ControlladorDeGestosFacialesEmocionales fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion tipo, float duracion, float weight)
		{
			RegistroDeFuncionesDeGestos.Cara.Suprimir(fController, tipo, duracion, weight);
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
