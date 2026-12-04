using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.Respiracion
{
	public class RespiracionesConfigs : Singleton<RespiracionesConfigs>
	{
		public enum Tipo
		{
			normal
		}

		[Serializable]
		public class ConfigsDeTipoDeRespiracion
		{
			private class VelDistinct : IEqualityComparer<VelocidadConfigPar>
			{
				private static VelDistinct m_ins;

				public static VelDistinct comparer
				{
					get
					{
						if (m_ins == null)
						{
							m_ins = new VelDistinct();
						}
						return m_ins;
					}
				}

				public bool Equals(VelocidadConfigPar x, VelocidadConfigPar y)
				{
					return x.velocidad == y.velocidad;
				}

				public int GetHashCode(VelocidadConfigPar obj)
				{
					return obj.velocidad.GetHashCode();
				}
			}

			public Tipo tipo;

			[CoolArrayItem]
			public List<VelocidadConfigPar> configs = new List<VelocidadConfigPar>();

			[SerializeField]
			[ReadOnlyUI]
			private float m_minVel;

			[SerializeField]
			[ReadOnlyUI]
			private float m_maxVel;

			public void Init()
			{
				configs.Distinct(VelDistinct.comparer);
				configs.Sort((VelocidadConfigPar x, VelocidadConfigPar y) => x.velocidad.CompareTo(y.velocidad));
				m_minVel = configs.First().velocidad;
				m_maxVel = configs.Last().velocidad;
			}

			public void LerpConfig(RespiracionConfigMap target, float velTarget)
			{
				if (velTarget <= m_minVel)
				{
					target.Copy(configs.First().config);
					return;
				}
				if (velTarget >= m_maxVel)
				{
					target.Copy(configs.Last().config);
					return;
				}
				VelocidadConfigPar velocidadConfigPar = null;
				VelocidadConfigPar velocidadConfigPar2 = null;
				for (int i = 0; i < configs.Count; i++)
				{
					VelocidadConfigPar velocidadConfigPar3 = configs[i];
					if (!(velocidadConfigPar3.velocidad <= velTarget))
					{
						break;
					}
					velocidadConfigPar = velocidadConfigPar3;
				}
				for (int num = configs.Count - 1; num >= 0; num--)
				{
					VelocidadConfigPar velocidadConfigPar4 = configs[num];
					if (!(velocidadConfigPar4.velocidad >= velTarget))
					{
						break;
					}
					velocidadConfigPar2 = velocidadConfigPar4;
				}
				if (velocidadConfigPar == null || velocidadConfigPar2 == null)
				{
					throw new InvalidOperationException();
				}
				if (velocidadConfigPar == velocidadConfigPar2)
				{
					target.Copy(velocidadConfigPar.config);
					return;
				}
				float t = Mathf.InverseLerp(velocidadConfigPar.velocidad, velocidadConfigPar2.velocidad, velTarget);
				target.Lerp(velocidadConfigPar.config, velocidadConfigPar2.config, t);
			}
		}

		[Serializable]
		public class VelocidadConfigPar
		{
			public float velocidad;

			public RespiracionConfigMap config;
		}

		private class ConfigDistinct : IEqualityComparer<ConfigsDeTipoDeRespiracion>
		{
			private static ConfigDistinct m_ins;

			public static ConfigDistinct comparer
			{
				get
				{
					if (m_ins == null)
					{
						m_ins = new ConfigDistinct();
					}
					return m_ins;
				}
			}

			public bool Equals(ConfigsDeTipoDeRespiracion x, ConfigsDeTipoDeRespiracion y)
			{
				return x.tipo == y.tipo;
			}

			public int GetHashCode(ConfigsDeTipoDeRespiracion obj)
			{
				return obj.tipo.GetHashCode();
			}
		}

		[CoolArrayItem]
		[SerializeField]
		private List<ConfigsDeTipoDeRespiracion> m_configDeTipos = new List<ConfigsDeTipoDeRespiracion>();

		private DiccionaryEnum<Tipo, ConfigsDeTipoDeRespiracion> m_ConfigsDeTipo = new DiccionaryEnum<Tipo, ConfigsDeTipoDeRespiracion>((Tipo x) => (int)x);

		public void LoadConfig(Tipo tipo, RespiracionConfigMap target, float velocidad)
		{
			if (!m_ConfigsDeTipo.TryGetValue(tipo, out var value))
			{
				value = m_ConfigsDeTipo[Tipo.normal];
			}
			value.LerpConfig(target, velocidad);
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				m_configDeTipos.Distinct(ConfigDistinct.comparer);
			}
			for (int i = 0; i < m_configDeTipos.Count; i++)
			{
				m_ConfigsDeTipo.Add(m_configDeTipos[i].tipo, m_configDeTipos[i]);
				m_configDeTipos[i].Init();
			}
		}
	}
}
