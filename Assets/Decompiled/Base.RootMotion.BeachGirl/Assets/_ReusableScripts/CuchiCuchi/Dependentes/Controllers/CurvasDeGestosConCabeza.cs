using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	public class CurvasDeGestosConCabeza : Singleton<CurvasDeGestosConCabeza>
	{
		[Serializable]
		public class ConfigDeTipo
		{
			public TipoDeGestoDeCabeza tipo;

			public int loops = 1;

			public float duracionPorCiclo = 1f;

			[Range(0f, 1f)]
			public float middleToPause = 0.5f;

			public CurvaConfig x = new CurvaConfig();

			public CurvaConfig y = new CurvaConfig();

			public CurvaConfig z = new CurvaConfig();

			public bool EsValida()
			{
				if (loops <= 0 || duracionPorCiclo <= 0f)
				{
					Debug.LogError("Config De Gesto De tipo: " + tipo.ToString() + ", es incorrecta.");
					return false;
				}
				if (!x.EsValida())
				{
					Debug.LogError("Config De Gesto De tipo: " + tipo.ToString() + ", en curva: x, es incorrecta.");
					return false;
				}
				if (!y.EsValida())
				{
					Debug.LogError("Config De Gesto De tipo: " + tipo.ToString() + ", en curva: y, es incorrecta.");
					return false;
				}
				if (!z.EsValida())
				{
					Debug.LogError("Config De Gesto De tipo: " + tipo.ToString() + ", en curva: z, es incorrecta.");
					return false;
				}
				return true;
			}
		}

		[Serializable]
		public class CurvaConfig
		{
			public float amplitudEnGrados;

			public bool puedeInvertirse;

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

		private DiccionaryEnum<TipoDeGestoDeCabeza, ConfigDeTipo> m_data;

		protected override void InitData(bool esEditorTime)
		{
			m_data = new DiccionaryEnum<TipoDeGestoDeCabeza, ConfigDeTipo>((TipoDeGestoDeCabeza i) => (int)i);
			foreach (ConfigDeTipo dato in m_datos)
			{
				if (!m_data.ContainsKey(dato.tipo) && dato.EsValida())
				{
					m_data.Add(dato.tipo, dato);
				}
			}
		}

		public ConfigDeTipo ObtenerDatosDeTipo(TipoDeGestoDeCabeza tipo)
		{
			if (m_data.TryGetValue(tipo, out var value))
			{
				return value;
			}
			return null;
		}
	}
}
