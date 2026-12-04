using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Tiempo;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.Globales
{
	public class SMAGameController : Singleton<SMAGameController>
	{
		[Serializable]
		public class ConjuntosDeRopaIniciales
		{
			public MapaConjuntoDeRopa minusOne;

			public MapaConjuntoDeRopa zero;

			public MapaConjuntoDeRopa one;

			public MapaConjuntoDeRopa two;

			public MapaConjuntoDeRopa three;
		}

		[SerializeField]
		private Texture2D m_defaultFemaleProtraitTexture;

		[SerializeField]
		private Texture2D m_defaultJobProtraitTexture;

		public ConjuntosDeRopaIniciales conjuntosDeRopaIniciales = new ConjuntosDeRopaIniciales();

		public Texture2D defaultFemaleProtraitTexture => m_defaultFemaleProtraitTexture;

		public Texture2D defaultJobProtraitTexture => m_defaultJobProtraitTexture;

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				if (conjuntosDeRopaIniciales.minusOne == null)
				{
					throw new ArgumentNullException("minusOne", "minusOne null reference.");
				}
				if (conjuntosDeRopaIniciales.zero == null)
				{
					throw new ArgumentNullException("zero", "zero null reference.");
				}
				if (conjuntosDeRopaIniciales.one == null)
				{
					throw new ArgumentNullException("one", "one null reference.");
				}
				if (conjuntosDeRopaIniciales.two == null)
				{
					throw new ArgumentNullException("two", "two null reference.");
				}
				if (conjuntosDeRopaIniciales.three == null)
				{
					throw new ArgumentNullException("three", "three null reference.");
				}
			}
		}

		public ScenaTiempoDelDia GetTiempoDelDia()
		{
			return GetTiempoDelDia(Singleton<TiempoDeJuego>.instance.now);
		}

		public static ScenaTiempoDelDia GetTiempoDelDia(DateTime data)
		{
			int hour = data.Hour;
			int num = hour;
			if (num >= 4 && num < 7)
			{
				return ScenaTiempoDelDia.EarlyMorning;
			}
			int num2 = num;
			if (num2 >= 7 && num2 < 11)
			{
				return ScenaTiempoDelDia.Morning;
			}
			int num3 = num;
			if (num3 >= 11 && num3 < 13)
			{
				return ScenaTiempoDelDia.Midday;
			}
			int num4 = num;
			if (num4 >= 13 && num4 < 17)
			{
				return ScenaTiempoDelDia.Afternoon;
			}
			int num5 = num;
			if (num5 >= 17 && num5 < 20)
			{
				return ScenaTiempoDelDia.Evening;
			}
			int num6 = num;
			if (num6 >= 20 && num6 < 0)
			{
				return ScenaTiempoDelDia.Night;
			}
			int num7 = num;
			if (num7 >= 0 && num7 < 4)
			{
				return ScenaTiempoDelDia.LateNight;
			}
			throw new ArgumentOutOfRangeException(hour.ToString());
		}
	}
}
