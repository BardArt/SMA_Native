using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;

namespace Assets._ReusableScripts.Succion.Sonidos
{
	public class CollecionDeSonidosDeLiberacionDePresionDeGarganta : Singleton<CollecionDeSonidosDeLiberacionDePresionDeGarganta>
	{
		public SonidosDeLiberacionDeExplosionDeGarganta liberacion;

		protected override void InitData(bool esEditorTime)
		{
			if (liberacion == null)
			{
				throw new ArgumentNullException("liberacion", "liberacion null reference.");
			}
		}
	}
}
