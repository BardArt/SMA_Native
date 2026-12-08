using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Skins;
using Assets.TValle.BeachGirl.Runtime.Skins.PhysicsScripts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class HitSkin : HitSkinBasica, IUserDeCollisionesPhysicas<HitSkin.Colision>, IBasicUser<HitSkin.Colision, Collision>, IStepVelocitySaverEmulated, IStepVelocitySaver, IUnityColisionable, IColisionableContraColliders, ICollisionable, IColisionableContraColliders<HitSkin.Colision>, IHitSkinEstimulablePorToques, IEstimulablePorToques, IComponentStartable
	{
		[Serializable]
		public sealed class Colision : HitSkinColision, IColisionContraBodyPartes
		{
			private static List<ParteDelCuerpoHumano> m_TEMp = new List<ParteDelCuerpoHumano>();

			private static HashSet<int> m_TEMp2 = new HashSet<int>();

			public HitSkin hitSkin { get; private set; }

			public IList<BodyPartEnum> partesImpactadas { get; private set; }

			IReadOnlyList<BodyPartEnum> IColisionContraBodyPartes.partesImpactadas => (List<BodyPartEnum>)partesImpactadas;

			public void Poblar(HitSkin skin, Collision collision, RaycastHit hit, IList<BodyPartEnum> partesImpactadasCopia)
			{
				if (skin == null)
				{
					throw new ArgumentNullException("skin", "skin null reference.");
				}
				hitSkin = skin;
				if (partesImpactadas == null)
				{
					partesImpactadas = new List<BodyPartEnum>();
				}
				if (partesImpactadas.Count > 0)
				{
					partesImpactadas.Clear();
				}
				for (int i = 0; i < partesImpactadasCopia.Count; i++)
				{
					partesImpactadas.Add(partesImpactadasCopia[i]);
				}
				try
				{
					for (int j = 0; j < partesImpactadasCopia.Count; j++)
					{
						ParteDelCuerpoHumano item = partesImpactadasCopia[j].ParseAParteHumana();
						if (m_TEMp2.Add((int)item))
						{
							m_TEMp.Add(item);
						}
					}
					Poblar(skin, skin, skin.boneTarget, collision, hit, m_TEMp);
				}
				finally
				{
					m_TEMp2.Clear();
					m_TEMp.Clear();
				}
			}

			public void Poblar(HitSkin skin, Collision collision, Vector3 normal, Vector3 point, BodyPartEnum parte)
			{
				if (skin == null)
				{
					throw new ArgumentNullException("skin", "skin null reference.");
				}
				hitSkin = skin;
				if (partesImpactadas == null)
				{
					partesImpactadas = new List<BodyPartEnum>(1);
				}
				else if (partesImpactadas.Count > 0)
				{
					partesImpactadas.Clear();
				}
				partesImpactadas.Add(parte);
				m_TEMp.Add(parte.ParseAParteHumana());
				try
				{
					Poblar(skin, skin, skin.boneTarget, collision, normal, point, m_TEMp);
				}
				finally
				{
					m_TEMp.Clear();
				}
			}

			protected override void OnClearPhysica()
			{
				base.OnClearPhysica();
				hitSkin = null;
				if (partesImpactadas != null)
				{
					partesImpactadas.Clear();
				}
			}
		}

		public sealed class TouchedByObj : TouchedBy<TocanteObjeto>
		{
			public TouchedByObj(HitSkin skin, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, Config config)
				: base(skin, PrioridadesDeObjetoEstimulado, config)
			{
			}
		}

		public class TouchedBy<T> : TouchedBy<T, HitSkin, Colision, TouchedBy<T>.SkinTouchStats> where T : TocanteObjeto
		{
			[Serializable]
			public sealed class SkinTouchStats : TouchStats
			{
				public List<BodyPartEnum> partesTocadasLista { get; private set; }

				public HashSet<int> partesTocadasSet { get; private set; }

				public override void Poblar(T sub, HitSkin owner, IParteDelCuerpoHumanoPrioridades touchedMonoPrioridades, List<Colision> cols, bool limpiar)
				{
					if (partesTocadasLista == null)
					{
						partesTocadasLista = new List<BodyPartEnum>(10);
					}
					if (partesTocadasSet == null)
					{
						partesTocadasSet = new HashSet<int>();
					}
					if (limpiar)
					{
						clear();
					}
					for (int i = 0; i < cols.Count; i++)
					{
						Colision colision = cols[i];
						for (int j = 0; j < colision.partesImpactadas.Count; j++)
						{
							BodyPartEnum item = colision.partesImpactadas[j];
							if (partesTocadasSet.Add((int)item))
							{
								partesTocadasLista.Add(item);
							}
						}
					}
					base.Poblar(sub, owner, touchedMonoPrioridades, cols, limpiar: false);
				}

				protected override Side ObtenerSide(T sub, HitSkin owner, List<Colision> cols)
				{
					Side side = base.ObtenerSide(sub, owner, cols);
					if (side != Side.none)
					{
						return side;
					}
					for (int i = 0; i < partesTocadasLista.Count; i++)
					{
						switch (partesTocadasLista[i])
						{
						case BodyPartEnum.mejilla_L:
						case BodyPartEnum.ojo_L:
						case BodyPartEnum.ojoInterno_L:
						case BodyPartEnum.ceja_L:
						case BodyPartEnum.ciene_L:
						case BodyPartEnum.hombro_L:
						case BodyPartEnum.axila_L:
						case BodyPartEnum.brazo_L:
						case BodyPartEnum.anteBrazo_L:
						case BodyPartEnum.mano_L:
						case BodyPartEnum.seno_L:
						case BodyPartEnum.pezon_L:
						case BodyPartEnum.cadera_L:
						case BodyPartEnum.nalga_L:
						case BodyPartEnum.pierna_L:
						case BodyPartEnum.rodilla_L:
						case BodyPartEnum.canilla_L:
						case BodyPartEnum.pie_L:
							return Side.L;
						case BodyPartEnum.mejilla_R:
						case BodyPartEnum.ojo_R:
						case BodyPartEnum.ojoInterno_R:
						case BodyPartEnum.ceja_R:
						case BodyPartEnum.ciene_R:
						case BodyPartEnum.hombro_R:
						case BodyPartEnum.axila_R:
						case BodyPartEnum.brazo_R:
						case BodyPartEnum.anteBrazo_R:
						case BodyPartEnum.mano_R:
						case BodyPartEnum.seno_R:
						case BodyPartEnum.pezon_R:
						case BodyPartEnum.cadera_R:
						case BodyPartEnum.nalga_R:
						case BodyPartEnum.pierna_R:
						case BodyPartEnum.rodilla_R:
						case BodyPartEnum.canilla_R:
						case BodyPartEnum.pie_R:
							return Side.R;
						default:
							throw new ArgumentOutOfRangeException(partesTocadasLista[i].ToString());
						case BodyPartEnum.cabeza:
						case BodyPartEnum.cuello:
						case BodyPartEnum.mandibula:
						case BodyPartEnum.boca:
						case BodyPartEnum.bocaInterno:
						case BodyPartEnum.nariz:
						case BodyPartEnum.frente:
						case BodyPartEnum.pecho:
						case BodyPartEnum.espalda:
						case BodyPartEnum.abdomen:
						case BodyPartEnum.cintura:
						case BodyPartEnum.coxis:
						case BodyPartEnum.vientre:
						case BodyPartEnum.vagina:
						case BodyPartEnum.perineo:
						case BodyPartEnum.anoHole:
						case BodyPartEnum.vagHole:
						case BodyPartEnum.hombligo:
						case BodyPartEnum.lengua:
							break;
						}
					}
					return Side.none;
				}

				private void clear()
				{
					if (partesTocadasLista != null)
					{
						partesTocadasLista.Clear();
					}
					if (partesTocadasSet != null)
					{
						partesTocadasSet.Clear();
					}
				}

				public sealed override void Clear()
				{
					base.Clear();
					clear();
				}

				protected override void CargarPartesTocadas()
				{
					List<BodyPartEnum> list = partesTocadasLista;
					for (int i = 0; i < list.Count; i++)
					{
						ParteDelCuerpoHumano parte = list[i].ParseAParteHumana();
						AddParteEstimulada(parte);
					}
				}
			}

			public TouchedBy(HitSkin skin, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, Config config)
				: base(skin, PrioridadesDeObjetoEstimulado, (IHistorialColisiones<Colision>)skin.historialDeCollisionesContraColliders, config)
			{
				if (skin == null)
				{
					throw new ArgumentNullException("skin", "skin null reference.");
				}
				if (config == null)
				{
					throw new ArgumentNullException("config", "config null reference.");
				}
			}
		}

		private Character m_myCharacter;

		[SerializeField]
		[ReadOnlyUI]
		private Rigidbody m_rigid;

		[SerializeField]
		[ReadOnlyUI]
		private HitPartEnum m_hitParte;

		[SerializeField]
		private bool m_profileCollisionsEvents;

		[SerializeField]
		private bool m_autofollowTarget = true;

		[SerializeField]
		private bool m_debugLog;

		[SerializeField]
		private bool m_debugDraw;

		[SerializeField]
		private bool m_debugDrawColisionCalcules;

		[SerializeField]
		private bool m_debugDrawRelativeVelocity;

		[SerializeField]
		private bool m_debugDrawImpulse;

		[SerializeField]
		private bool m_promediarContactos = true;

		[SerializeField]
		private bool m_debugDrawDistanceBetweenSkinAndBone;

		private EmulatedStepVelocitySaver m_Saver;

		private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

		[SerializeField]
		private HistorialDeCollisionesPhysicas<Colision> m_HistorialColisionesContraColliders;

		private ModificableDeFloat m_modificableDeFriccionGeneral = new ModificableDeFloat(1f);

		private float m_defaultStaticFricc;

		private float m_defaultDynamicFricc;

		private float? m_LastModFriccionGeneral;

		private TouchedByObj m_TouchedByCharacteres;

		private PhysicsMaterial m_OwnPhysicMaterial;

		private List<BodyPartEnum> m_temp = new List<BodyPartEnum>();

		private sealed class CachedSkinListeners
		{
			public int componentCount;

			public ISkinOnCollisionEnterListiner[] enterListeners;

			public ISkinOnCollisionStayListiner[] stayListeners;

			public ISkinOnCollisionExitListiner[] exitListeners;

			public IHitSkinCollisionListener hitListener;
		}

		private static List<ISkinOnCollisionEnterListiner> m_enterListenersTemp = new List<ISkinOnCollisionEnterListiner>();

		private static List<ISkinOnCollisionStayListiner> m_stayListenersTemp = new List<ISkinOnCollisionStayListiner>();

		private static List<ISkinOnCollisionExitListiner> m_exiListenersTemp = new List<ISkinOnCollisionExitListiner>();

		private static readonly ISkinOnCollisionEnterListiner[] s_emptyEnterListeners = Array.Empty<ISkinOnCollisionEnterListiner>();

		private static readonly ISkinOnCollisionStayListiner[] s_emptyStayListeners = Array.Empty<ISkinOnCollisionStayListiner>();

		private static readonly ISkinOnCollisionExitListiner[] s_emptyExitListeners = Array.Empty<ISkinOnCollisionExitListiner>();

		private static readonly Dictionary<GameObject, CachedSkinListeners> s_listenerCache = new Dictionary<GameObject, CachedSkinListeners>(256);

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetListenerCache()
		{
			s_listenerCache.Clear();
		}

		private static CachedSkinListeners GetCachedListeners(GameObject go)
		{
			int componentCount = go.GetComponentCount();
			if (s_listenerCache.TryGetValue(go, out var entry) && entry.componentCount == componentCount)
			{
				return entry;
			}
			if (entry == null)
			{
				if (s_listenerCache.Count > 2048)
				{
					s_listenerCache.Clear();
				}
				entry = new CachedSkinListeners();
				s_listenerCache[go] = entry;
			}
			entry.componentCount = componentCount;
			m_enterListenersTemp.Clear();
			go.GetComponents(m_enterListenersTemp);
			entry.enterListeners = (m_enterListenersTemp.Count > 0) ? m_enterListenersTemp.ToArray() : s_emptyEnterListeners;
			m_enterListenersTemp.Clear();
			m_stayListenersTemp.Clear();
			go.GetComponents(m_stayListenersTemp);
			entry.stayListeners = (m_stayListenersTemp.Count > 0) ? m_stayListenersTemp.ToArray() : s_emptyStayListeners;
			m_stayListenersTemp.Clear();
			m_exiListenersTemp.Clear();
			go.GetComponents(m_exiListenersTemp);
			entry.exitListeners = (m_exiListenersTemp.Count > 0) ? m_exiListenersTemp.ToArray() : s_emptyExitListeners;
			m_exiListenersTemp.Clear();
			go.TryGetComponent<IHitSkinCollisionListener>(out entry.hitListener);
			return entry;
		}

		public IMassModifier massModifier => m_Saver.massModifier;

		public Vector3 velocidadEnDeltaTime => m_Saver.velocidadEnDeltaTime;

		[Obsolete("", true)]
		public Vector3 velocidadEnFixedDeltaTime => m_Saver.velocidadEnFixedDeltaTime;

		public Vector3 metrosPorSegundo => m_Saver.metrosPorSegundo;

		public bool usaRigidBody => m_Saver.usaRigidBody;

		public Vector3 physicsMetrosPorSegundo => m_Saver.physicsMetrosPorSegundo;

		public sealed override int updateEvent1Index => 66;

		public sealed override int updateEvent2Index => 28;

		public HitPartEnum hitParte => m_hitParte;

		public bool autoFollowTarget
		{
			get
			{
				return m_autofollowTarget;
			}
			set
			{
				m_autofollowTarget = value;
			}
		}

		public sealed override Rigidbody rigid => m_rigid;

		public HistorialDeCollisionesPhysicas<Colision> historialDeCollisionesContraColliders => m_HistorialColisionesContraColliders;

		public ModificableDeFloat modificableDeFriccionGeneral => m_modificableDeFriccionGeneral;

		public float defaultStaticFriccion => m_defaultStaticFricc;

		public float defaultDynamicFriccion => m_defaultDynamicFricc;

		public TouchedByObj touchedByCharacteres => m_TouchedByCharacteres;

		protected virtual bool? isKinematic => true;

		public PhysicsMaterial ownPhysicMaterial
		{
			get
			{
				if (m_OwnPhysicMaterial == null)
				{
					m_OwnPhysicMaterial = ObtenerClonePhysicMaterial();
					if (m_OwnPhysicMaterial == null)
					{
						throw new ArgumentNullException("m_OwnPhysicMaterial", "m_OwnPhysicMaterial null reference.");
					}
					m_defaultStaticFricc = m_OwnPhysicMaterial.staticFriction;
					m_defaultDynamicFricc = m_OwnPhysicMaterial.dynamicFriction;
				}
				return m_OwnPhysicMaterial;
			}
		}

		public sealed override EstimuledBy touchedBy => m_TouchedByCharacteres;

		public event Action<Collision> onCollisionEnter;

		public event Action<Collision> onCollisionStay;

		public event Action<Collision> onCollisionExit;

		event Action<ColisionBasicaV2> IColisionableContraColliders.collisionEnterBase
		{
			add
			{
				m_HistorialColisionesContraColliders.collisionEnterBase += value;
			}
			remove
			{
				m_HistorialColisionesContraColliders.collisionEnterBase -= value;
			}
		}

		event Action<ColisionBasicaV2> IColisionableContraColliders.collisionStayBase
		{
			add
			{
				m_HistorialColisionesContraColliders.collisionStayBase += value;
			}
			remove
			{
				m_HistorialColisionesContraColliders.collisionStayBase -= value;
			}
		}

		event Action<ColisionBasicaV2> IColisionableContraColliders.collisionExitBase
		{
			add
			{
				m_HistorialColisionesContraColliders.collisionExitBase += value;
			}
			remove
			{
				m_HistorialColisionesContraColliders.collisionExitBase -= value;
			}
		}

		event Action<Colision> IColisionableContraColliders<Colision>.collisionEnter
		{
			add
			{
				m_HistorialColisionesContraColliders.collisionEnter += value;
			}
			remove
			{
				m_HistorialColisionesContraColliders.collisionEnter -= value;
			}
		}

		event Action<Colision> IColisionableContraColliders<Colision>.collisionStay
		{
			add
			{
				m_HistorialColisionesContraColliders.collisionStay += value;
			}
			remove
			{
				m_HistorialColisionesContraColliders.collisionStay -= value;
			}
		}

		event Action<Colision> IColisionableContraColliders<Colision>.collisionExit
		{
			add
			{
				m_HistorialColisionesContraColliders.collisionExit += value;
			}
			remove
			{
				m_HistorialColisionesContraColliders.collisionExit -= value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_rigid = this.GetComponentNotNull<Rigidbody>();
			if (isKinematic.HasValue)
			{
				m_rigid.isKinematic = isKinematic.Value;
			}
		}

		public virtual void Init(HitPartEnum hitParte, Transform boneTarget, Skin VisualSkin)
		{
			m_PrioridadesDeObjetoEstimulado = this.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (m_PrioridadesDeObjetoEstimulado == null)
			{
				throw new ArgumentNullException("m_PrioridadesDeObjetoEstimulado", "m_PrioridadesDeObjetoEstimulado null reference.");
			}
			m_hitParte = hitParte;
			m_HistorialColisionesContraColliders = new HistorialDeCollisionesPhysicas<Colision>(this);
			m_HistorialColisionesContraColliders.collisionEnter += OnEnter;
			m_HistorialColisionesContraColliders.collisionStay += OnStay;
			m_HistorialColisionesContraColliders.collisionExit += OnExit;
			m_TouchedByCharacteres = new TouchedByObj(this, m_PrioridadesDeObjetoEstimulado, new TouchedBy<TocanteObjeto, HitSkin, Colision, TouchedBy<TocanteObjeto>.SkinTouchStats>.Config
			{
				buscarEn = TouchedBy<TocanteObjeto, HitSkin, Colision, TouchedBy<TocanteObjeto>.SkinTouchStats>.BuscarEn.colliders,
				buscarEnPadres = true
			});
			m_Saver = rigid.transform.GetComponentNotNull<EmulatedStepVelocitySaver>();
			m_myCharacter = GetComponentInParent<Character>();
			InitBasica(boneTarget, VisualSkin);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!base.isHitSkinInit)
			{
				Debug.LogWarning("Skin: " + GetType().Name + " no fue iniciada.", base.gameObject);
				throw new InvalidOperationException();
			}
			foreach (Collider skinCollider in skinColliders)
			{
				skinCollider.sharedMaterial = ownPhysicMaterial;
			}
		}

		public sealed override bool IsTouchedBy(ICharacter character, List<EstimuloTactil> toques)
		{
			return m_TouchedByCharacteres.ContieneEstimulosDeCharacter(character, toques);
		}

		public bool ContieneCollider(Collider collider)
		{
			return skinCollidersSet.Contains(collider);
		}

		protected virtual PhysicsMaterial ObtenerClonePhysicMaterial()
		{
			return UnityEngine.Object.Instantiate(Singleton<ColecionDePhysicsMaterials>.instance.skin);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_OwnPhysicMaterial != null)
			{
				UnityEngine.Object.DestroyImmediate(m_OwnPhysicMaterial);
			}
		}

		public void ObtenerCollider(List<Collider> result)
		{
			GetComponentsInChildren(result);
		}

		public sealed override void OnUpdateEvent1()
		{
			float num = m_modificableDeFriccionGeneral.ModificarValor(1f);
			if (!m_LastModFriccionGeneral.HasValue || !ExtendedMonoBehaviour.AlmostEqual(m_LastModFriccionGeneral.Value, num, 0.01f))
			{
				m_LastModFriccionGeneral = num;
				m_OwnPhysicMaterial.dynamicFriction = m_defaultDynamicFricc * num;
				m_OwnPhysicMaterial.staticFriction = m_defaultStaticFricc * num;
			}
			if (m_debugDrawDistanceBetweenSkinAndBone)
			{
				_ = rigid.transform.position;
				_ = base.boneTarget.position;
			}
			if (m_autofollowTarget)
			{
				FollowTargetBone();
			}
		}

		public sealed override void OnUpdateEvent2()
		{
			m_HistorialColisionesContraColliders.debugReport = customUpdatedConfig.profilePerformance;
			m_HistorialColisionesContraColliders.AfterCollision();
		}

		private void OnCollisionEnter(Collision collision)
		{
			_ = m_profileCollisionsEvents;
			this.onCollisionEnter?.Invoke(collision);
			m_HistorialColisionesContraColliders.OnCollisionEnter(collision);
			_ = m_profileCollisionsEvents;
		}

		private void OnCollisionStay(Collision collision)
		{
			_ = m_profileCollisionsEvents;
			this.onCollisionStay?.Invoke(collision);
			m_HistorialColisionesContraColliders.OnCollisionStay(collision);
			_ = m_profileCollisionsEvents;
		}

		private void OnCollisionExit(Collision collision)
		{
			_ = m_profileCollisionsEvents;
			this.onCollisionExit?.Invoke(collision);
			m_HistorialColisionesContraColliders.OnCollisionExit(collision);
			_ = m_profileCollisionsEvents;
		}

		bool IBasicUser<Colision, Collision>.PoblarColision(Colision fromPool, Collision collision)
		{
			BodyPartEnum? fixedPart = requiereBodyPartEnumCalculo;
			if (fixedPart.HasValue && !isDebug && !m_debugDrawColisionCalcules)
			{
				if (!collision.TryPromediarContactosRapido(m_promediarContactos, out var punto, out var contactNormal))
				{
					return false;
				}
				Vector3 surfaceNormal = -contactNormal;
				if (surfaceNormal.sqrMagnitude > 1E-06f)
				{
					if (m_debugLog)
					{
						MonoBehaviour.print("**partes Impactadas");
						MonoBehaviour.print(fixedPart.Value.ToString());
					}
					fromPool.Poblar(this, collision, surfaceNormal, punto, fixedPart.Value);
					return true;
				}
			}
			try
			{
				if (!CalcularPuntoYNormal(collision, null, out var hit, null, null, isDebug || m_debugDrawColisionCalcules))
				{
					return false;
				}
				CalcularPartesImpactadas(hit, m_temp);
				if (m_debugLog)
				{
					MonoBehaviour.print("**partes Impactadas");
					foreach (BodyPartEnum item in m_temp)
					{
						MonoBehaviour.print(item.ToString());
					}
				}
				fromPool.Poblar(this, collision, hit, m_temp);
				return true;
			}
			finally
			{
				m_temp.Clear();
			}
		}

		protected virtual void OnEnter(Colision collision)
		{
			if (isDebug || m_debugLog || m_debugDraw)
			{
				if (m_debugLog)
				{
					Debug.Log(base.name + "->OnEnter: parte impactada: " + collision.partesImpactadas[0].ToString() + ". impacto contra: " + collision.rigidbodyChocandonos.name, base.gameObject);
				}
				_ = m_debugDraw;
			}
			_ = m_debugDrawRelativeVelocity;
			_ = m_debugDrawImpulse;
			GameObject targetGo = collision.chocandonosTieneRigidbody ? collision.rigidbodyChocandonos.gameObject : collision.colliderChocandonos.gameObject;
			CachedSkinListeners targetEntry = GetCachedListeners(targetGo);
			ISkinOnCollisionEnterListiner[] enterListeners = targetEntry.enterListeners;
			for (int i = 0; i < enterListeners.Length; i++)
			{
				ISkinOnCollisionEnterListiner listener = enterListeners[i];
				if (listener != null && (!(listener is UnityEngine.Object uo) || uo != null))
				{
					listener.OnEnter(collision, this);
				}
			}
			GameObject colliderGo = collision.colliderChocandonos.gameObject;
			CachedSkinListeners colliderEntry = ReferenceEquals(colliderGo, targetGo) ? targetEntry : GetCachedListeners(colliderGo);
			IHitSkinCollisionListener hitListener = colliderEntry.hitListener;
			if (hitListener != null && (!(hitListener is UnityEngine.Object uo2) || uo2 != null))
			{
				hitListener.OnEnter(collision);
			}
		}

		protected virtual void OnStay(Colision collision)
		{
			if (isDebug || m_debugLog || m_debugDraw)
			{
				if (m_debugLog)
				{
					Debug.Log(base.name + "->OnStay: parte impactada: " + collision.partesImpactadas[0].ToString() + ". impacto contra: " + collision.rigidbodyChocandonos.name, base.gameObject);
				}
				_ = m_debugDraw;
			}
			_ = m_debugDrawRelativeVelocity;
			_ = m_debugDrawImpulse;
			GameObject targetGo = collision.chocandonosTieneRigidbody ? collision.rigidbodyChocandonos.gameObject : collision.colliderChocandonos.gameObject;
			CachedSkinListeners targetEntry = GetCachedListeners(targetGo);
			ISkinOnCollisionStayListiner[] stayListeners = targetEntry.stayListeners;
			for (int i = 0; i < stayListeners.Length; i++)
			{
				ISkinOnCollisionStayListiner listener = stayListeners[i];
				if (listener != null && (!(listener is UnityEngine.Object uo) || uo != null))
				{
					listener.OnStay(collision, this);
				}
			}
			GameObject colliderGo = collision.colliderChocandonos.gameObject;
			CachedSkinListeners colliderEntry = ReferenceEquals(colliderGo, targetGo) ? targetEntry : GetCachedListeners(colliderGo);
			IHitSkinCollisionListener hitListener = colliderEntry.hitListener;
			if (hitListener != null && (!(hitListener is UnityEngine.Object uo2) || uo2 != null))
			{
				hitListener.OnStay(collision);
			}
		}

		protected virtual void OnExit(Colision lastCollision)
		{
			if (base.applicationQuit)
			{
				return;
			}
			if (isDebug || m_debugLog || m_debugDraw)
			{
				if (m_debugLog)
				{
					Debug.Log(base.name + "->OnExit: parte impactada: " + lastCollision.partesImpactadas[0].ToString() + ". impacto contra: " + lastCollision.rigidbodyChocandonos.name, base.gameObject);
				}
				_ = m_debugDraw;
			}
			_ = m_debugDrawRelativeVelocity;
			_ = m_debugDrawImpulse;
			GameObject targetGo = null;
			if (lastCollision.chocandonosTieneRigidbody)
			{
				if ((bool)lastCollision.rigidbodyChocandonos)
				{
					targetGo = lastCollision.rigidbodyChocandonos.gameObject;
				}
			}
			else if ((bool)lastCollision.colliderChocandonos)
			{
				targetGo = lastCollision.colliderChocandonos.gameObject;
			}
			CachedSkinListeners targetEntry = null;
			if (targetGo != null)
			{
				targetEntry = GetCachedListeners(targetGo);
				ISkinOnCollisionExitListiner[] exitListeners = targetEntry.exitListeners;
				for (int i = 0; i < exitListeners.Length; i++)
				{
					ISkinOnCollisionExitListiner listener = exitListeners[i];
					if (listener != null && (!(listener is UnityEngine.Object uo) || uo != null))
					{
						listener.OnExit(lastCollision, this);
					}
				}
			}
			if (lastCollision.colliderChocandonos != null)
			{
				GameObject colliderGo = lastCollision.colliderChocandonos.gameObject;
				CachedSkinListeners colliderEntry = (targetEntry != null && ReferenceEquals(colliderGo, targetGo)) ? targetEntry : GetCachedListeners(colliderGo);
				IHitSkinCollisionListener hitListener = colliderEntry.hitListener;
				if (hitListener != null && (!(hitListener is UnityEngine.Object uo2) || uo2 != null))
				{
					hitListener.OnExit(lastCollision);
				}
			}
		}

		public sealed override bool TryCalcularPartesImpactadasDeCollision(Collision collision, Collider ownCollider, out RaycastHit hit, IList<BodyPartEnum> result, Vector3? impactDirection = null, Vector3? impactPoint = null, bool debugDraw = false)
		{
			if (!CalcularPuntoYNormal(collision, ownCollider, out hit, impactDirection, impactPoint, debugDraw))
			{
				return false;
			}
			return CalcularPartesImpactadas(hit, result);
		}

		public sealed override bool TryCalcularPartesImpactadasDeCollision(Vector3 collisionPunto, Vector3 collisionNormal, Collider ownCollider, out RaycastHit hit, IList<BodyPartEnum> result, bool debugDraw = false)
		{
			if (!CalcularPuntoYNormal(collisionPunto, collisionNormal, ownCollider, out hit, debugDraw))
			{
				return false;
			}
			return CalcularPartesImpactadas(hit, result);
		}

		protected bool CalcularPuntoYNormal(Collision collision, Collider ownCollider, out RaycastHit hit, Vector3? impactDirection = null, Vector3? impactPoint = null, bool debugDraw = false)
		{
			return collision.TryCastCollision(m_promediarContactos, castearDosDirecciones: true, out hit, ownCollider, impactDirection, impactPoint, debugDraw);
		}

		protected bool CalcularPuntoYNormal(Vector3 collisionPunto, Vector3 collisionNormal, Collider ownCollider, out RaycastHit hit, bool debugDraw = false)
		{
			return ExtendedMonoBehaviour.TryGetHitFormCollider(ownCollider, collisionPunto, collisionNormal, castBothDirections: true, out hit, ownCollider.contactOffset, 1f, debugDraw);
		}

		[Obsolete("ahora se devulven varias partes impactadas", true)]
		protected bool CalcularParteImpactada(Collision collision, RaycastHit hit, out BodyPartEnum parte)
		{
			throw new NotImplementedException();
		}

		protected abstract bool CalcularPartesImpactadas(RaycastHit hit, IList<BodyPartEnum> result);

		string IStepVelocitySaver.name => base.name;

		bool IStepVelocitySaver.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

		Transform IStepVelocitySaver.transform => base.transform;
	}
}
