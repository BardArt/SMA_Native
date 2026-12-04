using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.ControlladoresDeColoDePrioridad;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandSorprenderCara : SequencerCommand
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
				ControladorDeGestosDeBoca componentInChildren2 = componentInParent.GetComponentInChildren<ControladorDeGestosDeBoca>();
				if (!(componentInChildren2 == null))
				{
					OjosExpresionController componentInChildren3 = componentInParent.GetComponentInChildren<OjosExpresionController>();
					if (!(componentInChildren3 == null))
					{
						float parameterAsFloat = GetParameterAsFloat(1, 1f);
						float parameterAsFloat2 = GetParameterAsFloat(0, 1f);
						float duracion = base.Sequencer.SubtitleEndTime * parameterAsFloat2;
						Gestuar(componentInChildren, componentInChildren2, componentInChildren3, parameterAsFloat, duracion, GetParameterAsFloat(2, 1f), GetParameterAsFloat(3, 1f));
					}
				}
			}
			finally
			{
				Stop();
			}
		}

		public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, ControladorDeGestosDeBoca jawController, OjosExpresionController ojosController, float weight, float duracion, float ojosW = 1f, float jawW = 1f)
		{
			RegistroDeFuncionesDeGestos.Cara.Sorprender.Gestuar(fController, jawController, ojosController, weight, duracion, ojosW, jawW);
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
