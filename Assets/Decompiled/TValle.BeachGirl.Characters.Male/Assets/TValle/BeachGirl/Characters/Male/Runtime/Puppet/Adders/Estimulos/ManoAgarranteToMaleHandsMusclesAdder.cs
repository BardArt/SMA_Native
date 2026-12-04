using System.Collections.Generic;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using RootMotion.Dynamics;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Puppet.Adders.Estimulos
{
	public class ManoAgarranteToMaleHandsMusclesAdder : ToMusclePuppetAdder<ManoAgarranteDeMaleChar>
	{
		protected override void OnAdded(PuppetMaster puppet, List<ManoAgarranteDeMaleChar> added)
		{
			base.OnAdded(puppet, added);
			puppet.gameObject.AddComponent<ManosAgarrantesDeMaleChar>().Init(added);
		}

		protected override bool AddToMuscleChecker(Muscle muscle)
		{
			if (base.AddToMuscleChecker(muscle))
			{
				return muscle.grupo == Muscle.GroupCompleto.Hand;
			}
			return false;
		}

		protected override void OnAddedToMuscle(Muscle muscle, ManoAgarranteDeMaleChar addded)
		{
			base.OnAddedToMuscle(muscle, addded);
			addded.SetSide(muscle.side switch
			{
				Muscle.MuscleSide.L => Side.L, 
				Muscle.MuscleSide.R => Side.R, 
				_ => Side.none, 
			});
		}
	}
}
