using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	public class CurvasDeGestosConHombros : Singleton<CurvasDeGestosConHombros>
	{
		[Serializable]
		public class ConfigDeTipo
		{
			public TipoDeGestoDeHombro tipo;

			public int loops = 1;

			public float duracionPorCiclo = 1f;

			[Range(0f, 1f)]
			public float middleToPause = 0.5f;

			public CurvaParConfig x = new CurvaParConfig();

			public CurvaParConfig y = new CurvaParConfig();

			public CurvaParConfig z = new CurvaParConfig();

			public bool EsValida()
			{
				if (loops <= 0 || duracionPorCiclo <= 0f)
				{
					Debug.LogError("Config De Gesto De tipo: " + tipo.ToString() + ", es incorrecta.");
					return false;
				}
				if (!x.EsValida())
				{
					Debug.LogError("Config De Gesto De tipo: " + tipo.ToString() + ", en curvas: x, es incorrecta.");
					return false;
				}
				if (!y.EsValida())
				{
					Debug.LogError("Config De Gesto De tipo: " + tipo.ToString() + ", en curvas: y, es incorrecta.");
					return false;
				}
				if (!z.EsValida())
				{
					Debug.LogError("Config De Gesto De tipo: " + tipo.ToString() + ", en curvas: z, es incorrecta.");
					return false;
				}
				return true;
			}
		}

		[Serializable]
		public class CurvaParConfig
		{
			public bool puedeInvertirseLados;

			public bool puedeInvertirseAmplitud;

			public CurvaConfig r = new CurvaConfig();

			public CurvaConfig l = new CurvaConfig();

			public bool EsValida()
			{
				if (!r.EsValida())
				{
					return l.EsValida();
				}
				return true;
			}
		}

		[Serializable]
		public class CurvaConfig
		{
			public float amplitudEnGrados;

			public bool mirror;

			public AnimationCurve curva;

			public bool EsValida()
			{
				if (curva == null)
				{
					return false;
				}
				if (curva.length == 0)
				{
					return true;
				}
				if (curva.length == 1)
				{
					return false;
				}
				float v = curva.Duracion();
				if (!ExtendedMonoBehaviour.AlmostEqual(1f, v))
				{
					return false;
				}
				float v2 = curva.MaxAmplitudAbs();
				if (!ExtendedMonoBehaviour.AlmostEqual(1f, v2))
				{
					return false;
				}
				return amplitudEnGrados > 0f;
			}
		}

		[CoolArrayItem(removable = false)]
		[SerializeField]
		private List<ConfigDeTipo> m_datos = new List<ConfigDeTipo>();

		private DiccionaryEnum<TipoDeGestoDeHombro, ConfigDeTipo> m_data;

		protected override void InitData(bool esEditorTime)
		{
			m_data = new DiccionaryEnum<TipoDeGestoDeHombro, ConfigDeTipo>((TipoDeGestoDeHombro i) => (int)i);
			foreach (ConfigDeTipo dato in m_datos)
			{
				if (!m_data.ContainsKey(dato.tipo) && dato.EsValida())
				{
					m_data.Add(dato.tipo, dato);
				}
			}
		}

		public ConfigDeTipo ObtenerDatosDeTipo(TipoDeGestoDeHombro tipo)
		{
			if (m_data.TryGetValue(tipo, out var value))
			{
				return value;
			}
			return null;
		}
	}
}
