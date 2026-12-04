using Assets.Base.BeachGirl.Mapas.Runtime;
using Assets.Base.Bones.Runtime.V2.ConstraintsV2.Users;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Constraints.Penes
{
	public class PeneMaleConstraintsAdder : StandaloneConstraintsAdder
	{
		public ChildOfGuiaUser baseDePene;

		protected override void OnInit()
		{
			PenisBoneMap penisBoneMap = Singleton<MapasDeHuesos>.instance.mapas.penisBoneMap;
			MapaSingletonDeMaleGuiasBody instance = MapaSingleton<MapaSingletonDeMaleGuiasBody>.instance;
			ICharacter componentEnRoot = this.GetComponentEnRoot<ICharacter>();
			string penisRoot = penisBoneMap.penisRoot;
			Transform transform = componentEnRoot.transform.FindDeepChild(penisRoot);
			if (transform == null)
			{
				transform = componentEnRoot.transform.FindDeepChildEndsWith(penisRoot);
			}
			Transform target = componentEnRoot.transform.FindDeepChild(instance.penisPoint);
			Create(ref baseDePene, penisRoot);
			baseDePene.SetReferences(transform, target);
		}
	}
}
