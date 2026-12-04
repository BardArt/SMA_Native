using Assets._ReusableScripts.CuchiCuchi.Characters.PhysicsAndBonesScripts.Nalgas.Abstracts;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.PhysicsAndBonesScripts.Nalgas
{
	public class NalgaAperturaR : NalgaApertura
	{
		protected override Transform InitGetNalgaControl(ICharacterRoot character)
		{
			return MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.GluteControl_R, character.bodyAnimator);
		}

		protected override Transform InitGetNalgaScaler(ICharacterRoot character)
		{
			return MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(MapaSingleton<MapaSingletonDeFemaleBones>.instance.SCALERGlute_R, character.bodyAnimator);
		}
	}
}
