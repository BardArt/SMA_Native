using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors
{
	public sealed class FemaleHeadChainEffectorTValle : HeadChainEffectorTValle
	{
		[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
		public string cuello1Name;

		[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
		public string cuello2Name;

		[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
		public string headName;

		[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
		[Tooltip("el spine mas alto")]
		public string rootBone;

		protected override void AwakeUnityEvent()
		{
			Animator bodyAnimator = GetComponentInParent<ICharacter>().bodyAnimator;
			cuello1.bone = bodyAnimator.transform.FindDeepChild(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(cuello1Name), cuello1Name);
			cuello2.bone = bodyAnimator.transform.FindDeepChild(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(cuello2Name), cuello2Name);
			head.bone = bodyAnimator.transform.FindDeepChild(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(headName), headName);
			cuello2.rootBone = (cuello1.rootBone = (head.rootBone = bodyAnimator.transform.FindDeepChild(MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerNombreDeHueso(rootBone), rootBone)));
			base.AwakeUnityEvent();
		}
	}
}
