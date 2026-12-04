using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Productos.Juegos.Reception.Scripts.Genetica.Globales;
using Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Tiempo;
using TValleCustomClases;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Genetica.Eventos
{
	[Obsolete("Now on, ther will be only a single pool", true)]
	public class PiscinasDeEventosDeEntrevista : Singleton<PiscinasDeEventosDeEntrevista>
	{
		[Serializable]
		public class OverridePiscinaUsada
		{
			public bool @override;

			public string eventIDToUse;
		}

		[Serializable]
		public sealed class Dictionary : SerializableDictionary<string, PiscinaDeNpcsManager>
		{
		}

		public const string InitialLevelID = "InitialLvl";

		public const string LastLevelID = "LastLvl";

		public const string ruta = "root/Eventos/Entrevistas/Piscinas/";

		public bool usarNiveles = true;

		[Obsolete("", true)]
		public OverridePiscinaUsada overridePiscinaUsada = new OverridePiscinaUsada();

		[SerializeField]
		private Dictionary m_paresV2 = new Dictionary();

		[SerializeField]
		private bool m_overrideNivel;

		[SerializeField]
		private int m_overridingNivel;

		[Range(0f, 0.99f)]
		[SerializeField]
		private float m_overridingSubNivel;

		private bool m_estaReasignando;

		private Dictionary<string, string> m_copiaDeAsignaciones;

		private static Dictionary<string, PiscinaDeNpcsManager> m_PiscinaDeEventoTemp = new Dictionary<string, PiscinaDeNpcsManager>();

		public IReadOnlyDictionary<string, PiscinaDeNpcsManager> pares => m_paresV2;

		public event Action<int> leveledUp;

		public static int GetNivelInicial()
		{
			if (SingletonV2<MemoriaJson>.IsInScene)
			{
				return (GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("InitialLvl", crear: true)?.FindDataInt("InitialLvl", 0)).GetValueOrDefault();
			}
			return 0;
		}

		public static void SetNivelInicial(int nivel)
		{
			GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("InitialLvl", crear: true)?.AddData("InitialLvl", nivel);
		}

		public int GetNivelTotal()
		{
			int result = 1 + Singleton<NPCsFinalesEsperandoPiscina>.instance.GetNivel() + GetNivelInicial();
			if (m_overrideNivel)
			{
				return m_overridingNivel;
			}
			return result;
		}

		public int GetNivelIgnorandoInicial()
		{
			int result = 1 + Singleton<NPCsFinalesEsperandoPiscina>.instance.GetNivel();
			if (m_overrideNivel)
			{
				return m_overridingNivel;
			}
			return result;
		}

		public int GetNivelTotalClamped()
		{
			return Mathf.Clamp(GetNivelTotal(), 1, 10);
		}

		protected override void Initiating()
		{
			base.Initiating();
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				Instance_firstLoad(Singleton<TiempoDeJuego>.instance);
			}
		}

		private void Instance_firstLoad(TiempoDeJuego obj)
		{
			Debug.Log("Remiendo Arreglar: la parte de single interview mode NO deberia estar aca", this);
			foreach (EventoDiario eventosDiario in Singleton<HorariosNormalesDeEntrevistas>.instance.eventosDiarios)
			{
				if (PlayerPrefs.GetInt("ModoDeJuego", 0) == 0)
				{
					eventosDiario.subMsg = LvLMsg;
					continue;
				}
				eventosDiario.subMsg = (Evento e) => PlayerPrefs.GetString("SingleModelSelected");
				eventosDiario.mainMsg = (Evento e) => "Single Interview Mode";
			}
		}

		protected override void Awaking()
		{
			base.Awaking();
			esGlobal = false;
		}

		private void Start()
		{
			Singleton<NPCsFinalesEsperandoPiscina>.instance.poolLeveledUp += Instance_leveledUp;
			CheckLeveledUp();
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			if (Singleton<NPCsFinalesEsperandoPiscina>.IsInScene)
			{
				Singleton<NPCsFinalesEsperandoPiscina>.instance.poolLeveledUp -= Instance_leveledUp;
			}
		}

		private void Instance_leveledUp()
		{
			CheckLeveledUp();
		}

		public void CheckLeveledUp()
		{
			IJsonMemoryNode node = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("LastLvl", crear: true);
			int num = node.FindDataInt("LastLvl", 0);
			int nivelTotal = GetNivelTotal();
			if (nivelTotal != num)
			{
				try
				{
					this.leveledUp?.Invoke(nivelTotal);
				}
				finally
				{
					node.AddData("LastLvl", nivelTotal);
				}
			}
		}

		private string LvLMsg(Evento e)
		{
			return "lvl: " + GetNivelIgnorandoInicial();
		}

		[Obsolete("usar  ClearPares() o BorrarMemoria()", true)]
		public void BorrarPares()
		{
			throw new NotSupportedException();
		}

		public void ReasignacionDePiscinasAEventos(bool puedeInstanciarNuevasPiscinasManagers)
		{
			m_estaReasignando = true;
			try
			{
				if (!Singleton<HorariosNormalesDeEntrevistas>.IsInScene)
				{
					throw new InvalidOperationException("Se necesita singleton " + typeof(HorariosNormalesDeEntrevistas).Name);
				}
				HorariosNormalesDeEntrevistas horariosNormalesDeEntrevistas = Singleton<HorariosNormalesDeEntrevistas>.instance;
				if (!horariosNormalesDeEntrevistas.isAwaken)
				{
					horariosNormalesDeEntrevistas.ManualAwake();
				}
				int nivelTotal = GetNivelTotal();
				int num = ((!usarNiveles) ? horariosNormalesDeEntrevistas.eventosDeEntrevistas.Count : ReglasDeHorariosSegunNivel.GetCantidadDePiscinasNecesarias(nivelTotal));
				if (!puedeInstanciarNuevasPiscinasManagers && num > Singleton<PiscinasDeNPCs>.instance.cantidadInstanciadas)
				{
					throw new InvalidOperationException();
				}
				m_copiaDeAsignaciones = m_paresV2.ToDictionary((KeyValuePair<string, PiscinaDeNpcsManager> p) => p.Key, (KeyValuePair<string, PiscinaDeNpcsManager> p) => p.Value.ID);
				BorrarTodasAsignaciones();
				for (int num2 = 0; num2 < num; num2++)
				{
					EventoDiarioHorario eventoDiarioHorario = horariosNormalesDeEntrevistas.ObtenerEntrevistaSegunGrupoIndex(num2);
					string value2;
					PiscinaDeNpcsManager value = ((!m_copiaDeAsignaciones.TryGetValue(eventoDiarioHorario.id, out value2)) ? Singleton<PiscinasDeNPCs>.instance.CrearNuevaPiscina(10) : Singleton<PiscinasDeNPCs>.instance.LoadOrCreatePiscina(value2, 10));
					m_PiscinaDeEventoTemp.Add(eventoDiarioHorario.id, value);
				}
				horariosNormalesDeEntrevistas.SortEventos();
				for (int num3 = 0; num3 < horariosNormalesDeEntrevistas.eventosDeEntrevistas.Count; num3++)
				{
					EventoDiarioHorario eventoDiarioHorario2 = horariosNormalesDeEntrevistas.eventosDeEntrevistas[num3];
					if (usarNiveles)
					{
						eventoDiarioHorario2 = horariosNormalesDeEntrevistas.ObtenerEntrevistaEventoSegunNivel(nivelTotal, eventoDiarioHorario2);
					}
					if (!EventoEstaAsignadoAPiscina(eventoDiarioHorario2, out var _))
					{
						PiscinaDeNpcsManager piscina2 = m_PiscinaDeEventoTemp[eventoDiarioHorario2.id];
						AsignarPiscinaAEvento(eventoDiarioHorario2, piscina2);
					}
				}
				if (pares.Count != num)
				{
					Debug.LogError("Cantidad de pares es: " + pares.Count + " pero deberia ser " + num);
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("ERROR: ReorganizarTodas", this);
				throw ex;
			}
			finally
			{
				m_copiaDeAsignaciones.Clear();
				m_estaReasignando = false;
				m_PiscinaDeEventoTemp.Clear();
			}
		}

		public bool EventoEstaAsignadoAPiscina(Evento evento, out PiscinaDeNpcsManager piscina)
		{
			try
			{
				if (m_paresV2.TryGetValue(evento.id, out piscina) && piscina != null && piscina.NPCsSonValidos())
				{
					EscribirPiscinaAEventoEnMemoriaV2(evento, piscina);
					if (piscina.name != evento.nombre)
					{
						piscina.name = evento.nombre;
					}
					return piscina;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			try
			{
				m_paresV2.Remove(evento.id);
			}
			catch (Exception ex2)
			{
				throw ex2;
			}
			string text = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("root/Eventos/Entrevistas/Piscinas/")?.FindData(evento.id);
			if (text != null && Guid.TryParse(text, out var result))
			{
				piscina = Singleton<PiscinasDeNPCs>.instance.ObtenerOrLoadOrCreatePiscina(result, 10);
				if (piscina.ID != text)
				{
					throw new InvalidOperationException("ID de piscina no son los mismos");
				}
				m_paresV2.Add(evento.id, piscina);
				if (piscina.name != evento.nombre)
				{
					piscina.name = evento.nombre;
				}
				return true;
			}
			piscina = null;
			return false;
		}

		public string ParcePiscinaIDToEventoID(string piscinaID)
		{
			string text = ObtenerEventoIdDePiscina(piscinaID);
			if (string.IsNullOrWhiteSpace(text))
			{
				return piscinaID;
			}
			return text;
		}

		public string ObtenerEventoIdDePiscina(string piscinaID)
		{
			foreach (KeyValuePair<string, PiscinaDeNpcsManager> pare in pares)
			{
				if (pare.Value.ID == piscinaID)
				{
					return pare.Key;
				}
			}
			if (m_estaReasignando)
			{
				foreach (KeyValuePair<string, string> copiaDeAsignacione in m_copiaDeAsignaciones)
				{
					if (copiaDeAsignacione.Value == piscinaID)
					{
						return copiaDeAsignacione.Key;
					}
				}
			}
			Debug.LogWarning("No se encontro evento id de piscina " + piscinaID);
			return null;
		}

		public string ObtenerEventoIdDePiscina(PiscinaDeNpcsManager piscina)
		{
			foreach (KeyValuePair<string, PiscinaDeNpcsManager> pare in pares)
			{
				if (pare.Value == piscina)
				{
					return pare.Key;
				}
			}
			return null;
		}

		public void AsignarPiscinaAEvento(Evento evento, PiscinaDeNpcsManager piscina)
		{
			if (m_paresV2.ContainsKey(evento.id))
			{
				throw new InvalidOperationException();
			}
			if (!piscina.NPCsSonValidos())
			{
				Debug.LogError("Piscina: " + piscina?.ID + ". no es valida, se ignorara y borrara ", this);
				BorrarAsignacion(evento);
				Singleton<PiscinasDeNPCs>.instance.BorrarCompletamentePiscina(piscina);
				piscina = Singleton<PiscinasDeNPCs>.instance.CrearNuevaPiscina(10);
			}
			if (piscina.name != evento.nombre)
			{
				piscina.name = evento.nombre;
			}
			EscribirPiscinaAEventoEnMemoriaV2(evento, piscina);
			m_paresV2.Add(evento.id, piscina);
		}

		public void BorrarAsignacion(Evento evento)
		{
			m_paresV2.Remove(evento.id);
			BorrarPiscinaAEventoEnMemoriaV2(evento);
		}

		public void BorrarTodasAsignaciones()
		{
			ClearParesV2();
			BorrarMemoriaV2();
		}

		public PiscinaDeNpcsManager ObtenerPiscinaDeCurrentEvento()
		{
			EventoDiarioHorario currentEvento;
			return ObtenerPiscinaDeCurrentEvento(out currentEvento);
		}

		public void LoadAllPares()
		{
			if (!Singleton<HorariosNormalesDeEntrevistas>.IsInScene)
			{
				throw new InvalidOperationException("Se necesita singleton " + typeof(HorariosNormalesDeEntrevistas).Name);
			}
			HorariosNormalesDeEntrevistas horariosNormalesDeEntrevistas = Singleton<HorariosNormalesDeEntrevistas>.instance;
			List<EventoDiarioHorario> list = new List<EventoDiarioHorario>();
			if (!usarNiveles)
			{
				horariosNormalesDeEntrevistas.LoadAllEventos(list);
			}
			else
			{
				horariosNormalesDeEntrevistas.LoadAllEventos(GetNivelTotal(), list);
			}
			for (int i = 0; i < list.Count; i++)
			{
				EventoDiarioHorario eventoDiarioHorario = list[i];
				if (!EventoEstaAsignadoAPiscina(eventoDiarioHorario, out var _))
				{
					Debug.LogWarning("Evento: " + eventoDiarioHorario.id + " no tiene piscina asignada", this);
				}
			}
		}

		public PiscinaDeNpcsManager ObtenerPiscinaDeCurrentEvento(out EventoDiarioHorario currentEvento)
		{
			if (!Singleton<HorariosNormalesDeEntrevistas>.IsInScene)
			{
				throw new InvalidOperationException("Se necesita singleton " + typeof(HorariosNormalesDeEntrevistas).Name);
			}
			HorariosNormalesDeEntrevistas horariosNormalesDeEntrevistas = Singleton<HorariosNormalesDeEntrevistas>.instance;
			if (!usarNiveles)
			{
				currentEvento = horariosNormalesDeEntrevistas.ObtenerCurrentEntrevistaEvento();
			}
			else
			{
				currentEvento = horariosNormalesDeEntrevistas.ObtenerCurrentEntrevistaEvento(GetNivelTotal());
			}
			if (currentEvento == null)
			{
				return null;
			}
			if (EventoEstaAsignadoAPiscina(currentEvento, out var piscina))
			{
				return piscina;
			}
			piscina = Singleton<PiscinasDeNPCs>.instance.CrearNuevaPiscina(10);
			AsignarPiscinaAEvento(currentEvento, piscina);
			return piscina;
		}

		private void EscribirPiscinaAEventoEnMemoriaV2(Evento e, PiscinaDeNpcsManager piscina)
		{
			GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Eventos/Entrevistas/Piscinas/").AddData(e.id, piscina.ID);
		}

		private void BorrarPiscinaAEventoEnMemoriaV2(Evento e)
		{
			GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Eventos/Entrevistas/Piscinas/").RemoverData(e.id);
		}

		public void ClearParesV2()
		{
			m_paresV2.Clear();
		}

		public void BorrarMemoriaV2()
		{
			GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Eventos/Entrevistas/Piscinas/").ClearData();
		}
	}
}
