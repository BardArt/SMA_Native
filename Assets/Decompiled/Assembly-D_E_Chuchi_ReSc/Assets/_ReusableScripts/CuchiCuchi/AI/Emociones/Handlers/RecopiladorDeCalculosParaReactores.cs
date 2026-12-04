using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers
{
	public class RecopiladorDeCalculosParaReactores : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class IgnoracionesDeEmocion : Ignoraciones
		{
			public ReaccionHumana emocion;

			public bool maxValue;

			public override bool EstaIgnorando(ICalculoDeEstimulo calculo)
			{
				if (calculo.emocion.reaccion != emocion)
				{
					return false;
				}
				if (calculo.causoMaxValue != maxValue)
				{
					return false;
				}
				return true;
			}
		}

		[Serializable]
		public abstract class Ignoraciones
		{
			public bool enabled;

			public abstract bool EstaIgnorando(ICalculoDeEstimulo calculo);
		}

		public bool reaccionarParaReactiores = true;

		public bool puedeIgnorarCalculosParaRegistradores;

		public bool puedeIgnorarCalculosParaReactores;

		[SerializeField]
		private List<UnityEngine.Object> m_calculadoresDebug = new List<UnityEngine.Object>();

		[SerializeField]
		private List<UnityEngine.Object> m_calculadoresFrameDebug = new List<UnityEngine.Object>();

		[SerializeReference]
		private List<Ignoraciones> m_ignoradores = new List<Ignoraciones>();

		private List<ICalculadorDeEstimuloConCalculos> m_calculadores = new List<ICalculadorDeEstimuloConCalculos>();

		private List<Emocion> m_EmocionesDeCalculadores = new List<Emocion>();

		private Dictionary<Emocion, List<ICalculadorDeEstimuloConCalculos>> m_calculadoresPorEmocion = new Dictionary<Emocion, List<ICalculadorDeEstimuloConCalculos>>();

		private List<IReactor> m_reactores = new List<IReactor>();

		private List<IReactorRegistrador> m_registradores = new List<IReactorRegistrador>();

		private List<IParaReactor> m_paraReactores = new List<IParaReactor>();

		private List<ICalculoDeEstimulo> m_TEMP_TODOS = new List<ICalculoDeEstimulo>();

		private List<ICalculoDeEstimulo> m_TEMP_SOLO_GENERADO = new List<ICalculoDeEstimulo>();

		private List<ICalculoDeEstimulo> m_tempEmo = new List<ICalculoDeEstimulo>();

		private HashSet<int> m_tempAddedTipoDeEstimulo = new HashSet<int>();

		private Comparison<ICalculoDeEstimulo> comparison2;

		private EmocionesFemeninas m_emos;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			comparison2 = Comparacion2;
			m_emos = this.GetComponentEnRoot<EmocionesFemeninas>();
			if (m_emos == null)
			{
				throw new ArgumentNullException("m_emos", "m_emos null reference.");
			}
		}

		public static int Comparacion2(ICalculoDeEstimulo x, ICalculoDeEstimulo y)
		{
			double prioridad = y.prioridad;
			double prioridad2 = y.producidoPor.prioridad;
			double num = prioridad * prioridad2;
			double num2 = prioridad2;
			double value = num;
			if (x != y)
			{
				double prioridad3 = x.prioridad;
				num2 = x.producidoPor.prioridad;
				value = prioridad3 * num2;
			}
			return num.CompareTo(value);
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			ActualizarCalculadores();
			ActualizarReactores();
			m_emos.updatedEmociones += RecopiladorDeCalculosParaReactores_updatedEmociones;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_emos.updatedEmociones -= RecopiladorDeCalculosParaReactores_updatedEmociones;
		}

		public void Ignorar(Ignoraciones ignoracion)
		{
			m_ignoradores.Add(ignoracion);
		}

		public void ActualizarCalculadores()
		{
			m_calculadores.Clear();
			m_calculadoresPorEmocion.Clear();
			m_EmocionesDeCalculadores.Clear();
			GetComponentsInChildren(m_calculadores);
			for (int i = 0; i < m_calculadores.Count; i++)
			{
				ICalculadorDeEstimuloConCalculos calculadorDeEstimuloConCalculos = m_calculadores[i];
				if (!calculadorDeEstimuloConCalculos.isAwaken)
				{
					calculadorDeEstimuloConCalculos.ManualAwake();
				}
				if (!m_calculadoresPorEmocion.TryGetValue(calculadorDeEstimuloConCalculos.emo, out var value))
				{
					value = new List<ICalculadorDeEstimuloConCalculos>();
					m_calculadoresPorEmocion.Add(calculadorDeEstimuloConCalculos.emo, value);
					m_EmocionesDeCalculadores.Add(calculadorDeEstimuloConCalculos.emo);
				}
				value.Add(calculadorDeEstimuloConCalculos);
			}
			if (Application.isEditor)
			{
				m_calculadoresDebug = m_calculadores.Cast<UnityEngine.Object>().ToList();
				m_calculadoresFrameDebug = m_calculadores.Where((ICalculadorDeEstimuloConCalculos cal) => cal.tipo == TipoDeCalculadorDeEstimulo.frame).Cast<UnityEngine.Object>().ToList();
			}
		}

		public void ActualizarReactores()
		{
			m_reactores.Clear();
			m_registradores.Clear();
			m_paraReactores.Clear();
			Character componentInParent = GetComponentInParent<Character>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("Character", "Character null reference.");
			}
			componentInParent.GetComponentsInChildren(m_reactores);
			componentInParent.GetComponentsInChildren(m_registradores);
			componentInParent.GetComponentsInChildren(m_paraReactores);
		}

		private void RecopiladorDeCalculosParaReactores_updatedEmociones(EmocionesFemeninas obj)
		{
			try
			{
				for (int i = 0; i < m_EmocionesDeCalculadores.Count; i++)
				{
					Emocion emocion = m_EmocionesDeCalculadores[i];
					List<ICalculadorDeEstimuloConCalculos> list = m_calculadoresPorEmocion[emocion];
					try
					{
						for (int j = 0; j < list.Count; j++)
						{
							ICalculadorDeEstimuloConCalculos calculadorDeEstimuloConCalculos = list[j];
							if (!calculadorDeEstimuloConCalculos.isActiveAndEnabled)
							{
								continue;
							}
							for (int k = 0; k < calculadorDeEstimuloConCalculos.cantidadDeCalculosEnFrame; k++)
							{
								ICalculoDeEstimulo calculoEnFrameBase = calculadorDeEstimuloConCalculos.GetCalculoEnFrameBase(k);
								if (calculoEnFrameBase != null && calculoEnFrameBase.producidoPor != null && !(calculoEnFrameBase.prioridad <= 0.0))
								{
									m_TEMP_TODOS.Add(calculoEnFrameBase);
								}
							}
							for (int l = 0; l < calculadorDeEstimuloConCalculos.cantidadDeCalculoConEstimulosEnFrameMasFuerteAMasDebil; l++)
							{
								ICalculoDeEstimulo calculoConEstimulosEnFrameMasFuerteAMasDebilBase = calculadorDeEstimuloConCalculos.GetCalculoConEstimulosEnFrameMasFuerteAMasDebilBase(l);
								if (calculoConEstimulosEnFrameMasFuerteAMasDebilBase != null && calculoConEstimulosEnFrameMasFuerteAMasDebilBase.producidoPor != null && !(calculoConEstimulosEnFrameMasFuerteAMasDebilBase.prioridad <= 0.0))
								{
									m_TEMP_SOLO_GENERADO.Add(calculoConEstimulosEnFrameMasFuerteAMasDebilBase);
									if (emocion.currentFrameIsValueAtMax)
									{
										m_tempEmo.Add(calculoConEstimulosEnFrameMasFuerteAMasDebilBase);
									}
								}
							}
						}
						if (!emocion.currentFrameIsValueAtMax || m_tempEmo.Count <= 0)
						{
							continue;
						}
						m_tempEmo.Sort(comparison2);
						for (int m = 0; m < m_tempEmo.Count; m++)
						{
							ICalculoDeEstimulo calculoDeEstimulo = m_tempEmo[m];
							if (calculoDeEstimulo.tipo != TipoDeCalculoDeEstimulo.None && m_tempAddedTipoDeEstimulo.Add((int)calculoDeEstimulo.tipo))
							{
								calculoDeEstimulo.causoMaxValue = true;
							}
						}
					}
					finally
					{
						m_tempEmo.Clear();
						m_tempAddedTipoDeEstimulo.Clear();
					}
				}
				if (puedeIgnorarCalculosParaRegistradores)
				{
					for (int num = m_TEMP_TODOS.Count - 1; num >= 0; num--)
					{
						ICalculoDeEstimulo calculo = m_TEMP_TODOS[num];
						for (int n = 0; n < m_ignoradores.Count; n++)
						{
							if (m_ignoradores[n].EstaIgnorando(calculo))
							{
								m_TEMP_TODOS.RemoveAt(num);
								break;
							}
						}
					}
				}
				if (puedeIgnorarCalculosParaReactores)
				{
					for (int num2 = m_TEMP_SOLO_GENERADO.Count - 1; num2 >= 0; num2--)
					{
						ICalculoDeEstimulo calculo2 = m_TEMP_SOLO_GENERADO[num2];
						for (int num3 = 0; num3 < m_ignoradores.Count; num3++)
						{
							if (m_ignoradores[num3].EstaIgnorando(calculo2))
							{
								m_TEMP_SOLO_GENERADO.RemoveAt(num2);
								break;
							}
						}
					}
				}
				m_TEMP_SOLO_GENERADO.Sort(comparison2);
				m_TEMP_TODOS.Sort(comparison2);
				for (int num4 = 0; num4 < m_registradores.Count; num4++)
				{
					m_registradores[num4].Registrar(m_TEMP_TODOS);
				}
				if (reaccionarParaReactiores)
				{
					for (int num5 = 0; num5 < m_paraReactores.Count; num5++)
					{
						m_paraReactores[num5].BeforeReacciones();
					}
				}
				bool flag = false;
				for (int num6 = 0; num6 < m_reactores.Count; num6++)
				{
					flag = m_reactores[num6].Reaccionar(m_TEMP_SOLO_GENERADO, comparison2) || flag;
				}
				if (reaccionarParaReactiores)
				{
					for (int num7 = 0; num7 < m_paraReactores.Count; num7++)
					{
						m_paraReactores[num7].Reaccionar(m_TEMP_SOLO_GENERADO);
					}
				}
			}
			finally
			{
				m_TEMP_SOLO_GENERADO.Clear();
				m_TEMP_TODOS.Clear();
			}
		}
	}
}
