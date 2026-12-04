using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.Skins;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public abstract class EmulatedHitSkin : HitSkinBasica, IUserDeCollisionesEmuladas<EmulatedHitSkin.Colision>, IBasicUser<EmulatedHitSkin.Colision, IColisionEmuladaData>, IEmualtedColisionable, IColisionableContraColliders, ICollisionable, IColisionableContraColliders<EmulatedHitSkin.Colision>, IEmulatedHitSkinEstimulablePorToques, IEstimulablePorToques, IComponentStartable
	{
		public delegate void OnColliderFound(Collider collider, object data, EmulatedHitSkin sender);

		public class Colision : ColisionEmuladaV2, IColisionContraBodyPartes
		{
			private BodyPartEnum[] m_paretesImpactadas = new BodyPartEnum[1];

			[SerializeField]
			[ReadOnlyUI]
			private bool m_usaPhysicsRelativeVelocity;

			[SerializeField]
			[ReadOnlyUI]
			private Vector3 m_PhysicsRelativeVelocity;

			private RaycastHit m_lastHit;

			public sealed override bool usaPhyscisVelocidadRelativa => m_usaPhysicsRelativeVelocity;

			public sealed override Vector3 physcisVelocidadRelativa => m_PhysicsRelativeVelocity;

			IReadOnlyList<BodyPartEnum> IColisionContraBodyPartes.partesImpactadas => m_paretesImpactadas;

			public void Poblar(EmulatedHitSkin skin, CollisionData dataDeCollicion, RaycastHit hit, bool isNormalInverted)
			{
				m_paretesImpactadas[0] = skin.parte;
				PoblarDesdeData(dataDeCollicion, hit.normal, hit.point, dataDeCollicion.ownSaver, skin.boneTarget);
				m_usaPhysicsRelativeVelocity = skin.UsaPhysicsRelativeVelocity(dataDeCollicion, dataDeCollicion.checker, hit, base.velocidadEmuladaRelativa, out m_PhysicsRelativeVelocity);
				m_lastHit = hit;
			}

			public void SumarRelativeVelocity(EmulatedHitSkin skin, CollisionData dataDeCollicion)
			{
				if (base.data != null)
				{
					m_usaPhysicsRelativeVelocity = skin.UsaPhysicsRelativeVelocity(dataDeCollicion, dataDeCollicion.checker, m_lastHit, base.velocidadEmuladaRelativa, out var physicsRelativeVelocity) || m_usaPhysicsRelativeVelocity;
					m_PhysicsRelativeVelocity += physicsRelativeVelocity;
				}
			}

			protected sealed override void OnClearEmulada()
			{
				m_paretesImpactadas[0] = BodyPartEnum.pecho;
				m_usaPhysicsRelativeVelocity = false;
			}
		}

		[Serializable]
		public class CollisionData : IColisionEmuladaData, IClearable
		{
			public ColliderCheckerBase checker;

			public Collider otherCollider;

			public Collider ownCollider;

			[SerializeField]
			private UnityEngine.Object m_saver;

			public IStepVelocitySaverEmulated ownSaver
			{
				get
				{
					return m_saver as IStepVelocitySaverEmulated;
				}
				set
				{
					m_saver = value as UnityEngine.Object;
				}
			}

			Collider IColisionEmuladaData.otherCollider => otherCollider;

			Collider IColisionEmuladaData.ownCollider => ownCollider;

			IStepVelocitySaverEmulated IColisionEmuladaData.ownSaver => ownSaver;

			void IClearable.Clear()
			{
				m_saver = null;
				otherCollider = null;
				ownCollider = null;
				checker = null;
			}
		}

		public abstract class ColliderCheckerBase
		{
			public float currentColliderEscala;

			public abstract Collider ownCollider { get; }

			public abstract IStepVelocitySaverEmulated saver { get; }

			public abstract int DoCheck(Collider[] results, int layerMask, QueryTriggerInteraction queryTriggerInteraction, float offsetMod);

			public void UpdateLossyScale()
			{
				currentColliderEscala = ownCollider.transform.localScale.Escala();
			}
		}

		public class TouchedBy<Ttocando> : TouchedBy<Ttocando, EmulatedHitSkin, Colision, TouchedBy<Ttocando>.SkinTouchStats> where Ttocando : TocanteObjeto
		{
			[Serializable]
			public sealed class SkinTouchStats : TouchStats
			{
				public override void Poblar(Ttocando touchingMono, EmulatedHitSkin touchedMono, IParteDelCuerpoHumanoPrioridades touchedMonoPrioridades, List<Colision> collisionesDelToque, bool limpiar)
				{
					base.Poblar(touchingMono, touchedMono, touchedMonoPrioridades, collisionesDelToque, limpiar);
				}

				protected override void CargarPartesTocadas()
				{
					AddParteEstimulada(((EmulatedHitSkin)base.estimulado).m_parte.ParseAParteHumana());
				}
			}

			public TouchedBy(EmulatedHitSkin skin, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, Config config)
				: base(skin, PrioridadesDeObjetoEstimulado, (IHistorialColisiones<Colision>)skin.m_HistorialColisionesContraColliders, config)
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

		[SerializeField]
		[ReadOnlyUI]
		protected bool m_doUpdate = true;

		public bool debugLogCollisionInfo;

		public bool debugDrawCollisionInfo;

		[SerializeField]
		[ReadOnlyUI]
		private BodyPartEnum m_parte;

		private Character m_myCharacter;

		private HistorialDeCollisionesEmuladas<Colision> m_HistorialColisionesContraColliders;

		private SimplePoolDeClearables<CollisionData> m_poolDeCollisionData = new SimplePoolDeClearables<CollisionData>();

		private TouchedBy<TocanteObjeto> m_TouchedBy;

		private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

		private Action<ColliderCheckerBase, int, Collider[], object> m_Procesador;

		private int m_layermask;

		private QueryTriggerInteraction m_QueryTriggerInteraction;

		private Collider[] resultsTEMP = new Collider[20];

		private static List<ISkinOnCollisionEnterListiner> m_enterListenersTemp = new List<ISkinOnCollisionEnterListiner>();

		private static List<ISkinOnCollisionStayListiner> m_stayListenersTemp = new List<ISkinOnCollisionStayListiner>();

		private static List<ISkinOnCollisionExitListiner> m_exiListenersTemp = new List<ISkinOnCollisionExitListiner>();

		public sealed override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.yieldFixedOnUpdateEmulacionDeEventosDeColision;

		public sealed override EstimuledBy touchedBy => m_TouchedBy;

		public BodyPartEnum parte => m_parte;

		public sealed override BodyPartEnum? requiereBodyPartEnumCalculo => m_parte;

		public BodyPartEnum bodyPart => m_parte;

		public event Action<IColisionEmuladaData> onContact;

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

		public override bool PointIsInside(Vector3 worldPoint)
		{
			return false;
		}

		protected void InitEmulated(BodyPartEnum Parte, Transform boneTarget, Skin VisualSkin)
		{
			m_Procesador = ProcesarCheckeo_Colliders;
			m_parte = Parte;
			m_HistorialColisionesContraColliders = new HistorialDeCollisionesEmuladas<Colision>(this);
			m_HistorialColisionesContraColliders.collisionEnter += OnEnter;
			m_HistorialColisionesContraColliders.collisionStay += OnStay;
			m_HistorialColisionesContraColliders.collisionExit += OnExit;
			m_PrioridadesDeObjetoEstimulado = this.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (m_PrioridadesDeObjetoEstimulado == null)
			{
				Debug.LogWarning("m_PrioridadesDeObjetoEstimulado null reference.", this);
				m_PrioridadesDeObjetoEstimulado = ParteDelCuerpoHumanoPrioridadesOnlyFixed.instanceFemenina;
			}
			m_TouchedBy = new TouchedBy<TocanteObjeto>(this, m_PrioridadesDeObjetoEstimulado, new TouchedBy<TocanteObjeto, EmulatedHitSkin, Colision, TouchedBy<TocanteObjeto>.SkinTouchStats>.Config
			{
				buscarEn = TouchedBy<TocanteObjeto, EmulatedHitSkin, Colision, TouchedBy<TocanteObjeto>.SkinTouchStats>.BuscarEn.colliders,
				buscarEnPadres = true
			});
			m_myCharacter = GetComponentInParent<Character>();
			InitBasica(boneTarget, VisualSkin);
			m_layermask = ObtenerLayersDeCasteo();
			m_QueryTriggerInteraction = ObtenerQueryTriggerInteraction();
			foreach (Collider item in skinCollidersSet)
			{
				item.gameObject.AddComponent<ColliderDeEmulatedHitSkin>().Init(this);
			}
		}

		public sealed override bool TryCalcularPartesImpactadasDeCollision(Vector3 collisionPunto, Vector3 collisionNormal, Collider ownCollider, out RaycastHit hit, IList<BodyPartEnum> result, bool debugDraw = false)
		{
			if (!ExtendedMonoBehaviour.TryGetHitFormCollider(ownCollider, collisionPunto, collisionNormal, castBothDirections: true, out hit, ownCollider.contactOffset, 1f, debugDraw))
			{
				return false;
			}
			result.Add(bodyPart);
			return true;
		}

		public sealed override bool TryCalcularPartesImpactadasDeCollision(Collision collision, Collider collider, out RaycastHit hit, IList<BodyPartEnum> result, Vector3? impactDirection = null, Vector3? impactPoint = null, bool debugDraw = false)
		{
			if (!collision.TryCastCollision(promediarContactos: true, castearDosDirecciones: true, out hit, collider, impactDirection, impactPoint, debugDraw))
			{
				return false;
			}
			result.Add(bodyPart);
			return true;
		}

		public bool ContieneCollider(Collider collider)
		{
			return skinCollidersSet.Contains(collider);
		}

		protected abstract IReadOnlyList<ColliderCheckerBase> ObtenerChecks();

		protected abstract int ObtenerLayersDeCasteo();

		protected abstract QueryTriggerInteraction ObtenerQueryTriggerInteraction();

		protected abstract bool DetectedColliderIsValid(Collider other);

		protected bool OwnerContineCollider(Collider col)
		{
			return base.owner?.ContineCollider(col) == true;
		}

		public sealed override bool IsTouchedBy(ICharacter character, List<EstimuloTactil> toques)
		{
			return m_TouchedBy.ContieneEstimulosDeCharacter(character, toques);
		}

		public void DoCheckPublic(OnColliderFound onFound, object data, float offsetMod)
		{
			if (onFound == null)
			{
				throw new ArgumentNullException("onFound", "onFound null reference.");
			}
			IReadOnlyList<ColliderCheckerBase> readOnlyList = ObtenerChecks();
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				ProcesarCheckeo(readOnlyList[i], m_layermask, m_QueryTriggerInteraction, GlobalUpdater.instancia.currentFixedUpdateIndex == 0, offsetMod, DoCheckPublic_Procesado, (onFound, data));
			}
		}

		private void DoCheckPublic_Procesado(ColliderCheckerBase check, int cantidad, Collider[] hits, object extradata)
		{
			(OnColliderFound, object) obj = ((OnColliderFound, object))extradata;
			OnColliderFound item = obj.Item1;
			object item2 = obj.Item2;
			for (int i = 0; i < cantidad; i++)
			{
				Collider collider = hits[i];
				item(collider, item2, this);
			}
		}

		protected void OnEnamularEventosDeCollisiones()
		{
			IReadOnlyList<ColliderCheckerBase> readOnlyList = ObtenerChecks();
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				ProcesarCheckeo(readOnlyList[i], m_layermask, m_QueryTriggerInteraction, GlobalUpdater.instancia.currentFixedUpdateIndex == 0, 1f, m_Procesador, null);
			}
			AfterProcesarCheckeo();
		}

		protected virtual void AfterProcesarCheckeo()
		{
		}

		protected void OnAfterFixedUpdate()
		{
			m_HistorialColisionesContraColliders.AfterCollision();
		}

		private void ProcesarCheckeo(ColliderCheckerBase check, int layerMask, QueryTriggerInteraction queryTriggerInteraction, bool esPrimierFixedStep, float offsetMod, Action<ColliderCheckerBase, int, Collider[], object> Procesador, object extradata)
		{
			if (check == null || check.saver == null)
			{
				return;
			}
			Collider ownCollider = check.ownCollider;
			if (ownCollider == null || !ownCollider.enabled || !ownCollider.gameObject.activeInHierarchy)
			{
				return;
			}
			int num = 0;
			try
			{
				if (esPrimierFixedStep)
				{
					check.UpdateLossyScale();
				}
				num = check.DoCheck(resultsTEMP, layerMask, queryTriggerInteraction, offsetMod);
				Procesador(check, num, resultsTEMP, extradata);
			}
			finally
			{
				Array.Clear(resultsTEMP, 0, num);
			}
		}

		private void ProcesarCheckeo_Colliders(ColliderCheckerBase check, int cantidad, Collider[] Hits, object extradata)
		{
			for (int i = 0; i < cantidad; i++)
			{
				Collider collider = Hits[i];
				Collider ownCollider = check.ownCollider;
				if (collider == ownCollider || collider.gameObject.tag == "IgnoreCollider" || OwnerContineCollider(collider) || !DetectedColliderIsValid(collider))
				{
					continue;
				}
				CollisionData item = m_poolDeCollisionData.GetItem();
				item.otherCollider = collider;
				item.ownCollider = ownCollider;
				item.ownSaver = check.saver;
				item.checker = check;
				IState<Colision, IColisionEmuladaData, Collider> state = (IState<Colision, IColisionEmuladaData, Collider>)m_HistorialColisionesContraColliders.currentState;
				if (!state.Contains(collider))
				{
					if (isDebug)
					{
						Debug.Log("Emulated Hit Skin " + base.name + ". onContact: " + collider.name, this);
					}
					this.onContact?.Invoke(item);
					m_HistorialColisionesContraColliders.OnCollisionEnter(item);
				}
				else
				{
					state.GetCollision(collider).SumarRelativeVelocity(this, item);
				}
				m_poolDeCollisionData.ReturnItem(item);
			}
		}

		public sealed override void OnUpdateEvent1()
		{
			try
			{
				if (m_doUpdate)
				{
					OnEnamularEventosDeCollisiones();
				}
			}
			finally
			{
				OnAfterFixedUpdate();
			}
		}

		bool IBasicUser<Colision, IColisionEmuladaData>.PoblarColision(Colision fromPool, IColisionEmuladaData data)
		{
			CollisionData collisionData = (CollisionData)data;
			RaycastHit? raycastHit = CheckCast(collisionData);
			if (!raycastHit.HasValue)
			{
				return false;
			}
			fromPool.Poblar(this, collisionData, raycastHit.Value, isNormalInverted: false);
			return true;
		}

		protected virtual void OnEnter(Colision collision)
		{
			if (debugLogCollisionInfo)
			{
				Debug.Log("OnEnter-> " + collision.colliderChocandonos);
			}
			_ = debugDrawCollisionInfo;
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
		}

		protected virtual void OnStay(Colision collision)
		{
			if (debugLogCollisionInfo)
			{
				Debug.Log("OnStay-> " + collision.colliderChocandonos);
			}
			_ = debugDrawCollisionInfo;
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
		}

		protected virtual void OnExit(Colision collision)
		{
			if (debugLogCollisionInfo)
			{
				Debug.Log("OnExit-> " + collision.colliderChocandonos);
			}
			_ = debugDrawCollisionInfo;
			if (collision.chocandonosTieneRigidbody)
			{
				collision.rigidbodyChocandonos?.GetComponents(m_exiListenersTemp);
			}
			else
			{
				collision.colliderChocandonos?.GetComponents(m_exiListenersTemp);
			}
			try
			{
				for (int i = 0; i < m_exiListenersTemp.Count; i++)
				{
					m_exiListenersTemp[i]?.OnExit(collision, this);
				}
			}
			finally
			{
				m_exiListenersTemp.Clear();
			}
		}

		private static RaycastHit? CheckCast(CollisionData data)
		{
			Collider collider = data?.otherCollider;
			Collider collider2 = data?.ownCollider;
			if (collider == null || collider2 == null)
			{
				return null;
			}
			Vector3 center = collider.bounds.center;
			Bounds bounds = collider2.bounds;
			Vector3 vector = bounds.center - center;
			Vector3 vector2 = vector.normalized;
			float magnitude = bounds.size.magnitude;
			if (vector2 == Vector3.zero)
			{
				vector = collider2.transform.position - collider.transform.position;
				vector2 = vector.normalized;
				if (vector2 == Vector3.zero)
				{
					vector2 = collider.transform.forward;
					vector = vector2 * magnitude;
				}
			}
			center += -vector2 * magnitude;
			Ray ray = new Ray(center, vector2);
			if (!collider2.Raycast(ray, out var hitInfo, vector.magnitude + magnitude))
			{
				return null;
			}
			return hitInfo;
		}

		protected abstract bool UsaPhysicsRelativeVelocity(IColisionEmuladaData data, ColliderCheckerBase checker, RaycastHit hit, Vector3 emulatedRelativeVelocity, out Vector3 physicsRelativeVelocity);
	}
}
