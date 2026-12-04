using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Prioridades
{
	public class PrioridadesDePartesDelCuerpoHumano_Privacidad : CustomMonobehaviour, IParteDelCuerpoHumanoPrioridadesContexto
	{
		public const float normalizacion = 0.666f;

		private Personalidad m_Personalidad;

		private ForcedUpdateId m_prioridadesVisualesUpdateID;

		private ForcedUpdateId m_prioridadesTactilesUpdateID;

		private ForcedUpdateId m_prioridadesCoitalesUpdateID;

		private Dictionary<int, float> m_prioridadesVisuales = new Dictionary<int, float>();

		private Dictionary<int, float> m_prioridadesTactiles = new Dictionary<int, float>();

		private Dictionary<int, float> m_prioridadesCoitales = new Dictionary<int, float>();

		private List<ParteDelCuerpoHumano> m_todasLasPartes = new List<ParteDelCuerpoHumano>();

		private Func<ParteDelCuerpoHumano, float> m_prioridadCoitalGetter;

		public Sexo para { get; set; }

		public PrioridadDeParteDelCuerpoHumanoContexto contexto => PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			Character componentEnRoot = this.GetComponentEnRoot<Character>();
			componentEnRoot.loadedAI += InitPrioridades;
			para = componentEnRoot.sexo;
		}

		private void InitPrioridades(Character obj)
		{
			m_prioridadCoitalGetter = GetPrioridadCoital;
			IReadOnlyList<int> enumValoresInt = typeof(ParteDelCuerpoHumano).GetEnumValoresInt();
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				m_prioridadesVisuales.Add(enumValoresInt[i], float.MinValue);
				m_prioridadesTactiles.Add(enumValoresInt[i], float.MinValue);
				m_todasLasPartes.Add((ParteDelCuerpoHumano)enumValoresInt[i]);
			}
			m_prioridadesCoitales.Add(32, float.MinValue);
			m_prioridadesCoitales.Add(31, float.MinValue);
			m_prioridadesCoitales.Add(9, float.MinValue);
			UpdatePrioridades();
		}

		private float GetPrioridadCoital(ParteDelCuerpoHumano parte)
		{
			return parte switch
			{
				ParteDelCuerpoHumano.vag => m_prioridadesCoitales[32], 
				ParteDelCuerpoHumano.ano => m_prioridadesCoitales[31], 
				ParteDelCuerpoHumano.bocaInterno => m_prioridadesCoitales[9], 
				_ => m_prioridadesVisuales[(int)parte] * 0.1f, 
			};
		}

		private void CheckUpdatePrioridadesVisuales()
		{
			if (!m_prioridadesVisualesUpdateID.IsCurrent())
			{
				m_prioridadesVisualesUpdateID = ForcedUpdateId.current;
				UpdatePrioridadesVisuales();
			}
		}

		private void CheckUpdatePrioridadesTactiles()
		{
			if (!m_prioridadesTactilesUpdateID.IsCurrent())
			{
				m_prioridadesTactilesUpdateID = ForcedUpdateId.current;
				UpdatePrioridadesTactiles();
			}
		}

		private void CheckUpdatePrioridadesCoitales()
		{
			if (!m_prioridadesCoitalesUpdateID.IsCurrent())
			{
				m_prioridadesCoitalesUpdateID = ForcedUpdateId.current;
				UpdatePrioridadesCoitales();
			}
		}

		public void UpdatePrioridades()
		{
			UpdatePrioridadesVisuales();
			UpdatePrioridadesTactiles();
			UpdatePrioridadesCoitales();
		}

		private void UpdatePrioridadesVisuales()
		{
			IReadOnlyList<int> enumValoresInt = typeof(ParteDelCuerpoHumano).GetEnumValoresInt();
			MapaDeEmociones emociones = m_Personalidad.currentPersonalidad.emociones;
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				int num = enumValoresInt[i];
				m_prioridadesVisuales[num] = ConsentNecesario.NecesarioVisualBaseRecibida((ParteDelCuerpoHumano)num, emociones) * 0.666f;
			}
		}

		private void UpdatePrioridadesTactiles()
		{
			IReadOnlyList<int> enumValoresInt = typeof(ParteDelCuerpoHumano).GetEnumValoresInt();
			MapaDeEmociones emociones = m_Personalidad.currentPersonalidad.emociones;
			for (int i = 0; i < enumValoresInt.Count; i++)
			{
				int num = enumValoresInt[i];
				m_prioridadesTactiles[num] = ConsentNecesario.NecesarioTactilBaseRecibida((ParteDelCuerpoHumano)num, emociones) * 0.666f;
			}
		}

		private void UpdatePrioridadesCoitales()
		{
			CheckUpdatePrioridadesVisuales();
			MapaDeEmociones emociones = m_Personalidad.currentPersonalidad.emociones;
			m_prioridadesCoitales[32] = ConsentNecesario.NecesarioCoitalBaseRecibida(ParteDelCuerpoHumano.vag, emociones) * 0.666f;
			m_prioridadesCoitales[31] = ConsentNecesario.NecesarioCoitalBaseRecibida(ParteDelCuerpoHumano.ano, emociones) * 0.666f;
			m_prioridadesCoitales[9] = ConsentNecesario.NecesarioCoitalBaseRecibida(ParteDelCuerpoHumano.bocaInterno, emociones) * 0.666f;
		}

		public float PrioridadVisual(ParteDelCuerpoHumano parte)
		{
			return m_prioridadesVisuales[(int)parte];
		}

		public float PrioridadTactil(ParteDelCuerpoHumano parte)
		{
			return m_prioridadesTactiles[(int)parte];
		}

		public float PrioridadCoital(ParteDelCuerpoHumano parte)
		{
			return GetPrioridadCoital(parte);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadVisual(IReadOnlyList<ParteDelCuerpoHumano> list)
		{
			CheckUpdatePrioridadesVisuales();
			if (list == null || list.Count == 0)
			{
				list = m_todasLasPartes;
			}
			return PrioridadesDePartesDelCuerpoHumano.ObtenerLaDeMayorPrioridad(list, m_prioridadesVisuales);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadVisual(IReadOnlyList<ParteDelCuerpoHumano> list)
		{
			CheckUpdatePrioridadesVisuales();
			if (list == null || list.Count == 0)
			{
				list = m_todasLasPartes;
			}
			return PrioridadesDePartesDelCuerpoHumano.ObtenerLaDeMenorPrioridad(list, m_prioridadesVisuales);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadTactil(IReadOnlyList<ParteDelCuerpoHumano> list)
		{
			CheckUpdatePrioridadesTactiles();
			if (list == null || list.Count == 0)
			{
				list = m_todasLasPartes;
			}
			return PrioridadesDePartesDelCuerpoHumano.ObtenerLaDeMayorPrioridad(list, m_prioridadesTactiles);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadTactil(IReadOnlyList<ParteDelCuerpoHumano> list)
		{
			CheckUpdatePrioridadesTactiles();
			if (list == null || list.Count == 0)
			{
				list = m_todasLasPartes;
			}
			return PrioridadesDePartesDelCuerpoHumano.ObtenerLaDeMenorPrioridad(list, m_prioridadesTactiles);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMayorPrioridadCoital(IReadOnlyList<ParteDelCuerpoHumano> list)
		{
			CheckUpdatePrioridadesCoitales();
			if (list == null || list.Count == 0)
			{
				list = m_todasLasPartes;
			}
			return PrioridadesDePartesDelCuerpoHumano.ObtenerLaDeMayorPrioridad(list, m_prioridadCoitalGetter);
		}

		public ParteDelCuerpoHumano ObtenerLaDeMenorPrioridadCoital(IReadOnlyList<ParteDelCuerpoHumano> list)
		{
			CheckUpdatePrioridadesCoitales();
			if (list == null || list.Count == 0)
			{
				list = m_todasLasPartes;
			}
			return PrioridadesDePartesDelCuerpoHumano.ObtenerLaDeMenorPrioridad(list, m_prioridadCoitalGetter);
		}
	}
}
