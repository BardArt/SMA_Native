using System;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Sonidos.Blends.Modificadores;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Sonido.Modificadores
{
	public class ModificadorDeBlendWeightPorProximidadLocalABone : ModificadorDeBlendWeightPorProximidadLocal
	{
		[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
		public string boneName;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (string.IsNullOrWhiteSpace(boneName))
			{
				throw new ArgumentNullException("boneName", "boneName null reference.");
			}
			m_target = MapaSingleton<MapaSingletonDeFemaleBones>.instance.ObtenerHueso(boneName, this.GetComponentEnRoot<Character>().bodyAnimator);
		}
	}
}
