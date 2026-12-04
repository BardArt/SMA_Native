using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public abstract class ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId> : AplicableBehaviour, IControllerColaDePrioridad where T_estado : ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId>.StadoBase, new() where T_orden : ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId>.OrdenBaseDeControllador where T_cola : ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId>.ColasBase, new()
	{
		public class ColasBase
		{
			private ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId> m_parent;

			private Queue<T_orden>[] m_colas;

			public Queue<T_orden>[] colas => m_colas;

			public void Init(ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId> parent, int cantidadDeEstados)
			{
				m_parent = parent;
				m_colas = new Queue<T_orden>[cantidadDeEstados];
				for (int i = 0; i < m_colas.Length; i++)
				{
					m_colas[i] = new Queue<T_orden>();
				}
			}

			public bool RemoverTodas()
			{
				bool result = false;
				for (int i = 0; i < m_colas.Length; i++)
				{
					Queue<T_orden> queue = m_colas[i];
					if (queue == null || queue.Count <= 0)
					{
						continue;
					}
					foreach (T_orden item in queue)
					{
						((IOrdenInternalCalls)item)?.OnOrdenCancelada();
					}
					result = true;
					queue.Clear();
				}
				return result;
			}

			public T_orden Peek(int index)
			{
				if (!m_colas.ContieneIndex(index))
				{
					return null;
				}
				Queue<T_orden> queue = m_colas[index];
				if (queue.Count == 0)
				{
					return null;
				}
				return queue.Peek();
			}

			public int Update(T_updateData dataUpdate, T_estado currentStado)
			{
				int num = 0;
				for (int i = 0; i < m_colas.Length; i++)
				{
					Queue<T_orden> queue = m_colas[i];
					if (queue != null && queue.Count > 0)
					{
						if (queue.Count >= 100)
						{
							Debug.LogWarning("Cola en controllador " + m_parent.name + " de tipo: " + m_parent.ParseIndexToTipoId(i).ToString() + " es anormalmente alto: " + m_colas.Length, m_parent);
						}
						if (currentStado.SlotIsFree(i))
						{
							currentStado.SetSlot(queue.Dequeue());
						}
					}
					num += queue.Count;
				}
				return num;
			}

			public bool TryRemove(T_orden orden)
			{
				int num = m_parent.ParseTipoIdToindex(orden.tipoId);
				Queue<T_orden> queue = m_colas[num];
				if (queue.Contains(orden))
				{
					queue = new Queue<T_orden>(queue.Where((T_orden s) => s != orden));
					m_colas[num] = queue;
					((IOrdenInternalCalls)orden)?.OnOrdenCancelada();
					return true;
				}
				return false;
			}
		}

		public class StadoBase
		{
			private ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId> m_parent;

			[SerializeField]
			private T_orden[] m_ordenes;

			[SerializeField]
			private T_orden[] m_ultimasOrdenes;

			private List<T_orden>[] m_ordenesDeteniendose;

			private int m_lastFrame;

			private float m_lastTimeUpdated;

			private float m_deltaTime;

			public IReadOnlyList<T_orden> ordenes => m_ordenes;

			public float selfDeltaTime => m_deltaTime;

			public int Count => m_ordenes.Length;

			public T_orden this[int i]
			{
				get
				{
					if (i < 0 || i + 1 > m_ordenes.Length)
					{
						return null;
					}
					return m_ordenes[i];
				}
			}

			public T_orden this[T_ordenTypoId i]
			{
				get
				{
					int i2 = m_parent.ParseTipoIdToindex(i);
					return this[i2];
				}
			}

			public void Init(ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId> parent, int cantidadDeEstados)
			{
				m_parent = parent;
				m_ordenes = new T_orden[cantidadDeEstados];
				m_ultimasOrdenes = new T_orden[cantidadDeEstados];
				m_ordenesDeteniendose = new List<T_orden>[cantidadDeEstados];
			}

			public bool OrdenEstaTerminando(IOrdenDeController orden)
			{
				if (!orden.Termino())
				{
					return false;
				}
				List<T_orden> list = m_ordenesDeteniendose[orden.tipoId];
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i] == orden)
					{
						return true;
					}
				}
				return false;
			}

			public bool TryDetenerOrden(IOrdenDeController orden)
			{
				if (!(orden is T_orden orden2))
				{
					return false;
				}
				if (m_ordenes[orden.tipoId] != orden)
				{
					return false;
				}
				Detener(orden.tipoId, orden2);
				return true;
			}

			public void ObtenerOrdenesDeteniendose(T_ordenTypoId tipoId, List<T_orden> resultado)
			{
				int num = m_parent.ParseTipoIdToindex(tipoId);
				resultado.AddRange(m_ordenesDeteniendose[num]);
			}

			public T_orden ObtenerLastOrdenesDeteniendose(T_ordenTypoId tipoId)
			{
				int num = m_parent.ParseTipoIdToindex(tipoId);
				List<T_orden> list = m_ordenesDeteniendose[num];
				if (list == null || list.Count == 0)
				{
					return null;
				}
				return list[0];
			}

			public IReadOnlyList<T_orden> ObtenerOrdenesDeteniendose(T_ordenTypoId tipoId)
			{
				int num = m_parent.ParseTipoIdToindex(tipoId);
				return m_ordenesDeteniendose[num];
			}

			internal List<T_orden> obtenerOrdenesDeteniendose(T_ordenTypoId tipoId)
			{
				int num = m_parent.ParseTipoIdToindex(tipoId);
				return m_ordenesDeteniendose[num];
			}

			public bool ExisteAlgunaOrdenDeteniendose()
			{
				for (int i = 0; i < m_ordenes.Length; i++)
				{
					if (ExisteOrdenDeteniendose(m_parent.ParseIndexToTipoId(i), out var _))
					{
						return true;
					}
				}
				return false;
			}

			public bool ExisteOrdenDeteniendose(T_ordenTypoId tipoId, out T_orden deteniendose)
			{
				deteniendose = null;
				List<T_orden> list = obtenerOrdenesDeteniendose(tipoId);
				if (list == null || list.Count == 0)
				{
					return false;
				}
				deteniendose = list[0];
				if (deteniendose == null)
				{
					return false;
				}
				return true;
			}

			public bool ExisteOrdenDeteniendoseRevivible(T_ordenTypoId tipoId, out T_orden deteniendose)
			{
				deteniendose = null;
				int num = m_parent.ParseTipoIdToindex(tipoId);
				if (m_ordenes[num] != null)
				{
					return false;
				}
				List<T_orden> list = obtenerOrdenesDeteniendose(tipoId);
				if (list == null || list.Count == 0)
				{
					return false;
				}
				deteniendose = list[0];
				if (deteniendose == null || deteniendose.finalizada || deteniendose.cancelada)
				{
					return false;
				}
				return true;
			}

			public bool TryRevivirOrden(T_orden revivida)
			{
				if (revivida == null || revivida.finalizada || revivida.cancelada)
				{
					return false;
				}
				int num = m_parent.ParseTipoIdToindex(revivida.tipoId);
				if (m_ordenes[num] != null)
				{
					return false;
				}
				List<T_orden> list = obtenerOrdenesDeteniendose(revivida.tipoId);
				if (list == null || list.Count == 0 || !list.Contains(revivida))
				{
					return false;
				}
				list.Remove(revivida);
				m_ordenes[num] = revivida;
				return true;
			}

			public bool TryDejarDeDetenerPrimerOrden(T_ordenTypoId tipoId, out T_orden revivida)
			{
				revivida = null;
				int num = m_parent.ParseTipoIdToindex(tipoId);
				if (m_ordenes[num] != null)
				{
					return false;
				}
				List<T_orden> list = obtenerOrdenesDeteniendose(tipoId);
				if (list == null || list.Count == 0)
				{
					return false;
				}
				revivida = list[0];
				list.Remove(revivida);
				m_ordenes[num] = revivida;
				return true;
			}

			public T_orden GetLastOrdenOf(T_ordenTypoId tipoId, bool clean = true)
			{
				int num = m_parent.ParseTipoIdToindex(tipoId);
				T_orden result = m_ultimasOrdenes[num];
				if (clean)
				{
					m_ultimasOrdenes[num] = null;
				}
				return result;
			}

			public bool AlgunaEjecutandose()
			{
				for (int i = 0; i < m_ordenes.Length; i++)
				{
					T_orden val = m_ordenes[i];
					if (val != null && !val.Termino() && val.stared)
					{
						return true;
					}
				}
				return false;
			}

			public bool Ejecutandose(T_ordenTypoId tipoId)
			{
				int num = m_parent.ParseTipoIdToindex(tipoId);
				T_orden val = m_ordenes[num];
				if (val != null && !val.Termino() && val.stared)
				{
					return true;
				}
				return false;
			}

			public bool Ejecutandose(T_ordenTypoId tipoId, out T_orden orden)
			{
				int num = m_parent.ParseTipoIdToindex(tipoId);
				orden = m_ordenes[num];
				if (orden != null && !orden.Termino() && orden.stared)
				{
					return true;
				}
				return false;
			}

			public T_orden FirstOrDefaultEjecutandose()
			{
				for (int i = 0; i < m_ordenes.Length; i++)
				{
					T_orden val = m_ordenes[i];
					if (val != null && !val.Termino() && val.stared)
					{
						return val;
					}
				}
				return null;
			}

			public void EjecutarEnEjecutandose(Action<T_orden> accion)
			{
				for (int i = 0; i < m_ordenes.Length; i++)
				{
					T_orden val = m_ordenes[i];
					if (val != null && !val.Termino() && val.stared)
					{
						accion(val);
					}
				}
			}

			public void UpdateDeltaTime(bool isFixedStep)
			{
				if (isFixedStep)
				{
					m_deltaTime = Time.fixedDeltaTime;
				}
				else
				{
					m_deltaTime = Mathf.Clamp(Time.time - m_lastTimeUpdated, 1E-06f, float.MaxValue);
				}
				m_lastFrame = Time.frameCount;
				m_lastTimeUpdated = Time.time;
			}

			public void Update(T_updateData dataUpdate, bool segundario, List<T_orden> ordenesActuales = null)
			{
				if (ordenesActuales != null && ordenesActuales.Count > 0)
				{
					ordenesActuales.Clear();
				}
				for (int i = 0; i < m_ordenes.Length; i++)
				{
					T_orden val = m_ordenes[i];
					if (val == null)
					{
						continue;
					}
					bool flag;
					if (!segundario)
					{
						flag = !UpdateOrden(val, i, dataUpdate);
					}
					else
					{
						if (!val.stared)
						{
							continue;
						}
						flag = !UpdateOrden2(val, i, dataUpdate);
					}
					if (flag)
					{
						Detener(i, val, detenidaPorUser: false);
					}
					else
					{
						ordenesActuales?.Add(val);
					}
				}
			}

			public int UpdateTerminandoOrndenes(T_updateData dataUpdate)
			{
				int num = 0;
				for (int i = 0; i < m_ordenesDeteniendose.Length; i++)
				{
					List<T_orden> list = m_ordenesDeteniendose[i];
					if (list != null && list.Count >= 100)
					{
						Debug.LogWarning("Ordenes Deteniendose en controllador " + m_parent.name + " de tipo: " + m_parent.ParseIndexToTipoId(i).ToString() + " es anormalmente alto: " + list.Count, m_parent);
					}
					num += UpdateTerminandoOrndenes(list, dataUpdate, m_ordenes[i]);
				}
				return num;
			}

			private int UpdateTerminandoOrndenes(List<T_orden> ordennesDeTipo, T_updateData dataUpdate, T_orden esperando)
			{
				if (ordennesDeTipo == null)
				{
					return 0;
				}
				for (int num = ordennesDeTipo.Count - 1; num >= 0; num--)
				{
					IOrdenInternalCalls ordenInternalCalls = ordennesDeTipo[num];
					if (ordenInternalCalls.OnOrdenTerminando(dataUpdate, primerUpdate: false, esperando))
					{
						ordenInternalCalls.OnOrdenTerminada(dataUpdate, abruptamente: false);
						ordennesDeTipo.RemoveAt(num);
					}
				}
				return ordennesDeTipo.Count;
			}

			protected bool OrdenDebeEsperarDetencion(T_orden orden, int index, T_updateData dataUpdate)
			{
				List<T_orden> list = m_ordenesDeteniendose[index];
				if (list != null)
				{
					return list.Count > 0;
				}
				return false;
			}

			protected bool UpdateOrden(T_orden orden, int index, T_updateData dataUpdate)
			{
				if (orden == null)
				{
					return false;
				}
				if (!OrdenDebeEsperarDetencion(orden, index, dataUpdate))
				{
					return ((IOrdenInternalCalls)orden).Update(dataUpdate, m_parent);
				}
				return true;
			}

			protected bool UpdateOrden2(T_orden orden, int index, T_updateData dataUpdate)
			{
				if (orden == null)
				{
					return false;
				}
				if (!OrdenDebeEsperarDetencion(orden, index, dataUpdate))
				{
					return ((IOrdenInternalCalls)orden).Update2(dataUpdate, m_parent);
				}
				return true;
			}

			public void DetenerOrdenAbrutamente(T_orden orden)
			{
				if (orden == null)
				{
					throw new ArgumentNullException("orden", "orden null reference.");
				}
				int num = m_parent.ParseTipoIdToindex(orden.tipoId);
				if (m_ordenes[num] != orden)
				{
					throw new InvalidOperationException();
				}
				Detener(num, orden, detenidaPorUser: true, abrutamente: true);
			}

			public void DetenerOrden(T_orden orden)
			{
				if (orden == null)
				{
					throw new ArgumentNullException("orden", "orden null reference.");
				}
				int num = m_parent.ParseTipoIdToindex(orden.tipoId);
				if (m_ordenes[num] != orden)
				{
					throw new InvalidOperationException();
				}
				Detener(num, orden);
			}

			public bool TryDetenerOrden(T_orden orden, bool abrutamente = false)
			{
				if (orden == null)
				{
					throw new ArgumentNullException("orden", "orden null reference.");
				}
				int num = m_parent.ParseTipoIdToindex(orden.tipoId);
				if (m_ordenes[num] != orden)
				{
					return false;
				}
				Detener(num, orden, detenidaPorUser: true, abrutamente);
				return true;
			}

			private void Detener(int index, T_orden orden, bool detenidaPorUser = true, bool abrutamente = false)
			{
				if (orden == null)
				{
					return;
				}
				m_ordenes[index] = null;
				m_ultimasOrdenes[index] = orden;
				T_updateData dataUpdate = m_parent.ObtenerUpdateData();
				if (detenidaPorUser)
				{
					((IOrdenInternalCalls)orden).OnOrdenDetenidaPorUsuario(dataUpdate);
				}
				T_orden ordenEsperandoDetencion = m_parent.m_cola.Peek(index);
				if (!abrutamente && !((IOrdenInternalCalls)orden).OnOrdenTerminando(dataUpdate, primerUpdate: true, ordenEsperandoDetencion))
				{
					List<T_orden> list = m_ordenesDeteniendose[index];
					if (list == null)
					{
						list = new List<T_orden>();
						m_ordenesDeteniendose[index] = list;
					}
					list.Add(orden);
				}
				else
				{
					((IOrdenInternalCalls)orden).OnOrdenTerminada(dataUpdate, abrutamente);
				}
			}

			public bool DetenerOrdenEnSlot(T_ordenTypoId tipoId, bool interrumpirOrdenAbrutamente)
			{
				int num = m_parent.ParseTipoIdToindex(tipoId);
				T_orden val = m_ordenes[num];
				if (val != null)
				{
					if (interrumpirOrdenAbrutamente)
					{
						DetenerOrdenAbrutamente(val);
					}
					else
					{
						DetenerOrden(val);
					}
					return true;
				}
				return false;
			}

			public bool DetenerOrdenEnSlot(T_ordenTypoId tipoId)
			{
				int num = m_parent.ParseTipoIdToindex(tipoId);
				T_orden val = m_ordenes[num];
				if (val != null)
				{
					DetenerOrden(val);
					return true;
				}
				return false;
			}

			public void ForzarDetenerOrdenes()
			{
				for (int i = 0; i < m_ordenes.Length; i++)
				{
					T_orden val = m_ordenes[i];
					if (val != null)
					{
						DetenerOrdenAbrutamente(val);
					}
				}
			}

			public void DetenerOrdenes()
			{
				for (int i = 0; i < m_ordenes.Length; i++)
				{
					T_orden val = m_ordenes[i];
					if (val != null)
					{
						DetenerOrden(val);
					}
				}
			}

			public void InyectarOrden(T_orden nuevaOrden, bool interrumpirOrdenAbrutamente)
			{
				if (nuevaOrden == null)
				{
					throw new ArgumentNullException("nuevaOrden", "nuevaOrden null reference.");
				}
				DetenerOrdenEnSlot(nuevaOrden.tipoId, interrumpirOrdenAbrutamente);
				if (interrumpirOrdenAbrutamente)
				{
					List<T_orden> list = obtenerOrdenesDeteniendose(nuevaOrden.tipoId);
					if (list != null && list.Count > 0)
					{
						T_updateData dataUpdate = m_parent.ObtenerUpdateData();
						for (int num = list.Count - 1; num >= 0; num--)
						{
							((IOrdenInternalCalls)list[num]).OnOrdenTerminada(dataUpdate, interrumpirOrdenAbrutamente);
							list.RemoveAt(num);
						}
					}
				}
				int num2 = m_parent.ParseTipoIdToindex(nuevaOrden.tipoId);
				m_ordenes[num2] = nuevaOrden;
			}

			public bool SlotIsFree(T_ordenTypoId tipoId)
			{
				int index = m_parent.ParseTipoIdToindex(tipoId);
				return SlotIsFree(index);
			}

			public bool SlotIsFree(int index)
			{
				return m_ordenes[index]?.Termino() ?? true;
			}

			public void SetSlot(T_orden nuevaOrden)
			{
				if (nuevaOrden == null)
				{
					throw new ArgumentNullException("nuevaOrden", "nuevaOrden null reference.");
				}
				if (!SlotIsFree(nuevaOrden.tipoId))
				{
					throw new InvalidOperationException();
				}
				int num = m_parent.ParseTipoIdToindex(nuevaOrden.tipoId);
				m_ordenes[num] = nuevaOrden;
			}
		}

		private interface IOrdenInternalCalls
		{
			bool Update(T_updateData dataUpdate, ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId> controller);

			bool Update2(T_updateData dataUpdate, ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId> controller);

			bool OnOrdenTerminando(T_updateData dataUpdate, bool primerUpdate, T_orden ordenEsperandoDetencion);

			void OnOrdenTerminada(T_updateData dataUpdate, bool abruptamente);

			void OnOrdenCancelada();

			void OnOrdenDetenidaPorUsuario(T_updateData dataUpdate);

			void SetController(ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId> controller);
		}

		public abstract class OrdenBaseDeControllador : IOrdenInternalCalls, IOrdenDeController
		{
			public bool usarUnscaledTime;

			[NonSerialized]
			protected readonly bool m_duracionEsFixed;

			[SerializeField]
			private ControllerPrioridadConfig m_priConfig;

			[SerializeField]
			private T_ordenTypoId m_tipoId;

			[SerializeField]
			private int m_prioridad;

			[SerializeField]
			private int m_initialPrioridad;

			[SerializeField]
			private float m_duracion;

			[SerializeField]
			private float m_startTime = float.MinValue;

			[SerializeField]
			private float m_unscaledStartTime = float.MinValue;

			[NonSerialized]
			private T_orden m_anterior;

			[NonSerialized]
			private bool m_finalizada;

			[NonSerialized]
			private bool m_firstUpdate = true;

			[NonSerialized]
			private bool m_cancelada;

			private ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId> m_controller;

			private Action<T_orden> m_comienzadaCallBack;

			private Action<T_orden> m_terminadaCallBack;

			[NonSerialized]
			private bool m_flagReCallComienza;

			public float estadoDeltaTime => m_controller.m_currentStado.selfDeltaTime;

			public bool cancelada => m_cancelada;

			public bool permanente => m_duracion < 0f;

			public bool stared => !m_firstUpdate;

			public bool firstUpdate => m_firstUpdate;

			public bool finalizada => m_finalizada;

			public T_orden anterior => m_anterior;

			public T_ordenTypoId tipoId => m_tipoId;

			public int prioridad
			{
				get
				{
					if (m_priConfig == ControllerPrioridadConfig.interrumpir)
					{
						return int.MaxValue;
					}
					return m_prioridad;
				}
			}

			public ControllerPrioridadConfig priConfig
			{
				get
				{
					return m_priConfig;
				}
				set
				{
					m_priConfig = value;
				}
			}

			public float duracion => m_duracion;

			public float startTime
			{
				get
				{
					if (!stared)
					{
						throw new InvalidOperationException("no se puede saber el tiempo restante de una orden q no ha comenzado");
					}
					return m_startTime;
				}
			}

			public float unscaledStartTime
			{
				get
				{
					if (!stared)
					{
						throw new InvalidOperationException("no se puede saber el tiempo restante de una orden q no ha comenzado");
					}
					return m_unscaledStartTime;
				}
			}

			public float currentUnscaledTime => Time.unscaledTime - unscaledStartTime;

			public float currentTime => Time.time - startTime;

			public float currentTimeMod
			{
				get
				{
					if (permanente || m_duracion == 0f)
					{
						return Mathf.InverseLerp(0f, 0.5f, currentTime);
					}
					return Mathf.Clamp01(currentTime / m_duracion);
				}
			}

			public float tiempoRestante
			{
				get
				{
					if (!stared)
					{
						throw new InvalidOperationException("no se puede saber el tiempo restante de una orden q no ha comenzado");
					}
					if (permanente)
					{
						throw new InvalidOperationException("no se puede saber el tiempo restante de una orden permanente");
					}
					return startTime + m_duracion - Time.time;
				}
			}

			IOrdenDeController IOrdenDeController.anterior => anterior;

			int IOrdenDeController.tipoId => m_controller.ParseTipoIdToindex(tipoId);

			public OrdenBaseDeControllador(T_ordenTypoId tipoId, Action<T_orden> comenzadaCallBack, Action<T_orden> terminadaCallBack)
				: this(tipoId, -1, -1f, ControllerPrioridadConfig.baja, comenzadaCallBack, terminadaCallBack)
			{
			}

			public OrdenBaseDeControllador(T_ordenTypoId tipoId, float duracion, Action<T_orden> comenzadaCallBack, Action<T_orden> terminadaCallBack)
				: this(tipoId, -1, duracion, ControllerPrioridadConfig.baja, comenzadaCallBack, terminadaCallBack)
			{
			}

			public OrdenBaseDeControllador(T_ordenTypoId tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, Action<T_orden> comenzadaCallBack, Action<T_orden> terminadaCallBack)
				: this(tipoId, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				m_comienzadaCallBack = comenzadaCallBack;
				m_terminadaCallBack = terminadaCallBack;
			}

			public OrdenBaseDeControllador(T_ordenTypoId tipoId, float duracion)
				: this(tipoId, -1, duracion, ControllerPrioridadConfig.baja, duracionEsFixed: false)
			{
			}

			public OrdenBaseDeControllador(T_ordenTypoId tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, bool duracionEsFixed = false)
			{
				m_tipoId = tipoId;
				SetPrioridad(prioridad);
				m_duracion = duracion;
				m_priConfig = priConfig;
				m_duracionEsFixed = duracionEsFixed;
			}

			public void SetPrioridad(int prioridad)
			{
				m_initialPrioridad = (m_prioridad = prioridad);
			}

			public void WasReused()
			{
				if (!stared)
				{
					Debug.LogError("No es compatible, Reusar una orden q no ha comenzado. tipo: " + typeof(T_orden).Name);
				}
				if (m_finalizada)
				{
					Debug.LogError("No es compatible, Reusar una orden q ha finalizado. tipo: " + typeof(T_orden).Name);
				}
				if (m_cancelada)
				{
					Debug.LogError("No es compatible, Reusar una orden q ha sid cancelada. tipo: " + typeof(T_orden).Name);
				}
				OnWasReused();
			}

			protected virtual void OnWasReused()
			{
			}

			public void SetCallBacks(Action<T_orden> comienzada, Action<T_orden> terminada)
			{
				if (comienzada != null)
				{
					m_flagReCallComienza = true;
					m_comienzadaCallBack = (Action<T_orden>)Delegate.Remove(m_comienzadaCallBack, comienzada);
					m_comienzadaCallBack = (Action<T_orden>)Delegate.Combine(m_comienzadaCallBack, comienzada);
				}
				if (terminada != null)
				{
					m_terminadaCallBack = (Action<T_orden>)Delegate.Remove(m_terminadaCallBack, terminada);
					m_terminadaCallBack = (Action<T_orden>)Delegate.Combine(m_terminadaCallBack, terminada);
				}
			}

			void IOrdenInternalCalls.SetController(ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId> controller)
			{
				m_controller = controller;
			}

			protected virtual bool EsperandoFrameParaComenzar(T_updateData dataUpdate)
			{
				return false;
			}

			bool IOrdenInternalCalls.Update(T_updateData dataUpdate, ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId> controller)
			{
				if ((m_firstUpdate || m_flagReCallComienza) && EsperandoFrameParaComenzar(dataUpdate))
				{
					return true;
				}
				bool flag = m_firstUpdate;
				if (flag)
				{
					m_firstUpdate = false;
					m_startTime = Time.time;
					m_unscaledStartTime = Time.unscaledTime;
					m_anterior = controller.m_currentStado.GetLastOrdenOf(m_tipoId);
					controller.OnOrderBeforePrimerUpdate((T_orden)this);
					OnStart(dataUpdate);
				}
				if (flag || m_flagReCallComienza)
				{
					m_flagReCallComienza = false;
					Action<T_orden> comienzadaCallBack = m_comienzadaCallBack;
					m_comienzadaCallBack = null;
					comienzadaCallBack?.Invoke((T_orden)this);
				}
				return UpdateOrden(dataUpdate, flag);
			}

			bool IOrdenInternalCalls.Update2(T_updateData dataUpdate, ControllerColaDePrioridadBase<T_estado, T_orden, T_cola, T_updateData, T_ordenTypoId> controller)
			{
				if (!stared)
				{
					throw new InvalidOperationException();
				}
				return UpdateOrden2(dataUpdate);
			}

			void IOrdenInternalCalls.OnOrdenDetenidaPorUsuario(T_updateData dataUpdate)
			{
				OnDetenidaPorUsuario(dataUpdate);
			}

			void IOrdenInternalCalls.OnOrdenCancelada()
			{
				ClearFields();
				m_cancelada = true;
			}

			bool IOrdenInternalCalls.OnOrdenTerminando(T_updateData dataUpdate, bool primerUpdate, T_orden ordenEsperandoDetencion)
			{
				return OnTerminando(dataUpdate, primerUpdate, ordenEsperandoDetencion);
			}

			void IOrdenInternalCalls.OnOrdenTerminada(T_updateData dataUpdate, bool abruptamente)
			{
				OnTerminada(dataUpdate, abruptamente);
				Action<T_orden> terminadaCallBack = m_terminadaCallBack;
				m_terminadaCallBack = null;
				terminadaCallBack?.Invoke((T_orden)this);
				ClearFields();
				m_finalizada = true;
			}

			private void ClearFields()
			{
				m_firstUpdate = true;
				m_startTime = float.MinValue;
				m_unscaledStartTime = float.MinValue;
				m_priConfig = (ControllerPrioridadConfig)0;
				m_tipoId = default(T_ordenTypoId);
				m_prioridad = 0;
				m_duracion = 0f;
				m_anterior = null;
			}

			public void Detener(bool abrutamente = false)
			{
				m_controller.m_cola.TryRemove((T_orden)this);
				m_controller.m_currentStado.TryDetenerOrden((T_orden)this, abrutamente);
			}

			public float ObtenerCurrentTimeMod(float dismuirDuracion)
			{
				float num = m_duracion - dismuirDuracion;
				if (num <= 0f)
				{
					return Mathf.InverseLerp(0f, 0.5f, currentTime);
				}
				return Mathf.Clamp01(currentTime / num);
			}

			protected void ChangeDuracion(float nuevaDuracion)
			{
				if (m_duracionEsFixed)
				{
					throw new NotSupportedException();
				}
				if (m_duracion < 0f)
				{
					throw new NotSupportedException("no se puede cambiar duracion a orden permanente");
				}
				if (nuevaDuracion < 0f)
				{
					throw new InvalidOperationException("no se puede convertir ornden en orden permanente");
				}
				m_duracion = nuevaDuracion;
			}

			protected void EsperarFrame()
			{
				if (usarUnscaledTime)
				{
					throw new NotSupportedException();
				}
				m_startTime += estadoDeltaTime;
			}

			public void AñadirTiempo(float añadido, bool normalizar = true)
			{
				if (m_duracionEsFixed)
				{
					throw new NotSupportedException();
				}
				if (añadido <= 0f)
				{
					m_duracion = -1f;
					return;
				}
				if (permanente)
				{
					m_duracion = añadido;
					return;
				}
				if (!stared || !normalizar)
				{
					m_duracion += añadido;
					return;
				}
				float num = currentTimeMod;
				if (!(num < 0f) && !(num > 1f))
				{
					float timeAdded = añadido;
					float num2 = RecalcularStartTimeParaConservarCurrentMod(m_duracion, Time.time, num, ref timeAdded);
					if (!float.IsInfinity(num2) && !(num2 <= 0f))
					{
						m_duracion = timeAdded + m_duracion;
						m_unscaledStartTime += num2 - m_startTime;
						m_startTime = num2;
					}
				}
			}

			private static float RecalcularStartTimeParaConservarCurrentMod(float duration, float currentTime, float modDeseado, ref float timeAdded)
			{
				if (modDeseado < 0f || modDeseado > 1f)
				{
					throw new InvalidOperationException();
				}
				timeAdded /= 1f - modDeseado;
				return currentTime - (duration + timeAdded) * modDeseado;
			}

			protected void DisminuirPrioridadDeltaTime(float timeToZero)
			{
				m_prioridad = (int)Mathf.MoveTowards(m_prioridad, 0f, Time.deltaTime * (float)m_initialPrioridad * (1f / timeToZero));
			}

			protected void DisminuirPrioridadAcumulativaDelta(float speed)
			{
				m_prioridad = (int)Mathf.MoveTowards(m_prioridad, 0f, Time.deltaTime * (float)m_prioridad * speed);
			}

			protected void DisminuirPrioridadNoAcumulativaDelta(float speed)
			{
				m_prioridad = (int)Mathf.MoveTowards(m_prioridad, 0f, Time.deltaTime * (float)m_initialPrioridad * speed);
			}

			protected abstract bool UpdateOrden(T_updateData dataUpdate, bool esPrimerUpdate);

			protected virtual bool UpdateOrden2(T_updateData dataUpdate)
			{
				return false;
			}

			protected abstract void OnDetenidaPorUsuario(T_updateData dataUpdate);

			protected abstract bool OnTerminando(T_updateData dataUpdate, bool primerUpdate, T_orden ordenEsperandoDetencion);

			protected abstract void OnTerminada(T_updateData dataUpdate, bool abruptamente);

			protected abstract void OnStart(T_updateData dataUpdate);

			public bool TerminoTiempo()
			{
				if (permanente)
				{
					return false;
				}
				return currentTime > m_duracion;
			}

			public bool TerminoUnscaledTiempo()
			{
				if (permanente)
				{
					return false;
				}
				return currentUnscaledTime > m_duracion;
			}

			public virtual bool Termino()
			{
				if (finalizada || cancelada)
				{
					return true;
				}
				if (!stared)
				{
					return false;
				}
				if (!usarUnscaledTime)
				{
					return TerminoTiempo();
				}
				return TerminoUnscaledTiempo();
			}
		}

		public bool debugVerOrdenes;

		[SerializeField]
		private List<T_orden> m_debugOrdenes = new List<T_orden>();

		[SerializeField]
		[ReadOnlyUI]
		protected bool m_puedeActualizarse = true;

		[ReadOnlyUI]
		public int enCola;

		[ReadOnlyUI]
		public int enColaDeteniendo;

		private T_estado m_currentStado = new T_estado();

		private T_cola m_cola = new T_cola();

		private T_orden m_justProcesedOrder;

		[Obsolete("remplazado con updateTypeAutomatico", true)]
		protected GlobalUpdater.UpdateType updateType
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		protected virtual GlobalUpdater.UpdateType? updateTypeAutomatico => null;

		public virtual int cantidadMaximaEnCola => 10;

		protected abstract int cantidadDeEstados { get; }

		public sealed override int updateEvent1Index
		{
			get
			{
				if (updateTypeAutomatico.HasValue)
				{
					return (int)updateTypeAutomatico.Value;
				}
				return -1;
			}
		}

		public T_ordenTypoId this[int i] => ParseIndexToTipoId(i);

		public int CountDeTipos => cantidadDeEstados;

		public T_estado currentStado => m_currentStado;

		public T_cola currentCola => m_cola;

		public T_orden justProcesedOrder => m_justProcesedOrder;

		protected override void AwakeUnityEvent()
		{
			debugVerOrdenes = debugVerOrdenes && Application.isEditor;
			base.AwakeUnityEvent();
			m_currentStado.Init(this, cantidadDeEstados);
			m_cola.Init(this, cantidadDeEstados);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_currentStado.ForzarDetenerOrdenes();
		}

		public abstract T_ordenTypoId ParseIndexToTipoId(int index);

		public abstract int ParseTipoIdToindex(T_ordenTypoId tipoId);

		protected abstract T_updateData ObtenerUpdateData();

		public sealed override void OnUpdateEvent1()
		{
			if (!updateTypeAutomatico.HasValue)
			{
				throw new InvalidOperationException();
			}
			DoUpdate(GlobalUpdater.instancia.isFixedUpdate);
		}

		public bool OrdenEstaTerminando(IOrdenDeController orden)
		{
			return m_currentStado.OrdenEstaTerminando(orden);
		}

		public bool TryDetenerOrden(IOrdenDeController orden)
		{
			return m_currentStado.TryDetenerOrden(orden);
		}

		public bool AlgunaOrndeEjecutandose()
		{
			return m_currentStado.AlgunaEjecutandose();
		}

		public bool AlgunaOrndeDeteniendose()
		{
			return m_currentStado.ExisteAlgunaOrdenDeteniendose();
		}

		protected void ActualizarControlladorManualmente(bool isFixedStep)
		{
			if (updateTypeAutomatico.HasValue)
			{
				throw new InvalidOperationException("la actualizacion del cotrollador " + base.name + "es automatica");
			}
			DoUpdate(isFixedStep);
		}

		public bool VerificarSiPuedeEjecutarse(out T_orden ordenOcupandoSlot, out bool librePorquePrioridadEsMayor, T_ordenTypoId tipoId, int prioridad, ControllerPrioridadConfig priConfig, out bool entraraACola, ref bool puedePonerEnCola, bool inclusive = false)
		{
			ordenOcupandoSlot = null;
			librePorquePrioridadEsMayor = false;
			entraraACola = false;
			if (OrdenAnuladaPorPrioridadBaja(priConfig, tipoId))
			{
				return false;
			}
			if (!EstaOcupadoV2(priConfig, prioridad, tipoId, inclusive, out ordenOcupandoSlot, out librePorquePrioridadEsMayor))
			{
				return true;
			}
			if (EntraraACola(ordenOcupandoSlot, librePorquePrioridadEsMayor, priConfig))
			{
				if (!puedePonerEnCola)
				{
					return false;
				}
				puedePonerEnCola = PuedePonerEnCola(tipoId);
				if (!puedePonerEnCola)
				{
					return false;
				}
				entraraACola = true;
			}
			return true;
		}

		protected bool EntraraACola(T_orden ordenOcupandoSlot, bool librePorquePrioridadEsMayor, ControllerPrioridadConfig priConfig)
		{
			if (priConfig != ControllerPrioridadConfig.interrumpir && ordenOcupandoSlot != null)
			{
				return !librePorquePrioridadEsMayor;
			}
			return false;
		}

		protected bool PuedeAcumularseORevivir(T_orden ordenOcupandoSlot, out T_orden ordenAReusar, ControllerPrioridadConfig priConfig, T_ordenTypoId tipoId, out ControllerColaDePrioridadBaseBase.TipoDeReUsoDeOrden tipoDeReUsoDeOrden)
		{
			if (ordenOcupandoSlot == null)
			{
				if (currentStado.ExisteOrdenDeteniendoseRevivible(tipoId, out var deteniendose) && PuedeReusarse(deteniendose, priConfig, tipoId))
				{
					ordenAReusar = deteniendose;
					tipoDeReUsoDeOrden = ControllerColaDePrioridadBaseBase.TipoDeReUsoDeOrden.revivida;
					return true;
				}
			}
			else if (PuedeAcumularse(ordenOcupandoSlot, priConfig, tipoId))
			{
				ordenAReusar = ordenOcupandoSlot;
				tipoDeReUsoDeOrden = ControllerColaDePrioridadBaseBase.TipoDeReUsoDeOrden.actualizada;
				return true;
			}
			ordenAReusar = null;
			tipoDeReUsoDeOrden = ControllerColaDePrioridadBaseBase.TipoDeReUsoDeOrden.actualizada;
			return false;
		}

		protected void AcumularseORevivir(T_orden ordenAReusar, float duracion, int prioridad, ControllerColaDePrioridadBaseBase.TipoDeReUsoDeOrden tipoDeReUsoDeOrden, Action<T_orden> comenzadaCallBack = null, Action<T_orden> terminadaCallBack = null)
		{
			if (ordenAReusar == null)
			{
				throw new ArgumentNullException("ordenAReusar", "ordenAReusar null reference.");
			}
			if (tipoDeReUsoDeOrden == ControllerColaDePrioridadBaseBase.TipoDeReUsoDeOrden.revivida && !currentStado.TryRevivirOrden(ordenAReusar))
			{
				throw new NotSupportedException("Orden no se puedo revivir");
			}
			ResusarOrden(ordenAReusar, duracion, prioridad, comenzadaCallBack, terminadaCallBack);
		}

		protected bool PuedeAcumularse(T_orden ordenOcupandoSlot, ControllerPrioridadConfig priConfig, T_ordenTypoId tipoId)
		{
			if (ordenOcupandoSlot != null && ParseTipoIdToindex(ordenOcupandoSlot.tipoId) == ParseTipoIdToindex(tipoId) && !ordenOcupandoSlot.Termino() && priConfig == ordenOcupandoSlot.priConfig)
			{
				return true;
			}
			return false;
		}

		protected bool PuedeReusarse(T_orden ordenDeteniendose, ControllerPrioridadConfig priConfig, T_ordenTypoId tipoId)
		{
			if (ordenDeteniendose != null && ParseTipoIdToindex(ordenDeteniendose.tipoId) == ParseTipoIdToindex(tipoId) && ordenDeteniendose.stared && priConfig == ordenDeteniendose.priConfig)
			{
				return true;
			}
			return false;
		}

		protected void AñadirDuracionAOrden(T_orden ordenOcupandoSlot, float duracion)
		{
			try
			{
				if (ordenOcupandoSlot == null)
				{
					return;
				}
				if (!ordenOcupandoSlot.permanente)
				{
					if (duracion >= 0f)
					{
						if (!ordenOcupandoSlot.stared)
						{
							ordenOcupandoSlot.AñadirTiempo(Mathf.Max(duracion - ordenOcupandoSlot.duracion, 0.0001f), normalizar: false);
						}
						else
						{
							ordenOcupandoSlot.AñadirTiempo(Mathf.Max(duracion - ordenOcupandoSlot.tiempoRestante, 0.0001f), normalizar: false);
						}
					}
					else
					{
						ordenOcupandoSlot.AñadirTiempo(float.MinValue, normalizar: false);
					}
				}
				else if (duracion >= 0f)
				{
					ordenOcupandoSlot.AñadirTiempo(duracion, normalizar: false);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Error añadiendo tiempo", this);
				Debug.LogException(ex, this);
				throw ex;
			}
		}

		protected void ResusarOrden(T_orden ordenOcupandoSlot, float duracionToAdd, int prioridad, Action<T_orden> comenzadaCallBack = null, Action<T_orden> terminadaCallBack = null)
		{
			try
			{
				ordenOcupandoSlot.SetPrioridad(prioridad);
				AñadirDuracionAOrden(ordenOcupandoSlot, duracionToAdd);
				if (ordenOcupandoSlot.stared)
				{
					ordenOcupandoSlot.WasReused();
				}
				ordenOcupandoSlot.SetCallBacks(comenzadaCallBack, terminadaCallBack);
				m_justProcesedOrder = ordenOcupandoSlot;
			}
			catch (Exception ex)
			{
				Debug.LogError("Error añadiendo tiempo", this);
				Debug.LogException(ex, this);
				throw ex;
			}
		}

		[Obsolete("dividido en dos", true)]
		protected void AñadirTiempoAOrdenEjecutandose(T_orden ordenOcupandoSlot, float duracion, Action<T_orden> comenzadaCallBack = null, Action<T_orden> terminadaCallBack = null)
		{
			try
			{
				if (ordenOcupandoSlot == null)
				{
					return;
				}
				if (!ordenOcupandoSlot.permanente)
				{
					if (duracion >= 0f)
					{
						if (!ordenOcupandoSlot.stared)
						{
							ordenOcupandoSlot.AñadirTiempo(Mathf.Max(duracion - ordenOcupandoSlot.duracion, 0.0001f), normalizar: false);
						}
						else
						{
							ordenOcupandoSlot.AñadirTiempo(Mathf.Max(duracion - ordenOcupandoSlot.tiempoRestante, 0.0001f), normalizar: false);
						}
					}
					else
					{
						ordenOcupandoSlot.AñadirTiempo(float.MinValue, normalizar: false);
					}
				}
				else if (duracion >= 0f)
				{
					ordenOcupandoSlot.AñadirTiempo(duracion, normalizar: false);
				}
				ordenOcupandoSlot.WasReused();
				ordenOcupandoSlot.SetCallBacks(comenzadaCallBack, terminadaCallBack);
			}
			catch (Exception ex)
			{
				Debug.LogError("Error añadiendo tiempo", this);
				Debug.LogException(ex, this);
				throw ex;
			}
		}

		public bool DetenerOrdenDeTipo(T_ordenTypoId tipoId)
		{
			return m_currentStado.DetenerOrdenEnSlot(tipoId);
		}

		private void DoUpdate(bool isFixedStep)
		{
			m_justProcesedOrder = null;
			if (m_puedeActualizarse)
			{
				ControllerUpdating();
				T_updateData dataUpdate = ObtenerUpdateData();
				m_cola.Update(dataUpdate, m_currentStado);
				enColaDeteniendo = m_currentStado.UpdateTerminandoOrndenes(dataUpdate);
				m_currentStado.UpdateDeltaTime(isFixedStep);
				m_currentStado.Update(dataUpdate, segundario: false, (debugVerOrdenes && Application.isEditor) ? m_debugOrdenes : null);
				enCola = m_cola.Update(dataUpdate, m_currentStado);
				ControllerUpdated();
			}
		}

		protected virtual void ControllerUpdating()
		{
		}

		protected virtual void ControllerUpdated()
		{
		}

		public ControllerPrioridadConfig TipoDePrioridadDeTipoDeOrden(T_ordenTypoId tipo)
		{
			if (TipoDeOrdenEstaLibre(tipo, out var orden))
			{
				return ControllerPrioridadConfig.none;
			}
			return orden.priConfig;
		}

		public bool TipoDeOrdenEstaLibrePrioridad(T_ordenTypoId tipo, int prioridad, bool inclusive, out T_orden orden, out bool librePorPrioridad)
		{
			if (prioridad < 0)
			{
				inclusive = true;
			}
			if (TipoDeOrdenEstaLibre(tipo, out var orden2))
			{
				orden = null;
				librePorPrioridad = false;
				return true;
			}
			librePorPrioridad = false;
			orden = orden2;
			if (inclusive)
			{
				if (orden.prioridad <= prioridad)
				{
					librePorPrioridad = true;
					return true;
				}
			}
			else if (orden.prioridad < prioridad)
			{
				librePorPrioridad = true;
				return true;
			}
			return false;
		}

		public bool TipoDeOrdenEstaLibrePrioridad(T_ordenTypoId tipo, int prioridad, bool inclusive)
		{
			T_orden orden;
			bool librePorPrioridad;
			return TipoDeOrdenEstaLibrePrioridad(tipo, prioridad, inclusive, out orden, out librePorPrioridad);
		}

		public bool TipoDeOrdenEstaLibrePrioridad(T_ordenTypoId tipo, int prioridad, bool inclusive, out bool librePorPrioridad)
		{
			T_orden orden;
			return TipoDeOrdenEstaLibrePrioridad(tipo, prioridad, inclusive, out orden, out librePorPrioridad);
		}

		public bool TipoDeOrdenEstaLibre(T_ordenTypoId tipo)
		{
			T_orden orden;
			return TipoDeOrdenEstaLibre(tipo, out orden);
		}

		public bool TipoDeOrdenFueInterrumpida(T_ordenTypoId tipo, out T_orden orden)
		{
			int i = ParseTipoIdToindex(tipo);
			orden = m_currentStado[i];
			if (orden != null && !orden.Termino())
			{
				return orden.priConfig == ControllerPrioridadConfig.interrumpir;
			}
			return false;
		}

		public bool TipoDeOrdenFueInterrumpida(T_ordenTypoId tipo)
		{
			T_orden orden;
			return TipoDeOrdenFueInterrumpida(tipo, out orden);
		}

		public bool TipoDeOrdenEstaLibre(T_ordenTypoId tipo, out T_orden orden)
		{
			int i = ParseTipoIdToindex(tipo);
			orden = m_currentStado[i];
			if (orden != null)
			{
				return orden.Termino();
			}
			return true;
		}

		protected bool OrdenAnuladaPorPrioridadBaja(ControllerPrioridadConfig prio, T_ordenTypoId tipo)
		{
			if (prio != ControllerPrioridadConfig.baja)
			{
				return false;
			}
			return !TipoDeOrdenEstaLibre(tipo);
		}

		protected bool OrdenAnuladaPorPrioridadBaja(ControllerPrioridadConfig prio, T_ordenTypoId tipo, out T_orden ocupando)
		{
			ocupando = null;
			if (prio != ControllerPrioridadConfig.baja)
			{
				return false;
			}
			return !TipoDeOrdenEstaLibre(tipo, out ocupando);
		}

		protected bool EstaOcupadoV2(ControllerPrioridadConfig prio, int prioridad, T_ordenTypoId tipo, bool inclusive, out T_orden ocupando, out bool librePorquePrioridadEsMayor)
		{
			bool result = !TipoDeOrdenEstaLibrePrioridad(tipo, prioridad, inclusive, out ocupando, out librePorquePrioridadEsMayor);
			if (prio == ControllerPrioridadConfig.interrumpir)
			{
				if (ocupando != null)
				{
					librePorquePrioridadEsMayor = false;
				}
				return false;
			}
			return result;
		}

		protected bool OrdenAnuladaPorPrioridadMenor(ControllerPrioridadConfig prio, int prioridad, T_ordenTypoId tipo, bool inclusive, out T_orden ocupando, out bool librePorPrioridad)
		{
			ocupando = null;
			librePorPrioridad = false;
			if (prio != ControllerPrioridadConfig.prioridad)
			{
				return false;
			}
			return !TipoDeOrdenEstaLibrePrioridad(tipo, prioridad, inclusive, out ocupando, out librePorPrioridad);
		}

		protected bool PuedePonerEnCola(T_ordenTypoId typoId)
		{
			int num = ParseTipoIdToindex(typoId);
			return m_cola.colas[num].Count < cantidadMaximaEnCola;
		}

		protected void Procesar(bool libre, bool librePorPrioridad, ControllerPrioridadConfig priConfig, T_orden o, bool interrumpirOrdenAbrutamente, bool debugLog = false)
		{
			if (o == null)
			{
				throw new ArgumentNullException("o", "o null reference.");
			}
			if (libre || librePorPrioridad || priConfig == ControllerPrioridadConfig.interrumpir)
			{
				Inyectar(o, interrumpirOrdenAbrutamente);
				if (debugLog)
				{
					Debug.Log("Orden de tipo: " + o.tipoId.ToString() + " fue Forzada.");
				}
			}
			else
			{
				Enqueue(o);
				if (debugLog)
				{
					Debug.Log("Orden de tipo: " + o.tipoId.ToString() + " fue Enqueue.");
				}
			}
			m_justProcesedOrder = o;
		}

		protected virtual void OnOrderBeforePrimerUpdate(T_orden orden)
		{
		}

		public void ForzarDetenerOrdenes()
		{
			m_currentStado.ForzarDetenerOrdenes();
		}

		public void DetenerOrdenes()
		{
			m_currentStado.DetenerOrdenes();
		}

		public void Enqueue(T_orden nuevaOrden)
		{
			((IOrdenInternalCalls)nuevaOrden).SetController(this);
			int num = ParseTipoIdToindex(nuevaOrden.tipoId);
			Queue<T_orden> obj = m_cola.colas[num];
			if (obj.Count >= cantidadMaximaEnCola)
			{
				throw new InvalidOperationException("muchos objetos en cola en " + base.name + ", limite es " + cantidadMaximaEnCola);
			}
			obj.Enqueue(nuevaOrden);
		}

		public void Inyectar(T_orden nuevaOrden, bool interrumpirOrdenAbrutamente)
		{
			((IOrdenInternalCalls)nuevaOrden).SetController(this);
			m_currentStado.InyectarOrden(nuevaOrden, interrumpirOrdenAbrutamente);
		}
	}
}
