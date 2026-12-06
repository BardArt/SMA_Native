using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.Skins.PhysicsScripts;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.Penes;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Penises;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public class PenisPart : CustomUpdatedMonobehaviour, IPenisPartPenetratiosCallbacks, IPenisPartPenetrationValidator, IHitSkinCollisionListener, IPeneParte
	{
		public class IgnorandoHolesCollisions
		{
			public bool debugLogInvokaciones;

			private Action<IgnorandoHolesCollisions> limpiarIgnoraciones;

			private PenisPart m_owner;

			private HashSet<BoneStretchedChain> m_ignorando = new HashSet<BoneStretchedChain>();

			private List<Collider> m_temp = new List<Collider>();

			public IgnorandoHolesCollisions(PenisPart owner)
			{
				if (owner == null)
				{
					throw new ArgumentNullException("owner", "owner null reference.");
				}
				m_owner = owner;
				limpiarIgnoraciones = LimpiarIgnoraciones;
			}

			[Obsolete("cancelar invokaciones buguea la estrada a un segundo hole", true)]
			public void CancelarIgnoracionesDelayed()
			{
				if (GlobalUpdater.instancia.CancelarInvocacionPorDelegado(limpiarIgnoraciones) && debugLogInvokaciones)
				{
					Debug.Log("Cancelacion de ignoracion a Sido ACEPTADA en: " + m_owner.name, m_owner);
				}
			}

			public void InvokarDeInmediato()
			{
				if (GlobalUpdater.instancia.InvokarDeInmediato(limpiarIgnoraciones) && debugLogInvokaciones)
				{
					Debug.Log("InvokarDeInmediato de ignoracion a Sido ACEPTADA en: " + m_owner.name, m_owner);
				}
			}

			public void LimpiarIgnoracionesDelayed()
			{
				InvokarDeInmediato();
				if (m_ignorando.Count != 0)
				{
					GlobalUpdater.instancia.Invokar(limpiarIgnoraciones, 0.1f, this);
				}
			}

			private static void LimpiarIgnoraciones(IgnorandoHolesCollisions ignorandoHolesCollisions)
			{
				if (ignorandoHolesCollisions.debugLogInvokaciones)
				{
					Debug.Log("limpiando Ignoraciones INVOKANDO hacia: " + string.Join("|", ignorandoHolesCollisions.m_ignorando.Select((BoneStretchedChain h) => h.name)), ignorandoHolesCollisions.m_owner);
				}
				ignorandoHolesCollisions?.LimpiarIgnoraciones();
			}

			public void LimpiarIgnoraciones()
			{
				if (m_ignorando.Count == 0)
				{
					return;
				}
				foreach (BoneStretchedChain item in m_ignorando)
				{
					ignorarOtrosColliders(item, ignorar: false);
				}
				m_ignorando.Clear();
			}

			public void IgnorarOtrosColliders(BoneStretchedChain hole, bool isEntering)
			{
				if (isEntering)
				{
					InvokarDeInmediato();
				}
				if (!m_ignorando.Contains(hole) && ignorarOtrosColliders(hole, ignorar: true))
				{
					m_ignorando.Add(hole);
				}
			}

			private bool ignorarOtrosColliders(BoneStretchedChain hole, bool ignorar)
			{
				try
				{
					if (hole == null)
					{
						Debug.LogError("tratando de ignorar collisiones contra hole que ya fue destruido");
						return false;
					}
					if (!(hole is IFemaleHole { femaleChar: var femaleChar } femaleHole))
					{
						return false;
					}
					if (femaleChar == null)
					{
						return false;
					}
					if (femaleChar as UnityEngine.Object == null)
					{
						Debug.LogError("tratando de ignorar collisiones contra female hole que ya fue destruido");
						return false;
					}
					femaleChar.IgnoreCollisions(m_owner.m_mainCollider.colliders, ignorar);
					femaleChar.IgnoreCollisions(m_owner.m_complementoCollider.colliders, ignorar);
					femaleHole.ObtenerHolesCollidersDelCharExcluyendo(m_temp, null);
					ExtendedMonoBehaviour.IgnorarCollisiones(m_temp, m_owner.m_mainCollider.colliders, ignorar);
					ExtendedMonoBehaviour.IgnorarCollisiones(m_temp, m_owner.m_complementoCollider.colliders, ignorar);
					if (ignorar)
					{
						if (femaleHole is IVagHole)
						{
							femaleChar.IgnoreCollisionsAgaintsVagLabia(m_owner.m_mainCollider.colliders, ignore: false);
							femaleChar.IgnoreCollisionsAgaintsVag(m_owner.m_mainCollider.colliders, ignore: false);
							femaleChar.IgnoreCollisionsAgaintsVagLabia(m_owner.m_complementoCollider.colliders, ignore: false);
							femaleChar.IgnoreCollisionsAgaintsVag(m_owner.m_complementoCollider.colliders, ignore: false);
						}
						else if (femaleHole is IAnusHole)
						{
							femaleChar.IgnoreCollisionsAgaintsGlutenAperture(m_owner.m_mainCollider.colliders, ignore: false);
							femaleChar.IgnoreCollisionsAgaintsAnus(m_owner.m_mainCollider.colliders, ignore: false);
							femaleChar.IgnoreCollisionsAgaintsGlutenAperture(m_owner.m_complementoCollider.colliders, ignore: false);
							femaleChar.IgnoreCollisionsAgaintsAnus(m_owner.m_complementoCollider.colliders, ignore: false);
						}
						else if (femaleHole is IBocaHole)
						{
							femaleChar.IgnoreCollisionsAgaintsLabios(m_owner.m_mainCollider.collidersV2, ignore: false);
							femaleChar.IgnoreCollisionsAgaintsBoca(m_owner.m_mainCollider.colliders, ignore: false);
							femaleChar.IgnoreCollisionsAgaintsLabios(m_owner.m_complementoCollider.collidersV2, ignore: false);
							femaleChar.IgnoreCollisionsAgaintsBoca(m_owner.m_complementoCollider.colliders, ignore: false);
						}
						else
						{
							Debug.LogError("No se save q tipo de hole es " + (femaleHole as UnityEngine.Object)?.name);
						}
					}
					return true;
				}
				catch (Exception exception)
				{
					Debug.LogError("Error tratando de ignorar collider de hole");
					Debug.LogException(exception);
					return false;
				}
				finally
				{
					m_temp.Clear();
				}
			}

			public void DebugEstadoDeIgnoracion()
			{
				if (m_ignorando.Count == 0)
				{
					Debug.Log(m_owner.name + " NO esta ignorando ningun hole.", m_owner);
					return;
				}
				List<Collider> list = new List<Collider>();
				foreach (BoneStretchedChain item in m_ignorando)
				{
					Collider[] componentsInChildren = item.GetComponentsInChildren<Collider>();
					foreach (Collider collider in componentsInChildren)
					{
						if (Physics.GetIgnoreCollision(m_owner.m_mainCollider.mainCollider, collider) || Physics.GetIgnoreCollision(m_owner.m_complementoCollider.mainCollider, collider))
						{
							list.Add(collider);
						}
					}
				}
				if (list.Count > 0)
				{
					Debug.Log(m_owner.name + " ignorando: " + string.Join(" | ", list.Select((Collider h) => h.name)), m_owner);
				}
				else
				{
					Debug.Log(m_owner.name + " ignorando holes, pero ningun collider de estos holes: " + string.Join(" | ", m_ignorando.Select((BoneStretchedChain h) => h.name)), m_owner);
				}
			}
		}

		[Serializable]
		public class Config
		{
			public bool freeAngularMotionsOnPenetracion;

			public float maxColRadiusWhenCloseToHoleVag = 0.1f;

			public float maxColRadiusWhenCloseToHoleAnus = 0.05f;

			public float maxColRadiusWhenCloseToHoleFace = 1f;

			public float colRadiusInfluenceOnCollision = 1f;

			public float colRadiusInfluenceOnHelperVag = 1f;

			public float colRadiusInfluenceOnHelperAnus = 1f;

			public float colRadiusInfluenceOnHelperFace = 0.2f;
		}

		public enum PenetrationState
		{
			fuera,
			adentro,
			adentroDesactivado
		}

		public Config config = new Config();

		public bool debugPenChanges;

		public bool debugIgnorandoHoleColliders;

		[Obsolete("", true)]
		private PenisPointCollider m_PenisPointCollider;

		private PenisPointCollider m_mainCollider;

		private PenisPointCollider m_complementoCollider;

		[ReadOnlyUI]
		[SerializeField]
		private int m_index;

		public bool hidden;

		private bool m_activado = true;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_bone;

		private BoneStretchedChain m_currentPenHole;

		protected PenisPointColliderSmoothScaler m_scaler;

		private IgnorandoHolesCollisions m_IgnorandoHolesCollisions;

		private PenisPoint m_puntoConnectadoAEstaParte;

		private Penetrador m_penis;

		[SerializeField]
		[ReadOnlyUI]
		private Rigidbody m_Rigidbody;

		[SerializeField]
		[ReadOnlyUI]
		private int m_tipoDeHole = -1;

		[SerializeField]
		[ReadOnlyUI]
		private float m_distanceParteTipToHole = -1f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_tipPenetrationDistance;

		[SerializeField]
		[ReadOnlyUI]
		private float m_basePenetrationDistance;

		[SerializeField]
		[ReadOnlyUI]
		private float m_deepDistance;

		[SerializeField]
		[ReadOnlyUI]
		private float m_deepMod;

		private PenisPartHit m_currentHit;

		[SerializeField]
		[ReadOnlyUI]
		private PenetrationState m_PenetrationState;

		private PenetrationState m_LastPenetrationState;

		[Obsolete("", true)]
		private CapsuleCollider m_trigger;

		private ForcedFixedUpdateId m_updatingDistanceToHoleID;

		IPeneParteCollider IPeneParte.mainCollider => mainCollider;

		IPeneParteCollider IPeneParte.complementoCollider => complementoCollider;

		public IPeneConPartes pene => m_penis;

		public Penetrador penis => m_penis;

		public Rigidbody physicBone => m_Rigidbody;

		public Transform charBone => m_bone;

		public PenisPoint puntoConnectadoAEstaParte => m_puntoConnectadoAEstaParte;

		[Obsolete("", true)]
		public PenisPointCollider partCollider => m_PenisPointCollider;

		public PenisPointCollider mainCollider => m_mainCollider;

		public PenisPointCollider complementoCollider => m_complementoCollider;

		public float maxRadius => Mathf.Max(mainCollider.radius, complementoCollider.radius);

		public float maxWorldRadius => Mathf.Max(mainCollider.worldRadius, complementoCollider.worldRadius);

		public float minWorldRadius => Mathf.Min(mainCollider.worldRadius, complementoCollider.worldRadius);

		public float avgWorldRadius => (mainCollider.worldRadius + complementoCollider.worldRadius) / 2f;

		public float maxWorldHeight => Mathf.Max(mainCollider.worldHeight, complementoCollider.worldHeight);

		public float minWorldHeight => Mathf.Min(mainCollider.worldHeight, complementoCollider.worldHeight);

		public float avgWorldHeight => (mainCollider.worldHeight + complementoCollider.worldHeight) / 2f;

		public float maxWorldThickness => Mathf.Max(maxWorldHeight * 0.666f, maxWorldRadius * 2f);

		public bool isLast => puntoConnectadoAEstaParte.isLast;

		public int index
		{
			get
			{
				return m_index;
			}
			private set
			{
				m_index = value;
			}
		}

		public Vector3 localForward => puntoConnectadoAEstaParte.jointLocalForward;

		public Vector3 worldForward => physicBone.transform.TransformDirection(localForward);

		public Vector3 worldUp => physicBone.transform.TransformDirection(puntoConnectadoAEstaParte.jointLocalUp);

		public bool inMiddle
		{
			get
			{
				if (m_currentHit != null)
				{
					return m_currentHit.isValid;
				}
				return false;
			}
		}

		public bool inside
		{
			get
			{
				if (!inMiddle && m_PenetrationState != PenetrationState.adentroDesactivado)
				{
					return m_PenetrationState == PenetrationState.adentro;
				}
				return true;
			}
		}

		public bool activado => m_activado;

		public BoneStretchedChain currentPenetratingHole
		{
			get
			{
				return m_currentPenHole;
			}
			private set
			{
				if (value == null)
				{
					if (!(m_currentPenHole == null))
					{
						if (debugPenChanges)
						{
							MonoBehaviour.print("parte: " + base.name + ", limpio la referencia del hole q estaba penetrando : " + m_currentPenHole.name + " . PenState: " + m_PenetrationState);
						}
						m_currentPenHole = null;
					}
				}
				else if (m_currentPenHole != value)
				{
					if (debugPenChanges)
					{
						MonoBehaviour.print("parte: " + base.name + ", cambio la referencia del hole q esta penetrando, antes: " + ((m_currentPenHole == null) ? "NULA" : m_currentPenHole.name) + ", ahora: " + value.name + " . PenState: " + m_PenetrationState);
					}
					m_currentPenHole = value;
				}
			}
		}

		public PenetrationState penetrationState => m_PenetrationState;

		public float worldDistanceParteTipToHole => m_distanceParteTipToHole;

		public float worldTipPenetrationDistance => m_tipPenetrationDistance;

		public float worldBasePenetrationDistance => m_basePenetrationDistance;

		public float worldDeepDistance => m_deepDistance;

		public float deepMod => m_deepMod;

		public PenisPart nextPart
		{
			get
			{
				if (puntoConnectadoAEstaParte.isLast)
				{
					return null;
				}
				PenisPoint point = puntoConnectadoAEstaParte.chain.Next(puntoConnectadoAEstaParte);
				PenisPart penisPart = penis.ObtenerParte(point);
				if (penisPart == null)
				{
					throw new InvalidOperationException();
				}
				return penisPart;
			}
		}

		public PenisPart previusPart
		{
			get
			{
				if (puntoConnectadoAEstaParte.isRoot)
				{
					return null;
				}
				PenisPoint point = puntoConnectadoAEstaParte.chain.previus(puntoConnectadoAEstaParte);
				PenisPart penisPart = penis.ObtenerParte(point);
				if (penisPart == null)
				{
					throw new InvalidOperationException();
				}
				return penisPart;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_IgnorandoHolesCollisions = new IgnorandoHolesCollisions(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_currentHit = null;
			m_PenetrationState = GetCurrentState();
		}

		public virtual void SetParam(Penetrador p, int i, PenisPoint puntoQueSeConnecta, Transform bone)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			m_bone = bone;
			m_penis = p;
			index = i;
			m_puntoConnectadoAEstaParte = puntoQueSeConnecta;
			m_Rigidbody = GetComponent<Rigidbody>();
			m_mainCollider = GetComponent<PenisPointCollider>();
			m_complementoCollider = GetComponentsInChildren<PenisPointCollider>().First((PenisPointCollider c) => c != m_mainCollider);
			m_scaler = base.gameObject.AddComponent<PenisPointColliderSmoothScaler>();
			m_scaler.scaleAltura = false;
		}

		public PenetrationState GetCurrentState()
		{
			if (m_currentPenHole == null)
			{
				return PenetrationState.fuera;
			}
			if (inMiddle)
			{
				return PenetrationState.adentro;
			}
			int lastInMiddleIndex = penis.lastInMiddleIndex;
			if (lastInMiddleIndex < 0)
			{
				return PenetrationState.fuera;
			}
			if (lastInMiddleIndex < index)
			{
				if (m_currentPenHole.escondePenetradores)
				{
					return PenetrationState.adentroDesactivado;
				}
				return PenetrationState.adentro;
			}
			return PenetrationState.fuera;
		}

		public void UpdateState()
		{
			m_IgnorandoHolesCollisions.debugLogInvokaciones = debugPenChanges;
			UpdateHiddenState();
			if (hidden)
			{
				return;
			}
			try
			{
				m_PenetrationState = GetCurrentState();
			}
			finally
			{
				OnState();
			}
		}

		public void UpdateHiddenState()
		{
			if (hidden)
			{
				if (m_activado)
				{
					Desactivar();
				}
			}
			else if (!m_activado)
			{
				Acitvar();
			}
		}

		protected virtual void OnState()
		{
			switch (m_PenetrationState)
			{
			case PenetrationState.fuera:
			case PenetrationState.adentro:
				if (m_LastPenetrationState == PenetrationState.adentroDesactivado || (!hidden && !m_activado))
				{
					Acitvar();
				}
				break;
			case PenetrationState.adentroDesactivado:
				if (m_LastPenetrationState == PenetrationState.adentro || m_LastPenetrationState == PenetrationState.fuera || (hidden && m_activado))
				{
					Desactivar();
				}
				break;
			}
			if (m_PenetrationState == PenetrationState.fuera)
			{
				currentPenetratingHole = null;
				if (m_LastPenetrationState != m_PenetrationState)
				{
					m_IgnorandoHolesCollisions.LimpiarIgnoracionesDelayed();
					if (debugPenChanges)
					{
						MonoBehaviour.print("parte: " + base.name + ", salio de hole : " + ((m_currentPenHole == null) ? "NULA" : m_currentPenHole.name));
					}
				}
			}
			if (m_LastPenetrationState != m_PenetrationState)
			{
				OnStateChanged(m_LastPenetrationState, m_PenetrationState);
			}
			m_LastPenetrationState = m_PenetrationState;
			if (debugIgnorandoHoleColliders)
			{
				m_IgnorandoHolesCollisions.DebugEstadoDeIgnoracion();
			}
		}

		private void OnStateChanged(PenetrationState last, PenetrationState current)
		{
			if (current == PenetrationState.fuera && !penis.isPenetrating)
			{
				OnPenisExitHole();
			}
		}

		public bool ChainContiene(Collider col)
		{
			int num = 0;
			int num2 = penis.penisLinearChain.cantidadDePuntos * 2;
			PenisPart penisPart = this;
			do
			{
				if (penisPart.m_mainCollider.collidersSet.Contains(col))
				{
					return true;
				}
				if (penisPart.m_complementoCollider.collidersSet.Contains(col))
				{
					return true;
				}
				penisPart = penisPart.nextPart;
				num++;
			}
			while (penisPart != null && num < num2);
			if (num > penis.penisLinearChain.cantidadDePuntos)
			{
				Debug.LogError("propiedad nextPoint NO esta funcionando correctamente", this);
			}
			return false;
		}

		protected void Acitvar()
		{
			if (charBone.localScale != Vector3.one)
			{
				charBone.localScale = Vector3.one;
			}
			if (m_mainCollider.isTrigger)
			{
				m_mainCollider.isTrigger = false;
			}
			if (m_complementoCollider.isTrigger)
			{
				m_complementoCollider.isTrigger = false;
			}
			physicBone.ResetInertiaTensor();
			m_activado = true;
		}

		protected void Desactivar()
		{
			if (!m_mainCollider.isTrigger)
			{
				m_mainCollider.isTrigger = true;
			}
			if (!m_complementoCollider.isTrigger)
			{
				m_complementoCollider.isTrigger = true;
			}
			physicBone.inertiaTensor = new Vector3(0.001f, 0.001f, 0.001f);
			physicBone.linearVelocity = Vector3.zero;
			physicBone.angularVelocity = Vector3.zero;
			physicBone.Sleep();
			m_activado = false;
		}

		bool IPenisPartPenetrationValidator.IsValid(PenisPart parte, BoneStretchedChain hole, RaycastHit hit)
		{
			return IsValidPenetration(parte, hole, hit);
		}

		void IPenisPartPenetratiosCallbacks.OnHelperHit(RaycastHit hit, BoneStretchedChain hole, float largoDeRayo)
		{
			OnHelperHit(hit, hole, largoDeRayo);
		}

		void IPenisPartPenetratiosCallbacks.TryingEnter(Penetraciones.TryPenetrationArgs args, PenisPartHit hit, Penetraciones penetracionesChecker)
		{
			TryingEnterHole(args, hit, penetracionesChecker.currentHits, penetracionesChecker.hole);
		}

		void IPenisPartPenetratiosCallbacks.OnEnter(PenisPartHit hit, Penetraciones penetracionesChecker)
		{
			OnEnterHole(hit, penetracionesChecker.currentHits, penetracionesChecker.hole);
		}

		void IPenisPartPenetratiosCallbacks.OnStay(PenisPartHit hit, Penetraciones penetracionesChecker)
		{
			OnStayHole(hit, penetracionesChecker.currentHits, penetracionesChecker.hole);
		}

		void IPenisPartPenetratiosCallbacks.OnExit(Penetraciones penetracionesChecker)
		{
			OnExitHole(penetracionesChecker.hole);
		}

		void IHitSkinCollisionListener.OnEnter(HitSkinColision collision)
		{
			ControllarEscalesSegunCollision(collision);
		}

		void IHitSkinCollisionListener.OnStay(HitSkinColision collision)
		{
			ControllarEscalesSegunCollision(collision);
		}

		void IHitSkinCollisionListener.OnExit(HitSkinColision lastCollision)
		{
		}

		public void UpdateCollider()
		{
			if (!(m_distanceParteTipToHole < 0f) && m_tipoDeHole >= 0)
			{
				float num = penis.worldLengthFromUnderSkin - penis.penetratingWorldLength;
				if (num <= 0f)
				{
					Debug.LogWarning("LArgo de pene era zero", this);
					return;
				}
				float x = m_distanceParteTipToHole / num;
				float a = m_tipoDeHole switch
				{
					0 => config.maxColRadiusWhenCloseToHoleVag, 
					1 => config.maxColRadiusWhenCloseToHoleAnus, 
					2 => config.maxColRadiusWhenCloseToHoleFace, 
					_ => throw new ArgumentOutOfRangeException(m_tipoDeHole.ToString()), 
				};
				m_scaler.forcedMaxScalePosible = Mathf.Lerp(a, 1f, x.InPow(2f));
			}
		}

		private void ControllarEscalesSegunCollision(HitSkinColision collision)
		{
			float num = PerfilesDeReduccionDePenisParteSegunParteHumana.ModDeMinScalaSegunParteHumana(collision.partesHumanasImpactadas);
			if (!(num >= 1f))
			{
				num = Mathf.LerpUnclamped(1f, num, config.colRadiusInfluenceOnCollision);
				if (!(num >= 1f))
				{
					m_scaler.flagAltoInfluenciaWeight = 1f - num.InPow(2f);
					m_scaler.flagToDecrease = true;
					m_scaler.flagMinScalePosible = num;
					m_scaler.flagReduccionPorSegundoMod = PerfilesDeReduccionDePenisParteSegunParteHumana.ModDeVelocidadSegunModDeMinScala(num);
				}
			}
		}

		protected bool IsValidPenetration(PenisPart parte, BoneStretchedChain hole, RaycastHit hit)
		{
			if (parte != this)
			{
				throw new InvalidOperationException();
			}
			if (inside)
			{
				if (currentPenetratingHole == null)
				{
					return false;
				}
				return currentPenetratingHole == hole;
			}
			if (puntoConnectadoAEstaParte.isLast)
			{
				return true;
			}
			PenisPoint point = puntoConnectadoAEstaParte.chain.Next(puntoConnectadoAEstaParte);
			PenisPart penisPart = penis.ObtenerParte(point);
			if (penisPart == null)
			{
				throw new InvalidOperationException();
			}
			if (penisPart.inside)
			{
				return penisPart.currentPenetratingHole == hole;
			}
			return false;
		}

		protected void OnHelperHit(RaycastHit hit, BoneStretchedChain hole, float largoDeRayo)
		{
			if (inside || !hole.canBePenetrated)
			{
				return;
			}
			float num = MathF.Abs(Vector3.Dot(worldForward, -hole.worldOutHoleDirection)).InInOutOutPow(2f, 2f, 0.333f);
			float t = Mathf.InverseLerp(0f, m_penis.countDePartes, index + 1).OutPow(2f);
			float a;
			bool flag;
			float num2;
			if (hole is IVagHole)
			{
				a = Mathf.Lerp(1f, 0.4f, t);
				flag = false;
				num2 = config.colRadiusInfluenceOnHelperVag;
			}
			else if (hole is IAnusHole)
			{
				a = Mathf.Lerp(1f, 0.15f, t);
				flag = true;
				num2 = config.colRadiusInfluenceOnHelperAnus;
			}
			else
			{
				if (!(hole is IBocaHole))
				{
					throw new ArgumentOutOfRangeException();
				}
				a = 0.75f;
				flag = false;
				num2 = config.colRadiusInfluenceOnHelperFace;
			}
			m_scaler.flagToDecrease = true;
			float b = Mathf.Max(m_scaler.flagAltoInfluenciaWeight, flag ? 0.4f : 0f);
			float num3 = (flag ? 0.333f : 0.2f);
			float b2 = Mathf.Min(Mathf.Lerp(a, 1f, Mathf.InverseLerp(largoDeRayo * num3, largoDeRayo, hit.distance).InPow(6f)), m_scaler.flagMinScalePosible);
			float num4 = (flag ? 1.25f : 1f);
			float a2 = Mathf.Lerp(0.25f, 1f, Mathf.InverseLerp(largoDeRayo, 0f, hit.distance)) * num4;
			m_scaler.flagReduccionPorSegundoMod = Mathf.Max(a2, m_scaler.flagReduccionPorSegundoMod);
			m_scaler.flagMinScalePosible = Mathf.LerpUnclamped(m_scaler.flagMinScalePosible, b2, num2 * num);
			m_scaler.flagAltoInfluenciaWeight = Mathf.LerpUnclamped(m_scaler.flagAltoInfluenciaWeight, b, num2 * num);
		}

		protected void TryingEnterHole(Penetraciones.TryPenetrationArgs args, PenisPartHit hit, PenetradorHits hits, BoneStretchedChain hole)
		{
			m_scaler.flagToFrezee = true;
		}

		protected void OnEnterHole(PenisPartHit hit, PenetradorHits hits, BoneStretchedChain hole)
		{
			if (inside && currentPenetratingHole != hole)
			{
				throw new InvalidOperationException("la parte " + base.name + ", esta penetrando dos hole al mismo tiempo, estaba penetrando : " + currentPenetratingHole.name + ", y ahora quiere cambiar a: " + ((hole == null) ? "NULA" : hole.name));
			}
			if (debugPenChanges)
			{
				MonoBehaviour.print("parte: " + base.name + ", OnEnterHole : " + hole.name + " . PenState: " + m_PenetrationState);
			}
			currentPenetratingHole = hole;
			m_currentHit = hit;
			m_IgnorandoHolesCollisions.IgnorarOtrosColliders(hole, isEntering: true);
			if (config.freeAngularMotionsOnPenetracion)
			{
				JointMotionsAdmin motionsAdmin = puntoConnectadoAEstaParte.motionsAdmin;
				motionsAdmin.overrides.angularXMotion = ConfigurableJointMotion.Free;
				motionsAdmin.overrides.angularYMotion = ConfigurableJointMotion.Free;
				motionsAdmin.overrides.angularZMotion = ConfigurableJointMotion.Free;
				motionsAdmin.Fix();
			}
		}

		protected void OnStayHole(PenisPartHit hit, PenetradorHits hits, BoneStretchedChain hole)
		{
			if (inside && currentPenetratingHole != hole)
			{
				throw new InvalidOperationException("la parte " + base.name + ", esta penetrando dos hole al mismo tiempo, estaba penetrando : " + currentPenetratingHole.name + ", y ahora quiere cambiar a: " + ((hole == null) ? "NULA" : hole.name));
			}
			currentPenetratingHole = hole;
			m_currentHit = hit;
			m_IgnorandoHolesCollisions.IgnorarOtrosColliders(hole, isEntering: false);
		}

		protected void OnExitHole(BoneStretchedChain hole)
		{
			if (debugPenChanges)
			{
				MonoBehaviour.print("parte: " + base.name + ", OnExitHole : " + hole?.name + " . PenState: " + m_PenetrationState);
			}
			m_currentHit = null;
			JointMotionsAdmin motionsAdmin = puntoConnectadoAEstaParte.motionsAdmin;
			motionsAdmin.overrides.angularXMotion = null;
			motionsAdmin.overrides.angularYMotion = null;
			motionsAdmin.overrides.angularZMotion = null;
			motionsAdmin.Fix();
		}

		private void OnPenisExitHole()
		{
			if (debugPenChanges)
			{
				MonoBehaviour.print("Pene: " + pene.name + ", OnPenisExitHole ");
			}
			m_IgnorandoHolesCollisions.InvokarDeInmediato();
			m_IgnorandoHolesCollisions.LimpiarIgnoraciones();
		}

		public void UpdateDeep(int lastPenetratingIndex, float worldScale, float worldLossyScale)
		{
			UpdateDistanceTipToHole(lastPenetratingIndex);
			UpdateDeepDistance(worldScale, worldLossyScale);
		}

		public float ObtenerDistanceDeLaPuntaToHole()
		{
			UpdateDistanceTipToHole(penis.firstInsideIndex);
			return m_distanceParteTipToHole;
		}

		public float GetWorldPartLargo(float worldScale, float worldLossyScale)
		{
			return m_mainCollider.height * worldScale * worldLossyScale;
		}

		public float GetRealWorldPartLargo()
		{
			Vector3 lastColliderTipWorldPosition = m_complementoCollider.GetLastColliderTipWorldPosition();
			Vector3 lastColliderBaseWorldPosition = m_complementoCollider.GetLastColliderBaseWorldPosition();
			return Vector3.Distance(lastColliderTipWorldPosition, lastColliderBaseWorldPosition);
		}

		public void CalculeDeep(float worldScale, float worldLossyScale, Vector3 holeWorldEntradaPoint, Vector3 holeWorldOutHoleDirection, bool penetracionEsInvertida, out float tipPenetrationDistance, out float basePenetrationDistance, out float deepDistance, out float deepMod)
		{
			float worldPartLargo = GetWorldPartLargo(worldScale, worldLossyScale);
			Vector3 vector;
			Vector3 vector2;
			if (!penetracionEsInvertida)
			{
				vector = m_mainCollider.GetLastColliderBaseWorldPosition();
				vector2 = m_mainCollider.GetLastColliderTipWorldPosition();
			}
			else
			{
				vector = m_mainCollider.GetLastColliderTipWorldPosition();
				vector2 = m_mainCollider.GetLastColliderBaseWorldPosition();
			}
			Vector3 lhs = vector - holeWorldEntradaPoint;
			Vector3 lhs2 = vector2 - holeWorldEntradaPoint;
			float num = Vector3.Dot(lhs, holeWorldOutHoleDirection);
			float num2 = Vector3.Dot(lhs2, holeWorldOutHoleDirection);
			tipPenetrationDistance = ((num2 >= 0f) ? 0f : lhs2.magnitude);
			basePenetrationDistance = ((num >= 0f) ? 0f : lhs.magnitude);
			if (num < 0f)
			{
				deepDistance = worldPartLargo;
			}
			else
			{
				deepDistance = Mathf.Clamp(worldPartLargo - lhs.magnitude, 0f, worldPartLargo);
			}
			deepMod = Mathf.InverseLerp(0f, worldPartLargo, deepDistance);
		}

		public void CalculeDeep(bool inside, float worldScale, float worldLossyScale, Vector3 holeWorldEntradaPoint, Vector3 holeWorldOutHoleDirection, bool penetracionEsInvertida, out float tipPenetrationDistance, out float basePenetrationDistance, out float deepDistance, out float deepMod)
		{
			if (!inside)
			{
				tipPenetrationDistance = 0f;
				basePenetrationDistance = 0f;
				deepDistance = 0f;
				deepMod = 0f;
			}
			else
			{
				CalculeDeep(worldScale, worldLossyScale, holeWorldEntradaPoint, holeWorldOutHoleDirection, penetracionEsInvertida, out tipPenetrationDistance, out basePenetrationDistance, out deepDistance, out deepMod);
			}
		}

		private void UpdateDeepDistance(float worldScale, float worldLossyScale)
		{
			m_deepMod = 0f;
			m_deepDistance = 0f;
			m_tipPenetrationDistance = 0f;
			m_basePenetrationDistance = 0f;
			BoneStretchedChain boneStretchedChain = penis.TryGetPenetratingHole();
			if (!(boneStretchedChain == null))
			{
				CalculeDeep(inside, worldScale, worldLossyScale, boneStretchedChain.entrada.position, boneStretchedChain.worldOutHoleDirection, penetracionEsInvertida: false, out m_tipPenetrationDistance, out m_basePenetrationDistance, out m_deepDistance, out m_deepMod);
			}
		}

		private void UpdateDistanceTipToHole(int lastPenetratingIndex)
		{
			if (m_updatingDistanceToHoleID.IsCurrent())
			{
				return;
			}
			m_updatingDistanceToHoleID = ForcedFixedUpdateId.current;
			m_distanceParteTipToHole = float.MinValue;
			m_tipoDeHole = -1;
			if (lastPenetratingIndex < index)
			{
				return;
			}
			BoneStretchedChain boneStretchedChain = penis.TryGetPenetratingHole();
			if (boneStretchedChain == null)
			{
				return;
			}
			if (boneStretchedChain is IVagHole)
			{
				m_tipoDeHole = 0;
			}
			else if (boneStretchedChain is IAnusHole)
			{
				m_tipoDeHole = 1;
			}
			else
			{
				if (!(boneStretchedChain is IBocaHole))
				{
					throw new ArgumentOutOfRangeException();
				}
				m_tipoDeHole = 2;
			}
			Vector3 lastColliderTipWorldPosition = m_complementoCollider.GetLastColliderTipWorldPosition();
			if (lastPenetratingIndex == index)
			{
				Vector3 lhs = -boneStretchedChain.worldOutHoleDirection;
				if (Vector3.Dot(lhs, worldForward) < 0f)
				{
					m_distanceParteTipToHole = 0f;
					return;
				}
				Vector3 rhs = boneStretchedChain.entrada.position - lastColliderTipWorldPosition;
				m_distanceParteTipToHole = (boneStretchedChain.entrada.position - lastColliderTipWorldPosition).magnitude;
				if (Vector3.Dot(lhs, rhs) < 0f)
				{
					m_distanceParteTipToHole *= -1f;
				}
			}
			else
			{
				if (lastPenetratingIndex <= index)
				{
					throw new ArgumentOutOfRangeException();
				}
				PenisPart penisPart = nextPart;
				if (penisPart != null)
				{
					m_distanceParteTipToHole = (penisPart.m_complementoCollider.GetLastColliderTipWorldPosition() - lastColliderTipWorldPosition).magnitude;
					m_distanceParteTipToHole += penisPart.m_distanceParteTipToHole;
				}
			}
		}
	}
}
