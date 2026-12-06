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

		private static List<ISkinOnCollisionEnterListiner> m_enterListenersTemp = new List<ISkinOnCollisionEnterListiner>();

		private static List<ISkinOnCollisionStayListiner> m_stayListenersTemp = new List<ISkinOnCollisionStayListiner>();

		private static List<ISkinOnCollisionExitListiner> m_exiListenersTemp = new List<ISkinOnCollisionExitListiner>();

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
			if (collision.chocandonosTieneRigidbody)
			{
				collision.rigidbodyChocandonos.GetComponents(m_enterListenersTemp);
			}
			else
			{
				collision.colliderChocandonos.GetComponents(m_enterListenersTemp);
			}
			try
			{
				for (int i = 0; i < m_enterListenersTemp.Count; i++)
				{
					m_enterListenersTemp[i]?.OnEnter(collision, this);
				}
			}
			finally
			{
				m_enterListenersTemp.Clear();
			}
			collision.colliderChocandonos.GetComponent<IHitSkinCollisionListener>()?.OnEnter(collision);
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
			if (collision.chocandonosTieneRigidbody)
			{
				collision.rigidbodyChocandonos.GetComponents(m_stayListenersTemp);
			}
			else
			{
				collision.colliderChocandonos.GetComponents(m_stayListenersTemp);
			}
			try
			{
				for (int i = 0; i < m_stayListenersTemp.Count; i++)
				{
					m_stayListenersTemp[i]?.OnStay(collision, this);
				}
			}
			finally
			{
				m_stayListenersTemp.Clear();
			}
			collision.colliderChocandonos.GetComponent<IHitSkinCollisionListener>()?.OnStay(collision);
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
			if (lastCollision.chocandonosTieneRigidbody)
			{
				if ((bool)lastCollision.rigidbodyChocandonos)
				{
					lastCollision.rigidbodyChocandonos.GetComponents(m_exiListenersTemp);
				}
			}
			else if ((bool)lastCollision.colliderChocandonos)
			{
				lastCollision.colliderChocandonos.GetComponents(m_exiListenersTemp);
			}
			try
			{
				for (int i = 0; i < m_exiListenersTemp.Count; i++)
				{
					m_exiListenersTemp[i]?.OnExit(lastCollision, this);
				}
			}
			finally
			{
				m_exiListenersTemp.Clear();
			}
			if (lastCollision.colliderChocandonos != null)
			{
				lastCollision.colliderChocandonos.GetComponent<IHitSkinCollisionListener>()?.OnExit(lastCollision);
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
