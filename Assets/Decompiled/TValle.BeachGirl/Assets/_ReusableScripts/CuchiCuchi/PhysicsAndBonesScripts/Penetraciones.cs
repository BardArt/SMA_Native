using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Holes;
using Assets._ReusableScripts.CuchiCuchi.Penes;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public class Penetraciones
	{
		public delegate void PartPenetrationHandler(PenisPart parte, PenisPartHit hit, Penetraciones penetracionesChecker);

		public delegate void PartTryingPenetrationHandler(TryPenetrationArgs args, PenisPart parte, PenisPartHit hit, Penetraciones penetracionesChecker);

		public delegate void Check(Penetraciones penetracionesChecker, bool penesDetectados);

		public delegate void PenisPenetrationHandler(IPeneConPartes pene, Penetraciones penetracionesChecker);

		public delegate void PenisTryingPenetrationHandler(TryPenetrationArgs args, IPeneConPartes pene, Penetraciones penetracionesChecker);

		public class TryPenetrationArgs
		{
			private bool m_aceptPenetration = true;

			public bool aceptPenetration => m_aceptPenetration;

			public int cantidadDePartesIntentando { get; set; }

			public void DenyPenetration()
			{
				m_aceptPenetration = false;
			}

			public void Reset()
			{
				cantidadDePartesIntentando = 0;
				m_aceptPenetration = true;
			}
		}

		[Serializable]
		public class Config
		{
			public bool activarHelpler = true;

			public bool puedeActivarHelplerSiMaxProfVirtualAlcanzada = true;

			public bool puedePenetrarSiMaxProfVirtualAlcanzada;

			[Range(0f, 1f)]
			public float holeProfundidadParaHelper = 0.333f;
		}

		private TryPenetrationArgs m_args = new TryPenetrationArgs();

		public readonly Config config;

		private Func<float> m_aperturaMinGetter;

		private ForcedFixedUpdateId m_OverridingTrayectosId;

		private IReadOnlyList<(Vector3 start, Vector3 end, float radius)> m_OverridingTrayectos;

		private PenetradorHits m_currentHits = new PenetradorHits();

		private ForcedFixedUpdateId m_FixedUpdateId;

		private CalculadorDePenetracion m_CalculadorDePenetracion;

		private BoneStretchedChain m_hole;

		private HolePointsDataCollector m_dataCollector;

		private List<PenisPart> m_ayudandoPartes = new List<PenisPart>();

		private List<RaycastHit> m_ayudandoPartesHits = new List<RaycastHit>();

		private List<IPeneConPartes> m_currentPenes = new List<IPeneConPartes>();

		private List<IPeneConPartes> m_lastPenes = new List<IPeneConPartes>();

		private HashSet<PenisPart> m_lastPartes = new HashSet<PenisPart>();

		private HashSet<PenisPart> m_failingPartes = new HashSet<PenisPart>();

		public bool isDebug { get; set; }

		public bool isPenetratedByAny => m_currentHits.hayHits;

		private CalculadorDePenetracion calculadorDePenetracion => m_CalculadorDePenetracion;

		public BoneStretchedChain hole => m_hole;

		public HolePointsDataCollector dataCollector => m_dataCollector;

		public PenetradorHits currentHits => m_currentHits;

		public bool flagedToCleanPenetrations { get; set; }

		public event Check chekingPenetraciones;

		public event Check checkedPenetraciones;

		public event PenisTryingPenetrationHandler peneTryingPenetration;

		public event PenisPenetrationHandler peneEnter;

		public event PenisPenetrationHandler peneStay;

		public event PenisPenetrationHandler peneOut;

		public event PartTryingPenetrationHandler tryingPenetration;

		public event PartPenetrationHandler onPenetrationEnter;

		public event PartPenetrationHandler onPenetrationStay;

		public event PartPenetrationHandler onPenetrationOut;

		public event Action<PenetradorHits, BoneStretchedChain> onPenetrationUpdate;

		public Penetraciones(Config config, BoneStretchedChain hole, CalculadorDePenetracion calculadorDePenetracion, Func<float> aperturaMinGetter)
		{
			if (hole == null)
			{
				throw new ArgumentNullException("hole", "hole null reference.");
			}
			if (config == null)
			{
				throw new ArgumentNullException("config", "config null reference.");
			}
			this.config = config;
			m_CalculadorDePenetracion = calculadorDePenetracion;
			m_hole = hole;
			m_dataCollector = m_hole.GetComponentNotNull<HolePointsDataCollector>();
			m_aperturaMinGetter = aperturaMinGetter;
			m_hole.onDisabled += M_hole_onDisabled;
		}

		private void M_hole_onDisabled(object obj)
		{
			flagedToCleanPenetrations = true;
			CheckPenetraciones(hayPenes: false);
		}

		public IPene PeneCercano()
		{
			Penetrador penetrador = currentHits?.primero?.penis;
			if (penetrador != null)
			{
				return penetrador;
			}
			if (m_CalculadorDePenetracion.TryEncontrarCercano(out var pene) && pene != null)
			{
				return pene;
			}
			return null;
		}

		public void UpdatePenetrationState()
		{
			if (m_FixedUpdateId.IsCurrent())
			{
				return;
			}
			m_FixedUpdateId = ForcedFixedUpdateId.current;
			m_CalculadorDePenetracion.rayConfig.ancho = m_aperturaMinGetter();
			OnPenetrationUpdate();
			bool hayPenes;
			if (m_OverridingTrayectos == null)
			{
				hayPenes = m_CalculadorDePenetracion.TryCast(m_currentHits);
			}
			else
			{
				if (m_OverridingTrayectosId != m_FixedUpdateId)
				{
					Debug.LogError("trayectos son viejos y no fueron actualizados");
				}
				hayPenes = m_CalculadorDePenetracion.TryCastMultipleTrayecto(m_OverridingTrayectos, m_currentHits);
			}
			CheckPenetraciones(hayPenes);
			HelpPenetraciones();
		}

		public void SetMultipleTrayectoCalculadorDePenetracion(IReadOnlyList<(Vector3 start, Vector3 end, float radius)> overridingTrayectos)
		{
			m_OverridingTrayectosId = ForcedFixedUpdateId.current;
			m_OverridingTrayectos = overridingTrayectos;
		}

		private void HelpPenetraciones()
		{
			if (!config.activarHelpler || (!config.puedeActivarHelplerSiMaxProfVirtualAlcanzada && hole.maximaProfundidadPhysicsAlcanzada))
			{
				return;
			}
			try
			{
				m_CalculadorDePenetracion.TryCastHelper(m_ayudandoPartes, m_ayudandoPartesHits, config.holeProfundidadParaHelper, out var distancia);
				for (int i = 0; i < m_ayudandoPartes.Count; i++)
				{
					OnParteDetectadaPorHelper(m_ayudandoPartes[i], m_ayudandoPartesHits[i], distancia);
				}
			}
			finally
			{
				m_ayudandoPartesHits.Clear();
				m_ayudandoPartes.Clear();
			}
		}

		private static bool PeneAcabaDeEntrar(IPeneConPartes pene, List<IPeneConPartes> lastPenes)
		{
			return !lastPenes.Contains(pene);
		}

		private bool AceptaPenetracion(IPeneConPartes item, PenetradorHits currentParts)
		{
			TryPenetrationArgs args = m_args;
			args.cantidadDePartesIntentando = currentParts.cantidadRealDeHitsContraPartes;
			try
			{
				PenisPart puntaParte = item.puntaParte;
				if (!currentParts.ContainsKey(puntaParte))
				{
					args.DenyPenetration();
					return false;
				}
				if (item is IPeneIntentadorDePenetracion peneIntentadorDePenetracion)
				{
					int id = UpdateAutoId.current.id;
					peneIntentadorDePenetracion.DeclararIntentando(m_hole, id);
					if (!peneIntentadorDePenetracion.Closest(m_hole))
					{
						args.DenyPenetration();
						return false;
					}
				}
				OnPenisTryingPenetration(item, args);
				return args.aceptPenetration;
			}
			finally
			{
				args.Reset();
			}
		}

		private void CheckPenetraciones(bool hayPenes)
		{
			this.chekingPenetraciones?.Invoke(this, hayPenes);
			PenetradorHits penetradorHits = m_currentHits;
			penetradorHits.ObtenerPenes(m_currentPenes);
			try
			{
				if (flagedToCleanPenetrations)
				{
					hayPenes = false;
					penetradorHits.Clear();
					for (int i = 0; i < m_currentPenes.Count; i++)
					{
						m_currentPenes[i].ShrinkToRoot();
					}
					m_currentPenes.Clear();
				}
				if (hayPenes)
				{
					for (int num = m_currentPenes.Count - 1; num >= 0; num--)
					{
						IPeneConPartes peneConPartes = m_currentPenes[num];
						if (PeneAcabaDeEntrar(peneConPartes, m_lastPenes))
						{
							if (!AceptaPenetracion(peneConPartes, penetradorHits))
							{
								penetradorHits.Remove(peneConPartes);
								m_currentPenes.RemoveAt(num);
							}
							else
							{
								OnPenisEnter(peneConPartes);
							}
						}
						else
						{
							OnPenisStay(peneConPartes);
						}
					}
					foreach (KeyValuePair<PenisPart, PenisPartHit> item in penetradorHits.diccEnumerable)
					{
						PenisPart key = item.Key;
						TryPenetrationArgs args = m_args;
						if (!m_lastPartes.Contains(key))
						{
							OnPartTryingPenetration(item.Value, m_args);
							if (!args.aceptPenetration)
							{
								m_failingPartes.Add(key);
							}
						}
						args.Reset();
					}
					if (m_failingPartes.Count > 0)
					{
						foreach (PenisPart failingParte in m_failingPartes)
						{
							penetradorHits.Remove(failingParte);
						}
					}
					foreach (KeyValuePair<PenisPart, PenisPartHit> item2 in penetradorHits.diccEnumerable)
					{
						PenisPart key2 = item2.Key;
						if (!m_lastPartes.Contains(key2))
						{
							OnPenetrationEnter(item2.Value);
						}
						else
						{
							OnPenetrationStay(item2.Value);
						}
					}
				}
				for (int j = 0; j < m_lastPenes.Count; j++)
				{
					IPeneConPartes peneConPartes2 = m_lastPenes[j];
					if (!peneConPartes2.isDestroyed && !m_currentPenes.Contains(peneConPartes2))
					{
						OnPenisExit(peneConPartes2);
					}
				}
				foreach (PenisPart lastParte in m_lastPartes)
				{
					if (!lastParte.isDestroyed && !penetradorHits.ContainsKey(lastParte))
					{
						OnPenetrationOutCallBacks(lastParte);
					}
				}
				foreach (PenisPart lastParte2 in m_lastPartes)
				{
					if (!lastParte2.isDestroyed && !penetradorHits.ContainsKey(lastParte2))
					{
						OnPenetrationOutEvent(lastParte2);
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex);
				throw ex;
			}
			finally
			{
				flagedToCleanPenetrations = false;
				m_failingPartes.Clear();
				m_lastPartes.Clear();
				if (penetradorHits.count > 0)
				{
					foreach (KeyValuePair<PenisPart, PenisPartHit> item3 in penetradorHits.diccEnumerable)
					{
						m_lastPartes.Add(item3.Key);
					}
				}
				m_lastPenes.Clear();
				m_lastPenes.AddRange(m_currentPenes);
				this.checkedPenetraciones?.Invoke(this, hayPenes);
			}
		}

		protected void OnPenetrationUpdate()
		{
			this.onPenetrationUpdate?.Invoke(m_currentHits, m_hole);
		}

		protected void OnPenisTryingPenetration(IPeneConPartes penis, TryPenetrationArgs result)
		{
			if (isDebug)
			{
				Debug.Log("OnPenisTryingPenetration " + penis.name);
			}
			this.peneTryingPenetration?.Invoke(result, penis, this);
			((IPenisPenetratiosCallbacks)penis).TryingEnter(result, this);
		}

		protected void OnPenisEnter(IPeneConPartes penis)
		{
			if (isDebug)
			{
				Debug.Log("OnPenisEnter " + penis.name);
			}
			if (this.peneEnter != null)
			{
				this.peneEnter(penis, this);
			}
			((IPenisPenetratiosCallbacks)penis).OnEnter(this);
		}

		protected void OnPenisStay(IPeneConPartes penis)
		{
			if (isDebug)
			{
				Debug.Log("OnPenisStay " + penis.name);
			}
			if (this.peneStay != null)
			{
				this.peneStay(penis, this);
			}
			((IPenisPenetratiosCallbacks)penis).OnStay(this);
		}

		protected void OnPenisExit(IPeneConPartes penis)
		{
			if (isDebug)
			{
				Debug.Log("OnPenisExit " + penis.name);
			}
			this.peneOut?.Invoke(penis, this);
			((IPenisPenetratiosCallbacks)penis).OnExit(this);
		}

		protected void OnParteDetectadaPorHelper(PenisPart parte, RaycastHit hit, float largoDeRayo)
		{
			if (isDebug)
			{
				Debug.Log("OnPuntaDetectadaPorHelper " + parte.name);
			}
			((IPenisPartPenetratiosCallbacks)parte).OnHelperHit(hit, m_hole, largoDeRayo);
		}

		protected void OnPartTryingPenetration(PenisPartHit hit, TryPenetrationArgs result)
		{
			PenisPart penisPart = hit.penisPart;
			if (isDebug)
			{
				Debug.Log("TryingPenetration " + penisPart.physicBone.name);
			}
			if (!config.puedePenetrarSiMaxProfVirtualAlcanzada && !hit.penisPart.inside && hole.maximaProfundidadPhysicsAlcanzada)
			{
				result.DenyPenetration();
			}
			this.tryingPenetration?.Invoke(result, penisPart, hit, this);
			((IPenisPartPenetratiosCallbacks)penisPart).TryingEnter(result, hit, this);
		}

		protected void OnPenetrationEnter(PenisPartHit hit)
		{
			PenisPart penisPart = hit.penisPart;
			if (isDebug)
			{
				Debug.Log("OnPenetrationEnter " + penisPart.physicBone.name);
			}
			this.onPenetrationEnter?.Invoke(penisPart, hit, this);
			((IPenisPartPenetratiosCallbacks)penisPart).OnEnter(hit, this);
		}

		protected void OnPenetrationStay(PenisPartHit hit)
		{
			PenisPart penisPart = hit.penisPart;
			if (isDebug)
			{
				Debug.Log("OnPenetrationStay " + penisPart.physicBone.name);
			}
			this.onPenetrationStay?.Invoke(penisPart, hit, this);
			((IPenisPartPenetratiosCallbacks)penisPart).OnStay(hit, this);
		}

		protected void OnPenetrationOutCallBacks(PenisPart parte)
		{
			if (isDebug)
			{
				Debug.Log("OnPenetrationOutCallBacks " + parte.physicBone.name);
			}
			((IPenisPartPenetratiosCallbacks)parte).OnExit(this);
		}

		protected void OnPenetrationOutEvent(PenisPart parte)
		{
			if (isDebug)
			{
				Debug.Log("OnPenetrationOutEvent " + parte.physicBone.name);
			}
			this.onPenetrationOut?.Invoke(parte, null, this);
		}
	}
}
