using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandSorprender : SequencerCommand
	{
		public void Start()
		{
			try
			{
				FemaleChar componentInParent = base.Sequencer.Speaker.GetComponentInParent<FemaleChar>();
				if (!(componentInParent == null))
				{
					float parameterAsFloat = GetParameterAsFloat(1, 1f);
					float parameterAsFloat2 = GetParameterAsFloat(2, 0f);
					float parameterAsFloat3 = GetParameterAsFloat(3, 0f);
					float parameterAsFloat4 = GetParameterAsFloat(4, 0f);
					bool parameterAsBool = GetParameterAsBool(5);
					float parameterAsFloat5 = GetParameterAsFloat(0, 1f);
					float duracion = (parameterAsBool ? parameterAsFloat5 : (base.Sequencer.SubtitleEndTime * parameterAsFloat5));
					Gestuar(componentInParent, parameterAsFloat, parameterAsFloat2, parameterAsFloat3, parameterAsFloat4, duracion);
				}
			}
			finally
			{
				Stop();
			}
		}

		public static void Gestuar(Character female, float weightFace, float weightHead, float weightHombros, float weightBoca, float duracion)
		{
			RegistroDeFuncionesDeGestos.Sorprender.Gestuar(female, weightFace, weightHead, weightHombros, weightBoca, duracion);
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
