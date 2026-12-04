using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas
{
	[CreateAssetMenu(fileName = "MapaSingletonDeModificacionDeGeneracionAleatoriaDeAparienciaFisicaFemale", menuName = "Objetos/Alteradores/Mapa Singleton De Modificacion De Generacion Aleatoria De Apariencia Fisica Female")]
	public class MapaSingletonDeModificacionDeGeneracionAleatoriaDeAparienciaFisicaFemale : MapaSingleton<MapaSingletonDeModificacionDeGeneracionAleatoriaDeAparienciaFisicaFemale>
	{
		[Serializable]
		public class ModificadorPower
		{
			[Serializable]
			public struct Especifico
			{
				[Range(0f, 1f)]
				[Tooltip("valores por debajo de este valor NO se modificaran")]
				public float inicial;

				public float inPower;

				public float modificador;
			}

			[SerializeField]
			[StringSelector(typeof(DiccionarioDeNombresDeAlteradoresFemeninos), "nombres", "Alterador")]
			private string shape;

			[Range(0f, 1f)]
			[Tooltip("valores por debajo de este valor NO se modificaran")]
			[SerializeField]
			private float inicial;

			[SerializeField]
			private float inPower = 1f;

			[SerializeField]
			private float modificador = 1f;

			public string alterador => shape;

			public bool TryObtenerParaIndex(int ModificadorIndex, out Especifico modEspecifico)
			{
				modEspecifico = new Especifico
				{
					inicial = inicial,
					inPower = inPower,
					modificador = modificador
				};
				return true;
			}
		}

		[Serializable]
		public class ModificadorPowerEspecifico
		{
			[Serializable]
			public struct Especifico
			{
				[Tooltip("los ModificadoresDeAlterador tiene varios mods internos, este valor indica un index especifico")]
				public int index;

				[Range(0f, 1f)]
				[Tooltip("valores por debajo de este valor NO se modificaran")]
				public float inicial;

				public float inPower;
			}

			[SerializeField]
			[StringSelector(typeof(DiccionarioDeNombresDeAlteradoresFemeninos), "nombres", "Alterador")]
			private string shape;

			[SerializeField]
			private Especifico[] m_especificos;

			public string alterador => shape;

			public bool TryObtenerParaIndex(int ModificadorIndex, out Especifico modEspecifico)
			{
				Especifico? especifico = ObtenerParaIndex(ModificadorIndex);
				modEspecifico = especifico.GetValueOrDefault();
				return especifico.HasValue;
			}

			private Especifico? ObtenerParaIndex(int ModificadorIndex)
			{
				if (m_especificos == null || m_especificos.Length == 0)
				{
					return null;
				}
				Especifico? result = null;
				for (int i = 0; i < m_especificos.Length; i++)
				{
					Especifico value = m_especificos[i];
					if (value.index == ModificadorIndex)
					{
						result = value;
						break;
					}
				}
				return result;
			}
		}

		[Serializable]
		public class ModificadorPowerMidle
		{
			[Serializable]
			public struct Especifico
			{
				[Range(0f, 1f)]
				[Tooltip("valor al q el modificador va a tender a 'correrce'")]
				public float middle;

				public float outInPower;
			}

			[SerializeField]
			[StringSelector(typeof(DiccionarioDeNombresDeAlteradoresFemeninos), "nombres", "Alterador")]
			private string shape;

			[Range(0f, 1f)]
			[Tooltip("valores iguales a este valor NO se modificaran")]
			[SerializeField]
			private float middle;

			[SerializeField]
			private float outInPower = 1f;

			public string alterador => shape;

			public bool TryObtenerParaIndex(int ModificadorIndex, out Especifico modEspecifico)
			{
				modEspecifico = new Especifico
				{
					middle = middle,
					outInPower = outInPower
				};
				return true;
			}
		}

		[Serializable]
		public class ModificadorPowerMidleEspecifico
		{
			[Serializable]
			public struct Especifico
			{
				[Tooltip("los ModificadoresDeAlterador tiene varios mods internos, este valor indica un index especifico")]
				public int index;

				[Range(0f, 1f)]
				[Tooltip("valor al q el modificador va a tender a 'correrce'")]
				public float middle;

				public float outInPower;
			}

			[SerializeField]
			[StringSelector(typeof(DiccionarioDeNombresDeAlteradoresFemeninos), "nombres", "Alterador")]
			private string shape;

			[SerializeField]
			private Especifico[] m_especificos;

			public string alterador => shape;

			public bool TryObtenerParaIndex(int ModificadorIndex, out Especifico modEspecifico)
			{
				Especifico? especifico = ObtenerParaIndex(ModificadorIndex);
				modEspecifico = especifico.GetValueOrDefault();
				return especifico.HasValue;
			}

			private Especifico? ObtenerParaIndex(int ModificadorIndex)
			{
				Especifico? result = null;
				for (int i = 0; i < m_especificos.Length; i++)
				{
					Especifico value = m_especificos[i];
					if (value.index == ModificadorIndex)
					{
						result = value;
						break;
					}
				}
				return result;
			}
		}

		[Serializable]
		public class Modificador
		{
			[Serializable]
			public struct Par
			{
				[Range(0f, 1f)]
				public float modificador;

				[Range(1f, 15f)]
				public float power;
			}

			public bool activo;

			[Obsolete]
			[HideInInspector]
			[Range(0f, 1f)]
			public float[] mod = new float[0];

			public Par[] modV3;
		}

		public bool activado = true;

		[Tooltip("uno para aplicar toda la modificacion, zero para no aplicar modificaciones")]
		[Range(0f, 1f)]
		public float modificadorGeneral = 1f;

		[Header("Modificadores De cantidad por grupo y max valor")]
		public Modificador bocaGeneral = new Modificador();

		public Modificador bocaLabiosGeneral = new Modificador();

		public Modificador bocaLabiosInferior = new Modificador();

		public Modificador bocaLabiosSuperior = new Modificador();

		public Modificador bocaLabiosRanura = new Modificador();

		public Modificador cabelloForma = new Modificador();

		public Modificador caraGeneral = new Modificador();

		public Modificador caraEdad = new Modificador();

		public Modificador cejasForma = new Modificador();

		public Modificador cheeksGeneral = new Modificador();

		public Modificador mejillasGeneral = new Modificador();

		public Modificador jawGeneral = new Modificador();

		public Modificador chinGeneral = new Modificador();

		public Modificador narizGeneral = new Modificador();

		public Modificador narizSuperior = new Modificador();

		public Modificador narizMedio = new Modificador();

		public Modificador narizInferior = new Modificador();

		public Modificador narizPunta = new Modificador();

		public Modificador narizFosas = new Modificador();

		public Modificador narizPulpa = new Modificador();

		public Modificador ojosForma = new Modificador();

		public Modificador ojosParpadosGeneral = new Modificador();

		public Modificador ojosParpadosSuperior = new Modificador();

		public Modificador ojosParpadosInferior = new Modificador();

		[NonSerialized]
		[Header("Modificadores especificos de InPow con inicial")]
		[Obsolete("", true)]
		public List<ModificadorPower> modeficadoresInPow = new List<ModificadorPower>();

		[NonSerialized]
		[Obsolete("", true)]
		public List<ModificadorPowerEspecifico> modeficadoresInPowEspecificos = new List<ModificadorPowerEspecifico>();

		[NonSerialized]
		[Header("Modificadores especificos de InOutPow con inicial")]
		[Obsolete("", true)]
		public List<ModificadorPowerMidle> modeficadoresOutInPow = new List<ModificadorPowerMidle>();

		[NonSerialized]
		[Obsolete("", true)]
		public List<ModificadorPowerMidleEspecifico> modeficadoresOutInPowEspecificos = new List<ModificadorPowerMidleEspecifico>();

		protected override void OnJuegoLanzado()
		{
		}
	}
}
