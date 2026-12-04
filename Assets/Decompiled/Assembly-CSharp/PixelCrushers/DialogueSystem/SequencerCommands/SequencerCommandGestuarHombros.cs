using Assets;
using Assets.Base.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandGestuarHombros : SequencerCommand
	{
		public void Start()
		{
			try
			{
				FemaleChar componentInParent = base.Sequencer.Speaker.GetComponentInParent<FemaleChar>();
				if (!(componentInParent == null))
				{
					ControladorDeGestosConHombros componentInChildren = componentInParent.GetComponentInChildren<ControladorDeGestosConHombros>();
					if (!(componentInChildren == null))
					{
						TipoDeGestoDeHombro tipo = GetParameter(0, "0").ToEnum(TipoDeGestoDeHombro.roll);
						float parameterAsFloat = GetParameterAsFloat(1, 1f);
						float parameterAsFloat2 = GetParameterAsFloat(2, 1f);
						Gestuar(componentInChildren, tipo, parameterAsFloat, parameterAsFloat2);
					}
				}
			}
			finally
			{
				Stop();
			}
		}

		public static void Gestuar(ControladorDeGestosConHombros fController, TipoDeGestoDeHombro tipo, float duracion, float amplitudMod, bool duracionEsMod = true)
		{
			RegistroDeFuncionesDeGestos.Hombros.Gestuar(fController, tipo, duracion, amplitudMod, duracionEsMod);
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
