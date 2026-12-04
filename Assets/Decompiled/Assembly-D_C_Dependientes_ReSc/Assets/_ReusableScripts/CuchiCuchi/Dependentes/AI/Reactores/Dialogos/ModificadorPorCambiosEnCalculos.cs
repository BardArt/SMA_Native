using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos
{
	[Serializable]
	[Obsolete("", true)]
	public class ModificadorPorCambiosEnCalculos
	{
		[Obsolete("", true)]
		protected class Estado
		{
			public ReaccionHumana? m_lastReaccion;

			public ParteDelCuerpoHumano? m_lastParte;

			public ParteQuePuedeEstimular? m_lastEstimulante;

			public TipoDeEstimulo? m_lastTipoEstimulo;

			public DireccionDeEstimulo? m_lastDireccionEstimulo;

			public TipoDeCalculoDeEstimulo? m_lastTipoDeCalculoDeEstimulo;

			public float Calcule(Estado other, MonoBehaviour contexto, bool isdebugLog, ICalculoDeEstimulo calculo, Personalidad personalidad)
			{
				float num = 1f;
				if (other.m_lastReaccion != m_lastReaccion)
				{
					if (isdebugLog)
					{
						Debug.Log("REDUCCION DE COOLDONW POR REACCION DIFERENTE", contexto);
						Debug.Log("current: " + m_lastReaccion.GetValueOrDefault().ToString() + ", last: " + other.m_lastReaccion.GetValueOrDefault(), contexto);
					}
					num *= 0.2f;
					if (m_lastReaccion.HasValue)
					{
						switch (m_lastReaccion.Value)
						{
						case ReaccionHumana.dolor:
							num *= 0.8f;
							break;
						case ReaccionHumana.rabia:
							num *= 0.5f;
							break;
						}
					}
				}
				if (other.m_lastTipoDeCalculoDeEstimulo != m_lastTipoDeCalculoDeEstimulo)
				{
					if (isdebugLog)
					{
						Debug.Log("REDUCCION DE COOLDONW POR TipoDeCalculoDeEstimulo DIFERENTE", contexto);
						Debug.Log("current: " + m_lastTipoDeCalculoDeEstimulo.GetValueOrDefault().ToString() + ", last: " + other.m_lastTipoDeCalculoDeEstimulo.GetValueOrDefault(), contexto);
					}
					num *= 0.666f;
					if (m_lastTipoDeCalculoDeEstimulo.HasValue)
					{
						switch (m_lastTipoDeCalculoDeEstimulo.Value)
						{
						case TipoDeCalculoDeEstimulo.sesionEnCurso:
							num *= 0.7f;
							break;
						case TipoDeCalculoDeEstimulo.sesionComienza:
							num *= 0.5f;
							break;
						case TipoDeCalculoDeEstimulo.sesionTermina:
							num *= 0.3f;
							break;
						}
					}
				}
				if (m_lastReaccion.HasValue && !m_lastReaccion.Value.EsPositiva())
				{
					if (isdebugLog)
					{
						Debug.Log("REDUCCION DE COOLDONW POR REACCION NEGATIVA", contexto);
						Debug.Log("current: " + m_lastReaccion.GetValueOrDefault(), contexto);
					}
					num *= 0.8f;
				}
				if (other.m_lastParte != m_lastParte)
				{
					if (m_lastParte.HasValue && personalidad.EsPrivada(m_lastParte.Value, m_lastTipoEstimulo.HasValue ? m_lastTipoEstimulo.Value : TipoDeEstimulo.visual))
					{
						num *= 0.666f;
					}
					if (isdebugLog)
					{
						Debug.Log("REDUCCION DE COOLDONW POR PARTE ESTIMULADA DIFERENTE", contexto);
						Debug.Log("current: " + m_lastParte.GetValueOrDefault().ToString() + ", last: " + other.m_lastParte.GetValueOrDefault(), contexto);
					}
					num *= 0.666f;
				}
				if (other.m_lastEstimulante != m_lastEstimulante)
				{
					if (m_lastEstimulante.HasValue && m_lastEstimulante.Value.EsPrivada())
					{
						num *= 0.666f;
					}
					if (isdebugLog)
					{
						Debug.Log("REDUCCION DE COOLDONW POR PARTE ESTIMULANTE DIFERENTE", contexto);
						Debug.Log("current: " + m_lastEstimulante.GetValueOrDefault().ToString() + ", last: " + other.m_lastEstimulante.GetValueOrDefault(), contexto);
					}
					num *= 0.666f;
				}
				if (other.m_lastTipoEstimulo != m_lastTipoEstimulo)
				{
					if (isdebugLog)
					{
						Debug.Log("REDUCCION DE COOLDONW POR TIPO DE ESTIMULO DIFERENTE", contexto);
						Debug.Log("current: " + m_lastTipoEstimulo.GetValueOrDefault().ToString() + ", last: " + other.m_lastTipoEstimulo.GetValueOrDefault(), contexto);
					}
					num *= 0.333f;
				}
				if (other.m_lastDireccionEstimulo != m_lastDireccionEstimulo)
				{
					if (isdebugLog)
					{
						Debug.Log("REDUCCION DE COOLDONW POR DIRECCION DE ESTIMULO DIFERENTE", contexto);
						Debug.Log("current: " + m_lastDireccionEstimulo.GetValueOrDefault().ToString() + ", last: " + other.m_lastDireccionEstimulo.GetValueOrDefault(), contexto);
					}
					num *= 0.333f;
				}
				return num;
			}
		}

		[Range(0f, 1f)]
		public float efectividadDeModDeCooldownPorCambioDeEstado = 1f;

		private Estado m_lastEstado = new Estado();

		private Estado m_coolDownEstado = new Estado();

		public float CoolDownModificadorParaCalculo(ICalculoDeEstimulo calculo, MonoBehaviour contexto, Personalidad personalidad, bool debugLog)
		{
			float num = 1f;
			return UpdateNextCoolDown(calculo, contexto, personalidad, debugLog) * num;
		}

		public void OnBarked(ICalculoDeEstimulo calculo)
		{
			SetEstado(m_lastEstado, calculo);
		}

		protected virtual float UpdateNextCoolDown(ICalculoDeEstimulo calculo, MonoBehaviour contexto, Personalidad personalidad, bool debugLog)
		{
			SetEstado(m_coolDownEstado, calculo);
			float b = m_coolDownEstado.Calcule(m_lastEstado, contexto, debugLog, calculo, personalidad);
			return Mathf.Lerp(1f, b, efectividadDeModDeCooldownPorCambioDeEstado);
		}

		private static void SetEstado(Estado estado, ICalculoDeEstimulo calculo)
		{
			estado.m_lastTipoDeCalculoDeEstimulo = calculo?.tipo;
			if (calculo.emocion == null)
			{
				estado.m_lastReaccion = null;
			}
			else
			{
				estado.m_lastReaccion = calculo.emocion.reaccion;
			}
			ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante = calculo as ICalculoDeInteracionEstimulante;
			if (calculoDeInteracionEstimulante == null)
			{
				estado.m_lastParte = null;
				estado.m_lastTipoEstimulo = null;
				estado.m_lastDireccionEstimulo = null;
			}
			else
			{
				InteracionEstimulanteBasica estimuloBasico = calculoDeInteracionEstimulante.estimuloBasico;
				estado.m_lastParte = estimuloBasico.partePrincipalEstimulada;
				estado.m_lastTipoEstimulo = estimuloBasico.tipoDeEstimulo;
				estado.m_lastDireccionEstimulo = estimuloBasico.tipo;
			}
			ICalculoDeEstimuloDeParteEstimulante calculoDeEstimuloDeParteEstimulante = calculo as ICalculoDeEstimuloDeParteEstimulante;
			if (calculoDeInteracionEstimulante == null)
			{
				estado.m_lastEstimulante = null;
			}
			else
			{
				estado.m_lastEstimulante = calculoDeEstimuloDeParteEstimulante.estimulanteParte;
			}
		}
	}
	[Serializable]
	public abstract class ModificadorPorCambiosEnCalculos<T> where T : struct
	{
		public bool activado = true;

		private Func<T, T, bool> m_comparer;

		public float onEqualsMod = 1f;

		public float onChangedModV3 = 1.2599f;

		[NonSerialized]
		private bool m_firstTime;

		[SerializeField]
		[ReadOnlyUI]
		private T m_last;

		[SerializeField]
		[ReadOnlyUI]
		private T m_checking;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentMod;

		public float currentMod
		{
			get
			{
				if (!activado)
				{
					return 1f;
				}
				return m_currentMod;
			}
		}

		public ModificadorPorCambiosEnCalculos(Func<T, T, bool> comparer)
		{
			if (comparer == null)
			{
				throw new ArgumentNullException("comparer", "comparer null reference.");
			}
			m_comparer = comparer;
		}

		public void Init(CustomMonobehaviour owner)
		{
			m_firstTime = true;
			if (owner == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			owner.onDisabled += Owner_onDisabled;
		}

		private void Owner_onDisabled(object obj)
		{
			m_firstTime = true;
		}

		public void OnCheckingCalculo(T current)
		{
			m_checking = current;
			m_currentMod = ((m_firstTime || m_comparer(m_last, m_checking)) ? onEqualsMod : onChangedModV3);
			if (m_currentMod == 0f)
			{
				m_currentMod = 1E-05f;
			}
		}

		public void OnBarked()
		{
			m_last = m_checking;
			m_firstTime = false;
		}
	}
}
