using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandSonrreir : SequencerCommand
	{
		public void Start()
		{
			try
			{
				FemaleChar componentInParent = base.Sequencer.Speaker.GetComponentInParent<FemaleChar>();
				if (componentInParent == null)
				{
					return;
				}
				ControlladorDeGestosFacialesEmocionales componentInChildren = componentInParent.GetComponentInChildren<ControlladorDeGestosFacialesEmocionales>();
				if (componentInChildren == null)
				{
					return;
				}
				ControladorDeGestosConCabeza componentInChildren2 = componentInParent.GetComponentInChildren<ControladorDeGestosConCabeza>();
				if (!(componentInChildren2 == null))
				{
					ControladorDeGestosConHombros componentInChildren3 = componentInParent.GetComponentInChildren<ControladorDeGestosConHombros>();
					if (!(componentInChildren3 == null))
					{
						float parameterAsFloat = GetParameterAsFloat(1, 1f);
						float parameterAsFloat2 = GetParameterAsFloat(2, 0f);
						float parameterAsFloat3 = GetParameterAsFloat(3, 0f);
						bool parameterAsBool = GetParameterAsBool(4);
						float parameterAsFloat4 = GetParameterAsFloat(0, 1f);
						float duracionFace = (parameterAsBool ? parameterAsFloat4 : (base.Sequencer.SubtitleEndTime * parameterAsFloat4));
						Gestuar(componentInChildren, componentInChildren2, componentInChildren3, parameterAsFloat, parameterAsFloat2, parameterAsFloat3, duracionFace);
					}
				}
			}
			finally
			{
				Stop();
			}
		}

		public static void Gestuar(Character female, float weightFace, float weightHead, float weightHombros, float duracionFace)
		{
			RegistroDeFuncionesDeGestos.Sonrreir.Gestuar(female, weightFace, weightHead, weightHombros, duracionFace);
		}

		public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, ControladorDeGestosConCabeza headController, ControladorDeGestosConHombros hombrosController, float weightFace, float weightHead, float weightHombros, float duracionFace)
		{
			RegistroDeFuncionesDeGestos.Sonrreir.Gestuar(fController, headController, hombrosController, weightFace, weightHead, weightHombros, duracionFace);
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
