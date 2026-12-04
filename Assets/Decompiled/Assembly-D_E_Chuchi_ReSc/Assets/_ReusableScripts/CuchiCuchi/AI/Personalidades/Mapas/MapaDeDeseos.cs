using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Personalidades.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeDeseos", menuName = "Objetos/AI/MapaDeDeseos")]
	public class MapaDeDeseos : AplicableScriptable, ICloneable
	{
		[Serializable]
		public class SensibilidadesPorTiposDeInteraccion
		{
			public float visuales = 1f;

			public float verbales = 1.25f;

			public float tactiles = 1.5f;

			public float exposicion = 1.75f;

			public float coitales = 2f;
		}

		[Serializable]
		public class ValoresMaximosPorDefecto : ValoresFloat
		{
			public ValoresMaximosPorDefecto()
			{
				entrepierna = 10f;
				trasero = 10f;
				senos = 10f;
				labios = 10f;
			}
		}

		[Serializable]
		public class ValoresPorDefecto : ValoresFloat
		{
			public ValoresPorDefecto()
			{
				entrepierna = 0f;
				trasero = 0f;
				senos = 0f;
				labios = 0f;
			}
		}

		[Serializable]
		public class AumentosMod : ValoresFloat
		{
			public AumentosMod()
			{
				entrepierna = 1f;
				trasero = 1f;
				senos = 1f;
				labios = 1f;
			}
		}

		[Serializable]
		public class ValoresFloat : Valores<float>
		{
			public void ClampAll(float min, float max)
			{
				entrepierna = Mathf.Clamp(entrepierna, min, max);
				trasero = Mathf.Clamp(trasero, min, max);
				senos = Mathf.Clamp(senos, min, max);
				labios = Mathf.Clamp(labios, min, max);
			}
		}

		[Serializable]
		public class Valores<T>
		{
			public T entrepierna;

			public T trasero;

			public T senos;

			public T labios;
		}

		public ValoresPorDefecto valoresIniciales = new ValoresPorDefecto();

		public AumentosMod initialAumentoMods = new AumentosMod();

		public SensibilidadesPorTiposDeInteraccion initialSensibilidades = new SensibilidadesPorTiposDeInteraccion();

		public ValoresMaximosPorDefecto maximosIniciales = new ValoresMaximosPorDefecto();

		public object Clone()
		{
			return this.Clonar(clonarUnityObjects: true, clonarValores: false);
		}
	}
}
