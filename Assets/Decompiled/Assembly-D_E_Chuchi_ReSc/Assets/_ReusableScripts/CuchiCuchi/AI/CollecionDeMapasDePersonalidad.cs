using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Personalidades.Mapas;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public sealed class CollecionDeMapasDePersonalidad : Singleton<CollecionDeMapasDePersonalidad>
	{
		[Serializable]
		public class PersonalidadCompleta
		{
			public MapaDePersonalidad personalidad;

			public MapaDeEmociones emociones;

			public MapaDeDeseos deseos;
		}

		public PersonalidadCompleta @default;

		protected override void InitData(bool esEditorTime)
		{
			if (@default == null)
			{
				throw new ArgumentNullException("@default", "@default null reference.");
			}
			if (@default.personalidad == null)
			{
				throw new ArgumentNullException("@default.personalidad", "@default.personalidad null reference.");
			}
			if (@default.emociones == null)
			{
				throw new ArgumentNullException("@default.emociones", "@default.emociones null reference.");
			}
		}
	}
}
