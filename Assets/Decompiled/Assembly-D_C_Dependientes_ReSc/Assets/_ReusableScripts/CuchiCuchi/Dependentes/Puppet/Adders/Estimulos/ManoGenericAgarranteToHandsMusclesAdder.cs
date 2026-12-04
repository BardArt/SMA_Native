using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using RootMotion.Dynamics;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Adders.Estimulos
{
	public class ManoGenericAgarranteToHandsMusclesAdder : ToMusclePuppetAdder<GenericAgarranteObjeto>
	{
		protected override bool AddToMuscleChecker(Muscle muscle)
		{
			if (base.AddToMuscleChecker(muscle))
			{
				return muscle.grupo == Muscle.GroupCompleto.Hand;
			}
			return false;
		}
	}
}
