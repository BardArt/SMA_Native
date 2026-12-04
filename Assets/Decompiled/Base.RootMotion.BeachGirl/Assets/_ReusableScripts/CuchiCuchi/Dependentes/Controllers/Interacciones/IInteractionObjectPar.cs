using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using RootMotion.FinalIK;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public interface IInteractionObjectPar
	{
		bool activado { get; }

		InteractionObjectV2Base interactionObject { get; }

		FullBodyBipedEffector effector { get; }

		bool fijaPorAnimacion { get; }

		bool puedeTrasladarse { get; }

		bool puedeApoyarse { get; }

		bool puedeApoyarseExtencion { get; }
	}
}
