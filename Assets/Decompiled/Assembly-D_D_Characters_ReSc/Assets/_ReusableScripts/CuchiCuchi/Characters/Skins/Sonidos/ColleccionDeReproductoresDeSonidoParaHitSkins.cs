using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Skins.Estimulos.Sonidos;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Skins.Sonidos
{
	public class ColleccionDeReproductoresDeSonidoParaHitSkins : Singleton<ColleccionDeReproductoresDeSonidoParaHitSkins>
	{
		public RerpoductorConstanteOnSkinTouch skinCaricia;

		public RerpoductorUnaVezOnSkinTouch skinPadPlana;

		public RerpoductorBlendingUnaVezOnManyHitSkinsTouch skinPadConcava;

		public RerpoductorUnaVezOnSkinTouch skinHitPlana;

		public RerpoductorConstanteOnSkinTouch emulatedHitSkinCaricia;

		protected override void InitData(bool esEditorTime)
		{
			if (skinCaricia == null)
			{
				throw new ArgumentNullException("skinCaricia", "skinCaricia null reference.");
			}
			if (skinPadPlana == null)
			{
				throw new ArgumentNullException("skinPadPlana", "skinPadPlana null reference.");
			}
			if (skinPadConcava == null)
			{
				throw new ArgumentNullException("skinPadConcava", "skinPadConcava null reference.");
			}
			if (skinHitPlana == null)
			{
				throw new ArgumentNullException("skinHitPlana", "skinHitPlana null reference.");
			}
			if (emulatedHitSkinCaricia == null)
			{
				throw new ArgumentNullException("emulatedHitSkinCaricia", "emulatedHitSkinCaricia null reference.");
			}
		}
	}
}
