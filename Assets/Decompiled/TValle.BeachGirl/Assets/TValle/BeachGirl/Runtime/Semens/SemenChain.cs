using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.Abstracts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Puntos;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using InterfaceFields;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Semens
{
	public sealed class SemenChain : LinearChainDestruible<PuntoGenerico, PuntoGenerico.Configuracion>
	{
		public SemenPunto.Config semenPuntoConfig = new SemenPunto.Config();

		public TipoDeSemen semenPuntoTipo;

		[SerializeField]
		private Transform[] m_puntosTransform;

		[SerializeField]
		private List<SphereCollider> m_puntosColliders = new List<SphereCollider>();

		[SerializeField]
		private List<SemenPunto> m_semenPuntos = new List<SemenPunto>();

		private Dictionary<Transform, SemenPunto> m_puntoSemenDePunto = new Dictionary<Transform, SemenPunto>();

		private Dictionary<SemenPunto, int> m_indexDeSemenPunto = new Dictionary<SemenPunto, int>();

		[ConstraintType(typeof(ICharacter), true)]
		[SerializeField]
		private UnityEngine.Object m_owner;

		[ConstraintType(typeof(IPeneSimple), true)]
		[SerializeField]
		private UnityEngine.Object m_ownerPene;

		[SerializeField]
		private EmisorDeSemenChain m_EmisorDeSemenChain;

		[SerializeField]
		private UnityEngine.Object m_sender;

		private JointBodyAdmin m_lastPointJointBodyAdmin;

		private SemenPunto m_lastSemenPunto;

		private Dictionary<Transform, (Transform, Rigidbody)> m_SkeletonAndBodyDePunto = new Dictionary<Transform, (Transform, Rigidbody)>();

		public IReadOnlyList<SemenPunto> semenPuntos => m_semenPuntos;

		public override int cantidadDePuntos => m_puntosTransform.Length - 1;

		public EmisorDeSemenChain emisor => m_EmisorDeSemenChain;

		public UnityEngine.Object sender => m_sender;

		public ICharacter owner
		{
			get
			{
				return m_owner as ICharacter;
			}
			private set
			{
				m_owner = value as UnityEngine.Object;
			}
		}

		public IPeneSimple ownerPene
		{
			get
			{
				return m_ownerPene as IPeneSimple;
			}
			private set
			{
				m_ownerPene = value as UnityEngine.Object;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public void SetReferences(PuntoGenerico.Configuracion PuntosConfig, SemenPunto.Config SemenPuntoConfig, TipoDeSemen SemenPuntoTipo, ICharacter Owner, IPeneSimple OwnerPene, EmisorDeSemenChain Emisor, UnityEngine.Object Sender, IReadOnlyList<Transform> puntos)
		{
			if (puntos == null || puntos.Count == 0)
			{
				throw new InvalidOperationException("there are no semen points");
			}
			puntosConfig = PuntosConfig;
			semenPuntoTipo = SemenPuntoTipo;
			semenPuntoConfig = SemenPuntoConfig;
			owner = Owner;
			ownerPene = OwnerPene;
			m_EmisorDeSemenChain = Emisor;
			m_sender = Sender;
			m_puntosTransform = puntos.ToArray();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			while (owner == null)
			{
				owner = CurrentMainCharacter<CurrentMainChar, MainChar>.current.character;
			}
			for (int i = 0; i < m_puntosTransform.Length; i++)
			{
				Transform transform = m_puntosTransform[i];
				Transform transform2 = transform.FindDeepChildStartWith("Bone1");
				Transform obj = transform2.Copy("Body");
				obj.parent = transform;
				Rigidbody item = obj.gameObject.AddComponent<Rigidbody>();
				m_SkeletonAndBodyDePunto.Add(transform, (transform2, item));
			}
			Transform transform3 = m_puntosTransform[m_puntosTransform.Length - 1];
			LoadPuntos();
			m_lastSemenPunto = AddPunto(transform3);
			StartPoints();
			m_lastPointJointBodyAdmin = m_SkeletonAndBodyDePunto[transform3].Item2.GetComponentNotNull<JointBodyAdmin>();
			m_lastPointJointBodyAdmin.configuracion = puntosConfig.jointBodyAdmin;
			AddCollider(m_lastPointJointBodyAdmin.ownTransform);
			m_lastPointJointBodyAdmin.Fix();
			InitSemenPuntos();
			StartSemenPuntos();
			base.transform.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = ConfiguracionGlobal.layersStatic.touchingHand;
			});
			IgnorarCollisiones();
			for (int num = 0; num < m_semenPuntos.Count; num++)
			{
				m_semenPuntos[num].transform.parent = null;
			}
			GlobalUpdater.instancia.Invokar(SelfDestroy, 1f);
		}

		private void SelfDestroy()
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}

		protected override Transform GetCharBoneTargetTransformOfPoint(int index)
		{
			Transform key = m_puntosTransform[index];
			return m_SkeletonAndBodyDePunto[key].Item1;
		}

		protected override Transform GetJointTransformOfPoint(int index)
		{
			Transform key = m_puntosTransform[index];
			return m_SkeletonAndBodyDePunto[key].Item2.transform;
		}

		protected override Transform GetTargetBodyTransformOfPoint(int index)
		{
			Transform key = m_puntosTransform[index + 1];
			return m_SkeletonAndBodyDePunto[key].Item2.transform;
		}

		protected override void CustomizarPunto(PuntoGenerico punto, int index)
		{
			base.CustomizarPunto(punto, index);
			punto.isInverted = false;
			SemenPunto key = AddPunto(m_puntosTransform[index]);
			m_indexDeSemenPunto.Add(key, index);
		}

		private SemenPunto AddPunto(Transform trans)
		{
			SemenPunto componentNotNull = trans.GetComponentNotNull<SemenPunto>();
			componentNotNull.SetTipo(semenPuntoTipo);
			m_semenPuntos.Add(componentNotNull);
			m_puntoSemenDePunto.Add(trans, componentNotNull);
			componentNotNull.config = semenPuntoConfig;
			return componentNotNull;
		}

		protected override void AfterStartPoint(PuntoGenerico point)
		{
			base.AfterStartPoint(point);
			AddCollider(point.jointTransform);
		}

		private void AddCollider(Transform trans)
		{
			SphereCollider sphereCollider = trans.gameObject.AddComponent<SphereCollider>();
			sphereCollider.contactOffset = semenPuntoConfig.colliderRadius / 2f;
			sphereCollider.radius = semenPuntoConfig.colliderRadius;
			switch (semenPuntoTipo)
			{
			case TipoDeSemen.semen:
				sphereCollider.sharedMaterial = Singleton<ColecionDePhysicsMaterials>.instance.semen;
				break;
			case TipoDeSemen.water:
				sphereCollider.sharedMaterial = Singleton<ColecionDePhysicsMaterials>.instance.water;
				break;
			case TipoDeSemen.lubricante:
				sphereCollider.sharedMaterial = Singleton<ColecionDePhysicsMaterials>.instance.lube;
				break;
			default:
				throw new ArgumentOutOfRangeException(semenPuntoTipo.ToString());
			}
			m_puntosColliders.Add(sphereCollider);
		}

		private void InitSemenPuntos()
		{
			for (int i = 0; i < m_semenPuntos.Count; i++)
			{
				Transform key = m_puntosTransform[i];
				SemenPunto previus = null;
				SemenPunto next = null;
				if (i > 0)
				{
					previus = m_semenPuntos[i - 1];
				}
				if (!i.IsLastIndex(m_semenPuntos.Count))
				{
					next = m_semenPuntos[i + 1];
				}
				SemenPunto semenPunto = m_semenPuntos[i];
				semenPunto.Init(owner, ownerPene, i, previus, next, m_SkeletonAndBodyDePunto[key].Item2, m_puntosColliders[i], semenPunto.GetComponentInChildren<Renderer>());
			}
		}

		private void StartSemenPuntos()
		{
			for (int i = 0; i < m_semenPuntos.Count; i++)
			{
				m_semenPuntos[i].ManualStart();
			}
		}

		private void IgnorarCollisiones()
		{
			ExtendedMonoBehaviour.IgnorarCollisionesV2(m_puntosColliders);
		}

		public override void FixEnOrdenAsc()
		{
			base.FixEnOrdenAsc();
			m_lastPointJointBodyAdmin.Fix();
		}

		public override void KillForces()
		{
			base.KillForces();
			m_lastPointJointBodyAdmin.KillForces();
		}
	}
}
