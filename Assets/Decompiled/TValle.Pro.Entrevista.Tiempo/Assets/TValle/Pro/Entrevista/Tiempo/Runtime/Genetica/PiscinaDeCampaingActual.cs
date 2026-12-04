using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Productos.Juegos.Reception.Scripts.Genetica.Globales;
using Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Tiempo;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Tiempo.Runtime.Genetica
{
	public class PiscinaDeCampaingActual : Singleton<PiscinaDeCampaingActual>, IEnumerable<ISujetoIdentificableNpc>, IEnumerable
	{
		public const string pool = "Pool";

		[ReadOnlyUI]
		[SerializeField]
		private PiscinaDeNpcsManager m_pool;

		[SerializeField]
		private StringKeyFloatValueDictionary m_flagScoreAparienciaCurrentFemaleV2 = new StringKeyFloatValueDictionary();

		[SerializeField]
		private StringKeyFloatValueDictionary m_flagScorePersonalidadCurrentFemaleV2 = new StringKeyFloatValueDictionary();

		public int Count => m_pool.count;

		public StringKeyFloatValueDictionary flagScoreAparienciaCurrentFemaleV2 => m_flagScoreAparienciaCurrentFemaleV2;

		public StringKeyFloatValueDictionary flagScorePersonalidadCurrentFemaleV2 => m_flagScorePersonalidadCurrentFemaleV2;

		private IEnumerator<ISujetoIdentificableNpc> Enumerator()
		{
			foreach (UnityEngine.Object sujeto in m_pool.piscina.sujetos)
			{
				yield return sujeto as ISujetoIdentificableNpc;
			}
		}

		IEnumerator<ISujetoIdentificableNpc> IEnumerable<ISujetoIdentificableNpc>.GetEnumerator()
		{
			return Enumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return Enumerator();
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
		}

		protected override void Awaking()
		{
			base.Awaking();
			esGlobal = false;
		}

		private void Start()
		{
			CampaingExiste();
			if (!Singleton<HorariosNormalesDeEntrevistas>.IsInScene)
			{
				throw new InvalidOperationException("Se necesita singleton " + typeof(HorariosNormalesDeEntrevistas).Name);
			}
			HorariosNormalesDeEntrevistas horariosNormalesDeEntrevistas = Singleton<HorariosNormalesDeEntrevistas>.instance;
			for (int i = 0; i < horariosNormalesDeEntrevistas.eventosDeEntrevistas.Count; i++)
			{
				horariosNormalesDeEntrevistas.eventosDeEntrevistas[i].ended += Entrevista_ended;
			}
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			if (Singleton<HorariosNormalesDeEntrevistas>.IsInScene)
			{
				HorariosNormalesDeEntrevistas horariosNormalesDeEntrevistas = Singleton<HorariosNormalesDeEntrevistas>.instance;
				for (int i = 0; i < horariosNormalesDeEntrevistas.eventosDeEntrevistas.Count; i++)
				{
					horariosNormalesDeEntrevistas.eventosDeEntrevistas[i].ended -= Entrevista_ended;
				}
			}
		}

		private void Entrevista_ended(Evento obj)
		{
		}

		public bool CampaingExisteEnMemoria()
		{
			string piscinaIDEnMemoria;
			return CampaingExisteEnMemoria(out piscinaIDEnMemoria);
		}

		private bool CampaingExisteEnMemoria(out string piscinaIDEnMemoria)
		{
			IJsonMemoryNode node = GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Campaing/");
			piscinaIDEnMemoria = node.FindData("Pool", null);
			return !string.IsNullOrWhiteSpace(piscinaIDEnMemoria);
		}

		public bool CampaingExiste()
		{
			if (!CampaingExisteEnMemoria(out var piscinaIDEnMemoria))
			{
				ClearCampaing();
				return false;
			}
			if (!Guid.TryParse(piscinaIDEnMemoria, out var result))
			{
				Debug.LogError("no se pudo comvertir id de picina " + piscinaIDEnMemoria + " a Guid", this);
				EndCampaing();
				return false;
			}
			PiscinaDeNpcsManager piscinaDeNpcsManager = Singleton<PiscinasDeNPCs>.instance[result];
			if (piscinaDeNpcsManager == null)
			{
				Debug.LogError("pool en manager no se cargo, se finalizara la campaña para evitar errores", this);
				ClearCampaing();
				return false;
			}
			if (m_pool != null && piscinaDeNpcsManager != m_pool)
			{
				Debug.LogError("pool en manager diferente a piscina actual", this);
				Singleton<PiscinasDeNPCs>.instance.BorrarCompletamentePiscina(m_pool);
			}
			m_pool = piscinaDeNpcsManager;
			if (m_pool.ID != piscinaIDEnMemoria)
			{
				Debug.LogError("campaña en moeria es diferente a la actual", this);
				GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Campaing/").AddData("Pool", m_pool.ID);
			}
			return true;
		}

		public void RemoveHiredNPCIDFromPoolMem(string hiredNPCID)
		{
			if (m_pool != null)
			{
				m_pool.RemoverNPCDeEstaPool(hiredNPCID);
			}
		}

		public void StartCampaing(int cantidadDeSujetos)
		{
			if (CampaingExiste())
			{
				throw new InvalidOperationException("Primero se debe finalizar la campaña pasada");
			}
			m_pool = Singleton<PiscinasDeNPCs>.instance.CrearNuevaPiscina(cantidadDeSujetos);
			GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Campaing/").AddData("Pool", m_pool.ID);
		}

		public void EndCampaing()
		{
			ClearCampaing();
		}

		public void ClearCampaing()
		{
			if (m_pool != null)
			{
				Singleton<PiscinasDeNPCs>.instance.BorrarCompletamentePiscina(m_pool);
			}
			m_pool = null;
			GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep("root/Campaing/").ClearData();
		}

		public PiscinaDeNpcsManager ObtenerPiscinaDeCurrentEvento(bool forzar)
		{
			if (forzar)
			{
				_ = m_pool == null;
			}
			return m_pool;
		}

		public PiscinaDeNpcsManager ObtenerPiscinaDeCurrentEvento(bool forzar, out EventoDiarioHorario currentEvento)
		{
			if (!Singleton<HorariosNormalesDeEntrevistas>.IsInScene)
			{
				throw new InvalidOperationException("Se necesita singleton " + typeof(HorariosNormalesDeEntrevistas).Name);
			}
			HorariosNormalesDeEntrevistas horariosNormalesDeEntrevistas = Singleton<HorariosNormalesDeEntrevistas>.instance;
			currentEvento = horariosNormalesDeEntrevistas.ObtenerCurrentEntrevistaEvento();
			if (currentEvento == null)
			{
				return null;
			}
			return ObtenerPiscinaDeCurrentEvento(forzar);
		}

		public ISujetoIdentificableNpc ObtenerSujetoNonRated()
		{
			return m_pool.ObtenerSujetoNonRated();
		}

		public void Reproducir()
		{
			m_pool.Reproducir();
		}

		public void SetFemaleAsInterviewed(Guid id)
		{
			if (!CampaingExiste())
			{
				Debug.LogError("No se pudo entrevistar Char: " + id.ToString() + ", por que no se esta llevando a cabo ninguna campaña", this);
				return;
			}
			ISujetoIdentificableNpc sujetoIdentificableNpc = m_pool.Obtener(id);
			if (sujetoIdentificableNpc == null)
			{
				Debug.LogError("No se pudo entrevistar Char: " + id.ToString() + ", por q este no pertenece al piscina manager: " + m_pool.ID, this);
			}
			else
			{
				m_pool.FlagSujetoComoInterviewed(sujetoIdentificableNpc);
			}
		}

		public void SetFemaleRate(Guid id)
		{
			if (m_flagScoreAparienciaCurrentFemaleV2.Count == 0 || m_flagScorePersonalidadCurrentFemaleV2.Count == 0)
			{
				Debug.LogError("Score esta incompleto", this);
				return;
			}
			if (!CampaingExiste())
			{
				Debug.LogError("No se pudo calificar Char: " + id.ToString() + ", por que no se esta llevando a cabo ninguna campaña", this);
				return;
			}
			try
			{
				ISujetoIdentificableNpc sujetoIdentificableNpc = m_pool.Obtener(id);
				if (sujetoIdentificableNpc == null)
				{
					Debug.LogError("No se pudo calificar Char: " + id.ToString() + ", por q este no pertenece al piscina manager: " + m_pool.ID, this);
					return;
				}
				if (sujetoIdentificableNpc.aparienciaFisica != null)
				{
					bool flag = true;
					foreach (KeyValuePair<string, float> item in m_flagScoreAparienciaCurrentFemaleV2)
					{
						if (sujetoIdentificableNpc.aparienciaFisica.conjuntoPorNombre.TryGetValue(item.Key, out var value))
						{
							value.fitnes = item.Value;
							if (item.Value > 0f)
							{
								flag = false;
							}
						}
						else
						{
							Debug.LogWarning("No se encontro conjunto de apariencia con nombre: " + item.Key);
						}
					}
					if (flag)
					{
						Debug.LogWarning("TODOS LOS SLIDER DE APARIENCIA FISICA FUERON CALIFICADOS CON ZERO", this);
					}
				}
				if (sujetoIdentificableNpc.personalidad != null)
				{
					bool flag2 = true;
					foreach (KeyValuePair<string, float> item2 in m_flagScorePersonalidadCurrentFemaleV2)
					{
						if (sujetoIdentificableNpc.personalidad.conjuntoPorNombre.TryGetValue(item2.Key, out var value2))
						{
							value2.fitnes = item2.Value;
							if (item2.Value > 0f)
							{
								flag2 = false;
							}
						}
						else
						{
							Debug.LogWarning("No se encontro conjunto de personalidad con nombre: " + item2.Key);
						}
					}
					if (flag2)
					{
						Debug.LogWarning("TODOS LOS SLIDER DE PERSONALIDAD FISICA FUERON CALIFICADOS CON ZERO", this);
					}
				}
				m_pool.FlagSujetoComoRated(sujetoIdentificableNpc);
			}
			finally
			{
				m_flagScoreAparienciaCurrentFemaleV2.Clear();
				m_flagScorePersonalidadCurrentFemaleV2.Clear();
			}
		}
	}
}
