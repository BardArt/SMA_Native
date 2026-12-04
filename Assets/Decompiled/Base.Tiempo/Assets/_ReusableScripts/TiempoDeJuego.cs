using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets._ReusableScripts
{
	[MemoriaRelatedBehaviour]
	public sealed class TiempoDeJuego : Singleton<TiempoDeJuego>, IComponentEnabable, IComponentStartable
	{
		public delegate void TimeChangedHandler(DateTime last, DateTime current, TiempoDeJuego sender);

		public const string memoryRuta = "Time";

		public UDateTime changeTimeTo_Flag;

		private CoroutineCapsuleGeneric<TiempoDeJuego> m_Coroutine;

		[TextArea]
		[SerializeField]
		private string m_tiempoActualDebug;

		[TextArea]
		[SerializeField]
		private string m_tiempoInicialDebug;

		private DateTime m_initialTiempo;

		private DateTime m_tiempoActual;

		[Obsolete]
		private DateTime m_lastTiempoActual;

		private bool m_firstLoaded;

		[NonSerialized]
		private bool m_isStared;

		public DateTime initialTiempo => m_initialTiempo;

		public DateTime tiempoActual => m_tiempoActual;

		public DateTime now => m_tiempoActual;

		public bool firstLoaded => m_firstLoaded;

		public bool navegandoEnElTiempo => m_Coroutine.ejecutandose;

		public bool isStared => m_isStared;

		public event Action<TiempoDeJuego> onfirstLoad;

		internal event Action<TiempoDeJuego> justChanged;

		public event TimeChangedHandler changed;

		public event Action<object> onEnabled;

		public event Action<object> onDisabled;

		public event CustomMonobehaviourEventHandler staring;

		public event CustomMonobehaviourEventHandler stared;

		public event CustomMonobehaviourEventHandler justStared;

		[Obsolete]
		public void AvanzarHoras(int horas)
		{
			throw new NotImplementedException();
		}

		[Obsolete]
		public void AvanzarDias(int dias)
		{
			throw new NotImplementedException();
		}

		[Obsolete]
		public void AvanzarDiasAHoraExacta(int dias, int horas, int minutos, int segundos)
		{
			DateTime dateTime = new DateTime(m_tiempoActual.Year, m_tiempoActual.Month, m_tiempoActual.Day).AddDays(dias);
			TimeSpan timeSpan = new TimeSpan(horas, minutos, segundos);
			m_tiempoActual = dateTime + timeSpan;
		}

		[Obsolete]
		public DayOfWeek ObtenerDiaDeLaSemana()
		{
			return m_tiempoActual.DayOfWeek;
		}

		public IEnumerator ChangeTimeToNextDay(DayOfWeek day)
		{
			changeTimeTo_Flag = ChangeTimeTo(m_tiempoActual, day);
			yield return ChangeTimeToRoutine();
		}

		private static DateTime ChangeTimeTo(DateTime start, DayOfWeek day)
		{
			int num = (day - start.DayOfWeek + 7) % 7;
			return start.AddDays(num);
		}

		public Coroutine ChangeTimeTo()
		{
			if (changeTimeTo_Flag <= m_tiempoActual)
			{
				changeTimeTo_Flag = m_tiempoActual;
				return null;
			}
			if (m_Coroutine.ejecutandose)
			{
				return m_Coroutine.current;
			}
			m_Coroutine.Start(ChangeTimeToRutine());
			return m_Coroutine.current;
		}

		public IEnumerator ChangeTimeToRoutine()
		{
			if (changeTimeTo_Flag <= m_tiempoActual)
			{
				changeTimeTo_Flag = m_tiempoActual;
				yield return null;
			}
			yield return ChangeTimeToRutine();
		}

		public static bool TryFixDateTime(ref DateTime dateTime)
		{
			int minute = dateTime.Minute;
			DateTime? dateTime2 = null;
			switch (minute)
			{
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
				dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 15, 0);
				break;
			default:
				if (minute > 15 && minute < 30)
				{
					dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 30, 0);
				}
				else if (minute > 30 && minute < 45)
				{
					dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 45, 0);
				}
				else if (minute > 45 && minute < 60)
				{
					dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 0, 0);
					dateTime2 = dateTime2.Value.AddMinutes(60.0);
				}
				break;
			case 0:
			case 15:
			case 30:
			case 45:
			case 60:
				break;
			}
			if (dateTime2.HasValue)
			{
				if (dateTime2.Value < dateTime)
				{
					throw new InvalidOperationException();
				}
				dateTime = dateTime2.Value;
				return true;
			}
			return false;
		}

		private IEnumerator ChangeTimeToRutine()
		{
			TryFixDateTime(ref changeTimeTo_Flag.dateTime);
			DateTime dateTime = m_tiempoActual;
			if (TryFixDateTime(ref dateTime))
			{
				DateTime last = m_tiempoActual;
				m_tiempoActual = dateTime;
				OnChanded(last);
			}
			while (changeTimeTo_Flag != m_tiempoActual)
			{
				TryFixDateTime(ref changeTimeTo_Flag.dateTime);
				dateTime = m_tiempoActual;
				if (TryFixDateTime(ref dateTime))
				{
					Debug.LogWarning("TIEMPO CAMBIADO EXTERNAMENTE, Esto no debio haber pasado, aun asi funcionara bien", this);
					if (dateTime > changeTimeTo_Flag.dateTime)
					{
						dateTime = changeTimeTo_Flag.dateTime;
					}
					if (dateTime != m_tiempoActual)
					{
						DateTime last2 = m_tiempoActual;
						m_tiempoActual = dateTime;
						OnChanded(last2);
					}
				}
				if (changeTimeTo_Flag != m_tiempoActual)
				{
					for (int i = 0; i < 24; i++)
					{
						bool flag = false;
						DateTime last3 = m_tiempoActual;
						m_tiempoActual = m_tiempoActual.AddMinutes(15.0);
						if (m_tiempoActual >= changeTimeTo_Flag.dateTime)
						{
							m_tiempoActual = changeTimeTo_Flag.dateTime;
							flag = true;
						}
						OnChanded(last3);
						if (flag)
						{
							break;
						}
					}
				}
				Save();
				yield return null;
			}
			if (m_Coroutine.ejecutandose)
			{
				m_Coroutine.Stop();
			}
		}

		private void OnChanded(DateTime last)
		{
			if (!m_firstLoaded)
			{
				m_firstLoaded = true;
				this.onfirstLoad?.Invoke(this);
				this.onfirstLoad = null;
			}
			this.justChanged?.Invoke(this);
			this.changed?.Invoke(last, m_tiempoActual, this);
		}

		private void Save()
		{
			IJsonMemoryNode node = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("Time", crear: true);
			node.AddData("Year", m_tiempoActual.Year);
			node.AddData("Mes", m_tiempoActual.Month);
			node.AddData("Day", m_tiempoActual.Day);
			node.AddData("Hora", m_tiempoActual.Hour);
			node.AddData("Minutos", m_tiempoActual.Minute);
		}

		protected override void Initiating()
		{
			base.Initiating();
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			Load();
			OnChanded(m_tiempoActual);
			GlobalSingletonV2<MemoriaJson>.instance.justLoadedFromDisk -= Instance_justLoadedFromDisk;
			GlobalSingletonV2<MemoriaJson>.instance.justLoadedFromDisk += Instance_justLoadedFromDisk;
		}

		private void Instance_justLoadedFromDisk(MemoriaJson obj)
		{
			Load();
		}

		private void Load()
		{
			IJsonMemoryNode node = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("Time", crear: true);
			int value = node.FindDataInt("Year", 1);
			int value2 = node.FindDataInt("Mes", 1);
			int value3 = node.FindDataInt("Day", 1);
			int value4 = node.FindDataInt("Hora", 0);
			int value5 = node.FindDataInt("Minutos", 0);
			value = Mathf.Clamp(value, 1000, 9000);
			value2 = Mathf.Clamp(value2, 1, 12);
			value3 = Mathf.Clamp(value3, 1, DateTime.DaysInMonth(value, value2));
			value4 = Mathf.Clamp(value4, 0, 23);
			value5 = Mathf.Clamp(value5, 0, 59);
			m_tiempoActual = new DateTime(value, value2, value3, value4, value5, 0);
			int value6 = node.FindDataInt("InitialYear", 1);
			int value7 = node.FindDataInt("InitialMes", 1);
			int value8 = node.FindDataInt("InitialDay", 1);
			int value9 = node.FindDataInt("InitialHora", 0);
			int value10 = node.FindDataInt("InitialMinutos", 0);
			value6 = Mathf.Clamp(value6, 1000, 9000);
			value7 = Mathf.Clamp(value7, 1, 12);
			value8 = Mathf.Clamp(value8, 1, DateTime.DaysInMonth(value6, value7));
			value9 = Mathf.Clamp(value9, 0, 23);
			value10 = Mathf.Clamp(value10, 0, 59);
			m_initialTiempo = new DateTime(value6, value7, value8, value9, value10, 0);
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				m_Coroutine = new CoroutineCapsuleGeneric<TiempoDeJuego>(this);
			}
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			m_Coroutine?.Destroy();
		}

		private void Update()
		{
			if (Application.isEditor)
			{
				m_tiempoActualDebug = m_tiempoActual.ToString();
				m_tiempoInicialDebug = m_initialTiempo.ToString();
			}
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				confirmar = true,
				text = "Cambiar Tiempo De Juego",
				editorTimeVisible = false
			};
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			ChangeTimeTo();
		}

		private void OnEnable()
		{
			this.onEnabled?.Invoke(this);
		}

		private void OnDisable()
		{
			this.onDisabled?.Invoke(this);
		}

		private void Start()
		{
			this.staring?.Invoke(this);
			m_isStared = true;
			this.justStared?.Invoke(this);
			this.justStared = null;
			this.stared?.Invoke(this);
			this.stared = null;
		}

		public void ManualStart()
		{
			Start();
		}

		bool IComponentEnabable.isActiveAndEnabled => base.isActiveAndEnabled;
	}
}
