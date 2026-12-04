using Assets;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandExagerarTipoDeExpresion : SequencerCommand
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
						float parameterAsFloat3 = GetParameterAsFloat(3, 0f);
						Exagerar(componentInChildren, tipo, duracion, parameterAsFloat2, parameterAsFloat3);
					}
				}
			}
			finally
			{
				Stop();
			}
		}

		public static void Exagerar(ControlladorDeGestosFacialesEmocionales fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion tipo, float duracion, float weight, float minExpresionValue)
		{
			RegistroDeFuncionesDeGestos.Cara.Exagerar(fController, tipo, duracion, weight, minExpresionValue);
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
