using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;

namespace Assets._ReusableScripts.Succion.Sonidos
{
	public sealed class CollecionDeSonidosDeLiberacionDeSuccionDeBoca : Singleton<CollecionDeSonidosDeLiberacionDeSuccionDeBoca>
	{
		public SonidosDeLiberacionDeSuccionDeBoca liberacion;

		public SonidosDeLiberacionDeSuccionDeBoca liberacionConPiston;

		public SonidosDeLiberacionDeSuccionDeBoca liberacionSinPiston;

		protected override void InitData(bool esEditorTime)
		{
			if (liberacion == null)
			{
				throw new ArgumentNullException("liberacion", "liberacion null reference.");
			}
			if (liberacionConPiston == null)
			{
				throw new ArgumentNullException("liberacionConPiston", "liberacionConPiston null reference.");
			}
			if (liberacionSinPiston == null)
			{
				throw new ArgumentNullException("liberacionSinPiston", "liberacionSinPiston null reference.");
			}
		}
	}
}
