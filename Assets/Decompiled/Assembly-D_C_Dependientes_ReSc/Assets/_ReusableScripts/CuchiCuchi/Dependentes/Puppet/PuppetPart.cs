using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.PhysicsScripts;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	[RequireComponent(typeof(Rigidbody))]
	public class PuppetPart : CustomUpdatedMonobehaviourBase, IUserDeCollisionesPhysicas<PuppetPart.PartColision>, IBasicUser<PuppetPart.PartColision, Collision>, IStepVelocitySaverEmulated, IStepVelocitySaver, ISideable, IBoneReferenceable, IMuscleCollidersUpdater, ITouchablePuppetParte, IPuppetParte, IComponentEnabable, IHistorialColisionesEventos
	{
		public sealed class TouchedBy<T> : TouchedBy<T, PuppetPart, PartColision, TouchedBy<T>.PartTouchStats> where T : TocanteObjeto
		{
			[Serializable]
			public sealed class PartTouchStats : TouchStats
			{
				public List<PartColision> collisionesContraPuppetPart => base.collisions;

				public PuppetPart parteEstimulada => base.touched;

				protected override void CargarPartesTocadas()
				{
					List<PartColision> list = base.collisions;
					for (int i = 0; i < list.Count; i++)
					{
						ParteDelCuerpoHumano parte = list[i].parte.ParseAParteHumana();
						AddParteEstimulada(parte);
					}
				}
			}

			public TouchedBy(PuppetPart owner, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, HistorialDeCollisionesPhysicas<PartColision> historial, Config config)
				: base(owner, PrioridadesDeObjetoEstimulado, (IHistorialColisiones<PartColision>)historial, config)
			{
			}
		}

		public sealed class PartColision : ColisionPhysicaV2
		{
			public PuppetParte parte { get; private set; }

			public void Poblar(Collision collision, PuppetPart part, PuppetParte parte)
			{
				collision.PromediarPuntoYNormalDeCollision(out var punto, out var normal);
				this.parte = parte;
				PoblarDesdeCollision(collision, normal, punto, part, part.m_muscle.target);
			}

			protected sealed override void OnClearPhysica()
			{
				parte = PuppetParte.spine2;
			}
		}

		[ReadOnlyUI]
		[SerializeField]
		private bool m_administrarMateriales;

		private Side m_side;

		private Rigidbody m_Rigidbody;

		private HistorialDeCollisionesPhysicas<PartColision> m_historial;

		[ReadOnlyUI]
		[SerializeField]
		private PuppetParte m_parte;

		[ReadOnlyUI]
		[SerializeField]
		private Muscle m_muscle;

		private Character m_Character;

		private EmulatedStepVelocitySaver m_Saver;

		[NonSerialized]
		private TouchedBy<TocanteObjeto> m_TouchedBy;

		private CorrectorDeMasaParaMusculo m_CorrectorDeMasaParaMusculo;

		private PuppetPartMainColliderVolumer m_PuppetPartMainColliderScaler;

		private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

		public Side side => m_side;

		public IMassModifier massModifier => m_Saver.massModifier;

		public Vector3 velocidadEnDeltaTime => m_Saver.velocidadEnDeltaTime;

		[Obsolete("", true)]
		public Vector3 velocidadEnFixedDeltaTime => m_Saver.velocidadEnFixedDeltaTime;

		public Vector3 metrosPorSegundo => m_Saver.metrosPorSegundo;

		public bool usaRigidBody => m_Saver.usaRigidBody;

		public Vector3 physicsMetrosPorSegundo => m_Saver.physicsMetrosPorSegundo;

		public Muscle muscle => m_muscle;

		public sealed override int updateEvent1Index => 28;

		public sealed override int updateEvent6Index => 69;

		public Rigidbody rigid => m_Rigidbody;

		public PuppetPartMainColliderVolumer mainColliderScaler => m_PuppetPartMainColliderScaler;

		Transform IBoneReferenceable.bone => muscle.target;

		public IHistorialColisiones<PartColision> historial => m_historial;

		public Character character => m_Character;

		public event Action<Collision> onCollisionEnter;

		public event Action<Collision> onCollisionStay;

		public event Action<Collision> onCollisionExit;

		public event Action<ColisionBasicaV2> collisionEnterBase
		{
			add
			{
				m_historial.collisionEnterBase += value;
			}
			remove
			{
				m_historial.collisionEnterBase -= value;
			}
		}

		public event Action<ColisionBasicaV2> collisionStayBase
		{
			add
			{
				m_historial.collisionStayBase += value;
			}
			remove
			{
				m_historial.collisionStayBase -= value;
			}
		}

		public event Action<ColisionBasicaV2> collisionExitBase
		{
			add
			{
				m_historial.collisionExitBase += value;
			}
			remove
			{
				m_historial.collisionExitBase -= value;
			}
		}

		public event Action<PartColision> collisionEnter
		{
			add
			{
				m_historial.collisionEnter += value;
			}
			remove
			{
				m_historial.collisionEnter -= value;
			}
		}

		public event Action<PartColision> collisionStay
		{
			add
			{
				m_historial.collisionStay += value;
			}
			remove
			{
				m_historial.collisionStay -= value;
			}
		}

		public event Action<PartColision> collisionExit
		{
			add
			{
				m_historial.collisionExit += value;
			}
			remove
			{
				m_historial.collisionExit -= value;
			}
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = this.GetComponentEnRoot<Character>();
			m_Saver = this.GetComponentNotNull<EmulatedStepVelocitySaver>();
			m_Rigidbody = GetComponent<Rigidbody>();
			m_CorrectorDeMasaParaMusculo = this.GetComponentNotNull<CorrectorDeMasaParaMusculo>();
			m_CorrectorDeMasaParaMusculo.weigthSumando = 0.85f;
			m_CorrectorDeMasaParaMusculo.weigthRestando = 0.75f;
			m_PuppetPartMainColliderScaler = this.GetComponentNotNull<PuppetPartMainColliderVolumer>();
			SetInicializable();
			SetManualStart();
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_administrarMateriales)
			{
				SetDefaultMaterial();
			}
		}

		public void Init(PuppetParte parte, Muscle muscle, Side side, bool administrarMateriales, bool estimulable)
		{
			m_administrarMateriales = administrarMateriales;
			m_side = side;
			m_parte = parte;
			m_muscle = muscle;
			m_historial = new HistorialDeCollisionesPhysicas<PartColision>(this);
			m_PrioridadesDeObjetoEstimulado = this.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (m_PrioridadesDeObjetoEstimulado == null)
			{
				throw new ArgumentNullException("m_PrioridadesDeObjetoEstimulado", "m_PrioridadesDeObjetoEstimulado null reference.");
			}
			if (estimulable)
			{
				m_TouchedBy = new TouchedBy<TocanteObjeto>(this, m_PrioridadesDeObjetoEstimulado, m_historial, new TouchedBy<TocanteObjeto, PuppetPart, PartColision, TouchedBy<TocanteObjeto>.PartTouchStats>.Config
				{
					buscarEn = TouchedBy<TocanteObjeto, PuppetPart, PartColision, TouchedBy<TocanteObjeto>.PartTouchStats>.BuscarEn.rigids,
					buscarEnPadres = true
				});
			}
			Initialize();
			ManualStart();
		}

		public bool IsTouchedBy(ICharacter character, List<EstimuloTactil> toques)
		{
			if (m_TouchedBy == null)
			{
				return false;
			}
			return m_TouchedBy.ContieneEstimulosDeCharacter(character, toques);
		}

		bool IBasicUser<PartColision, Collision>.PoblarColision(PartColision fromPool, Collision collision)
		{
			fromPool.Poblar(collision, this, m_parte);
			return true;
		}

		public void SetDefaultMaterial()
		{
			for (int i = 0; i < muscle.colliders.Length; i++)
			{
				muscle.colliders[i].sharedMaterial = Singleton<ColecionDePhysicsMaterials>.instance.skinNoBounce;
			}
		}

		public sealed override void OnUpdateEvent6()
		{
			m_TouchedBy?.Update_();
		}

		public sealed override void OnUpdateEvent1()
		{
			m_historial.AfterCollision();
		}

		private void OnCollisionEnter(Collision collision)
		{
			m_historial.OnCollisionEnter(collision);
		}

		private void OnCollisionStay(Collision collision)
		{
			m_historial.OnCollisionStay(collision);
		}

		private void OnCollisionExit(Collision collision)
		{
			m_historial.OnCollisionExit(collision);
		}

		public void UpdateColliders()
		{
			m_muscle.UpdateColliders();
			if (m_administrarMateriales)
			{
				SetDefaultMaterial();
			}
		}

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
