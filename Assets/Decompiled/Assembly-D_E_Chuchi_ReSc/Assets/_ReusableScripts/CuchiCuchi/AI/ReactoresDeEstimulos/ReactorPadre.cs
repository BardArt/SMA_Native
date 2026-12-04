using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos
{
	public abstract class ReactorPadre : ReactorSegundario
	{
		public interface ICoolDownModParaPadreListiner
		{
			float ModificadorDeCoolDownParaPadre(ReactorPadre padre, object arg);
		}

		public interface IProbabilidadPorSegundoModParaPadreListiner
		{
			float ModificadorDeProbabilidadPorSegundoParaPadre(ReactorPadre padre, object arg);
		}

		[Header("Como Padre")]
		public ReactorPadreConfig padreConfig = new ReactorPadreConfig();

		[ReadOnlyUI]
		[SerializeField]
		private List<ReactorSegundario> m_hijos;

		private List<ReactorSegundario> m_muyAlta;

		private List<ReactorSegundario> m_alta;

		private List<ReactorSegundario> m_media;

		private List<ReactorSegundario> m_baja;

		private List<ReactorSegundario> m_muyBaja;

		private List<ReactorSegundario> m_extraBaja;

		private List<ReactorSegundario> m_extraAlta;

		private Comparison<ReactorSegundario> comparison;

		[NonSerialized]
		private bool m_hijosActualizados;

		private List<ReactorSegundario> temp = new List<ReactorSegundario>();

		private List<object> m_tempARGS = new List<object>();

		protected abstract bool puedeReaccionarANullos { get; }

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			comparison = Comparacion;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			ActualizarHijos();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_hijos = null;
			m_muyAlta = null;
			m_alta = null;
			m_media = null;
			m_baja = null;
			m_muyBaja = null;
			m_extraBaja = null;
			m_extraAlta = null;
			m_hijosActualizados = false;
		}

		protected virtual ReactorSegundario[] ObtenerHijos(Transform hijo)
		{
			try
			{
				hijo.GetComponentsInChildren(includeInactive: true, temp);
				return temp.Where((ReactorSegundario h) => h.transform == hijo).ToArray();
			}
			finally
			{
				temp.Clear();
			}
		}

		public void ActualizarHijos()
		{
			List<ReactorSegundario> list = new List<ReactorSegundario>();
			int childCount = base.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				ReactorSegundario[] array = ObtenerHijos(base.transform.GetChild(i));
				list.AddRange(array);
				ReactorSegundario[] array2 = array;
				foreach (ReactorSegundario reactorSegundario in array2)
				{
					switch (reactorSegundario.baseConfig.prioridad)
					{
					case Prioridad.normal:
						AddToList(ref m_media, reactorSegundario);
						break;
					case Prioridad.baja:
						AddToList(ref m_baja, reactorSegundario);
						break;
					case Prioridad.alta:
						AddToList(ref m_alta, reactorSegundario);
						break;
					case Prioridad.muyBaja:
						AddToList(ref m_muyBaja, reactorSegundario);
						break;
					case Prioridad.muyAlta:
						AddToList(ref m_muyAlta, reactorSegundario);
						break;
					case Prioridad.extraBaja:
						AddToList(ref m_extraBaja, reactorSegundario);
						break;
					case Prioridad.extraAlta:
						AddToList(ref m_extraAlta, reactorSegundario);
						break;
					default:
						throw new ArgumentOutOfRangeException(reactorSegundario.baseConfig.prioridad.ToString());
					}
				}
			}
			if (m_extraAlta != null)
			{
				m_extraAlta.Sort(comparison);
			}
			if (m_muyAlta != null)
			{
				m_muyAlta.Sort(comparison);
			}
			if (m_alta != null)
			{
				m_alta.Sort(comparison);
			}
			if (m_media != null)
			{
				m_media.Sort(comparison);
			}
			if (m_baja != null)
			{
				m_baja.Sort(comparison);
			}
			if (m_muyBaja != null)
			{
				m_muyBaja.Sort(comparison);
			}
			if (m_extraBaja != null)
			{
				m_extraBaja.Sort(comparison);
			}
			m_hijos = new List<ReactorSegundario>(list.Count);
			if (m_extraAlta != null)
			{
				foreach (ReactorSegundario extraAltum in m_extraAlta)
				{
					m_hijos.Add(extraAltum);
				}
			}
			if (m_muyAlta != null)
			{
				foreach (ReactorSegundario muyAltum in m_muyAlta)
				{
					m_hijos.Add(muyAltum);
				}
			}
			if (m_alta != null)
			{
				foreach (ReactorSegundario altum in m_alta)
				{
					m_hijos.Add(altum);
				}
			}
			if (m_media != null)
			{
				foreach (ReactorSegundario medium in m_media)
				{
					m_hijos.Add(medium);
				}
			}
			if (m_baja != null)
			{
				foreach (ReactorSegundario item in m_baja)
				{
					m_hijos.Add(item);
				}
			}
			if (m_muyBaja != null)
			{
				foreach (ReactorSegundario item2 in m_muyBaja)
				{
					m_hijos.Add(item2);
				}
			}
			if (m_extraBaja != null)
			{
				foreach (ReactorSegundario item3 in m_extraBaja)
				{
					m_hijos.Add(item3);
				}
			}
			m_hijosActualizados = true;
		}

		private void AddToList(ref List<ReactorSegundario> list, ReactorSegundario item)
		{
			if (list == null)
			{
				list = new List<ReactorSegundario>();
			}
			list.Add(item);
		}

		protected virtual void FiltrarArgumentos(List<object> args)
		{
		}

		public sealed override bool Reaccionar(object arg)
		{
			OnArgumentoReaccionando(arg);
			bool flag = false;
			try
			{
				if (!m_hijosActualizados)
				{
					return flag;
				}
				IList list = arg as IList;
				if (list == null || list.Count == 0)
				{
					if (!PuedeReaccionar(arg))
					{
						return flag;
					}
				}
				else
				{
					for (int i = 0; i < list.Count; i++)
					{
						object obj = list[i];
						if (PuedeReaccionar(obj))
						{
							m_tempARGS.Add(obj);
						}
					}
					FiltrarArgumentos(m_tempARGS);
					arg = m_tempARGS;
				}
				bool reaciono = false;
				bool flag2 = false;
				bool flag3 = false;
				int cantidadDeHijosReaccionando = 0;
				ReaccionarHijos(m_extraAlta, arg, ref reaciono, ref cantidadDeHijosReaccionando);
				ReaccionarHijos(m_muyAlta, arg, ref reaciono, ref cantidadDeHijosReaccionando);
				ReaccionarHijos(m_alta, arg, ref reaciono, ref cantidadDeHijosReaccionando);
				ReaccionarHijos(m_media, arg, ref reaciono, ref cantidadDeHijosReaccionando);
				ReaccionarHijos(m_baja, arg, ref reaciono, ref cantidadDeHijosReaccionando);
				ReaccionarHijos(m_muyBaja, arg, ref reaciono, ref cantidadDeHijosReaccionando);
				ReaccionarHijos(m_extraBaja, arg, ref reaciono, ref cantidadDeHijosReaccionando);
				if (!reaciono || padreConfig.reaccionarPropioSiAlgunHijoReacciona)
				{
					bool flag4 = true;
					for (int j = 0; j < m_hijos.Count; j++)
					{
						ReactorSegundario reactorSegundario = m_hijos[j];
						if (list == null)
						{
							if (!reactorSegundario.ReactorPadrePuedeReaccionar(this, arg, out var negarTodos) || negarTodos)
							{
								flag4 = false;
								if (debugLog)
								{
									MonoBehaviour.print("- " + base.name + " negado a reaccionar por hijo: " + reactorSegundario.name);
								}
								break;
							}
							continue;
						}
						bool negarTodos2 = false;
						for (int num = m_tempARGS.Count - 1; num >= 0; num--)
						{
							object arg2 = m_tempARGS[num];
							if (!reactorSegundario.ReactorPadrePuedeReaccionar(this, arg2, out negarTodos2) || negarTodos2)
							{
								if (debugLog)
								{
									MonoBehaviour.print("- " + base.name + " negado a reaccionar SINGULAR por hijo: " + reactorSegundario.name);
								}
								if (negarTodos2)
								{
									break;
								}
								m_tempARGS.RemoveAt(num);
							}
						}
						flag4 = m_tempARGS.Count > 0 && !negarTodos2;
					}
					if (flag4)
					{
						flag3 = true;
						if (list == null)
						{
							flag2 = Reacc(arg);
						}
						else
						{
							flag2 = false;
							if (m_tempARGS.Count == 0 && puedeReaccionarANullos)
							{
								flag2 = Reacc(null);
							}
							else
							{
								for (int k = 0; k < m_tempARGS.Count; k++)
								{
									object arg3 = m_tempARGS[k];
									flag2 = Reacc(arg3) || flag2;
									if (flag2 && baseConfig.unaSolaReaccionPorFrame)
									{
										break;
									}
								}
							}
						}
					}
				}
				if (debugLog)
				{
					MonoBehaviour.print("- cantidad de hijos que reaccionaron (config): " + cantidadDeHijosReaccionando);
					MonoBehaviour.print("- reaccion propia (config): " + padreConfig.reaccionarPropioSiAlgunHijoReacciona);
					MonoBehaviour.print("- cantidad de hijos: " + ((m_hijos != null) ? m_hijos.Count : 0));
					MonoBehaviour.print("- resultado de hijos: " + reaciono);
					MonoBehaviour.print("- resultado propio: " + flag2);
				}
				flag = reaciono || flag2;
				if (!flag3)
				{
					PostReaccion(flag, arg);
				}
				return flag;
			}
			finally
			{
				m_lastReaccionFrame = Time.frameCount;
				m_lastReaccionResult = flag;
				m_tempARGS.Clear();
				OnArgumentoReaccionado(arg, flag);
			}
		}

		private void ReaccionarHijos(List<ReactorSegundario> hs, object arg, ref bool reaciono, ref int cantidadDeHijosReaccionando)
		{
			if ((reaciono && padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona) || hs == null)
			{
				return;
			}
			for (int i = 0; i < hs.Count; i++)
			{
				if (hs[i].isActiveAndEnabled)
				{
					bool flag = hs[i].Reaccionar(arg);
					reaciono |= flag;
					cantidadDeHijosReaccionando++;
					if (reaciono && padreConfig.dejarDeReaccionarHijosSiAlgunHijoReacciona)
					{
						break;
					}
				}
			}
		}

		protected abstract float ModificadorDeProbabilidadPorSegundo(object arg);

		protected sealed override float ProbabilidadPorSegundoModificador(object arg)
		{
			float num = ModificadorDeProbabilidadPorSegundo(arg);
			if (num <= 0f)
			{
				return 0f;
			}
			if (num == float.MaxValue || num == float.PositiveInfinity)
			{
				return float.MaxValue;
			}
			if (m_hijos != null)
			{
				for (int i = 0; i < m_hijos.Count; i++)
				{
					if (m_hijos[i] is IProbabilidadPorSegundoModParaPadreListiner probabilidadPorSegundoModParaPadreListiner)
					{
						num *= probabilidadPorSegundoModParaPadreListiner.ModificadorDeProbabilidadPorSegundoParaPadre(this, arg);
					}
				}
			}
			return num;
		}

		protected abstract float ModificadorDeCoolDown(object arg);

		protected sealed override float CoolDownModificador(object arg)
		{
			float num = ModificadorDeCoolDown(arg);
			if (num <= 0f)
			{
				return 0f;
			}
			if (m_hijos != null)
			{
				for (int i = 0; i < m_hijos.Count; i++)
				{
					if (m_hijos[i] is ICoolDownModParaPadreListiner coolDownModParaPadreListiner)
					{
						num *= coolDownModParaPadreListiner.ModificadorDeCoolDownParaPadre(this, arg);
					}
				}
			}
			return num;
		}

		private static int Comparacion(ReactorSegundario x, ReactorSegundario y)
		{
			int prioridadEspecifica = y.baseConfig.prioridadEspecifica;
			int value = prioridadEspecifica;
			if (x != y)
			{
				value = x.baseConfig.prioridadEspecifica;
			}
			return prioridadEspecifica.CompareTo(value);
		}
	}
}
