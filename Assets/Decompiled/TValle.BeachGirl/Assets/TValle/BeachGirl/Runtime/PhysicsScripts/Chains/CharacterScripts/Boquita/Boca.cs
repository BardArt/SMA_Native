using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	public sealed class Boca : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		[Range(0f, 1f)]
		private float sellamientoCastOffsetMod = 0.425f;

		private BocaHole m_hole;

		private LabiosChain m_labios;

		private List<Collider> m_allColliders = new List<Collider>();

		private LabiosSuckPose m_LabiosSuckPose;

		private int m_layer;

		private int m_holeLayer;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_presionEstaAisladaFrame;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_presionEstaAisladaBuffered;

		[SerializeField]
		[ReadOnlyUI]
		private float m_suckWeightAlSellar = -1f;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_suckWeightAlSellarCalculed;

		[SerializeField]
		[ReadOnlyUI]
		private float m_aisladoWeight;

		[SerializeField]
		private BufferedCoolDown m_asiladaBuffer = new BufferedCoolDown();

		private int m_LayerDeCheckAisladaBoca;

		private int m_ignoreAllLayer;

		public bool presionEstaAislada => m_presionEstaAisladaBuffered;

		public float aisladoWeight => m_aisladoWeight;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.afterFixedUpdates1;

		public List<Collider> allColliders => m_allColliders;

		public BocaHole hole
		{
			get
			{
				if ((object)m_hole == null)
				{
					m_hole = GetComponentInChildren<BocaHole>();
				}
				return m_hole;
			}
		}

		public LabiosChain labios
		{
			get
			{
				if ((object)m_labios == null)
				{
					m_labios = GetComponentInChildren<LabiosChain>();
				}
				return m_labios;
			}
		}

		public LabiosSuckPose labiosSuckPose
		{
			get
			{
				if ((object)m_LabiosSuckPose == null)
				{
					m_LabiosSuckPose = GetComponentInChildren<LabiosSuckPose>();
				}
				return m_LabiosSuckPose;
			}
		}

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			m_asiladaBuffer.bufferTime = 0.1f;
			m_asiladaBuffer.bufferResetTime = 0.025f;
		}

		protected override void AwakeUnityEvent()
		{
			m_LabiosSuckPose = GetComponent<LabiosSuckPose>();
			if (m_LabiosSuckPose == null)
			{
				throw new ArgumentNullException("m_LabiosSuckPose", "m_LabiosSuckPose null reference.");
			}
			m_layer = Singleton<ConfiguracionGeneral>.instance.layers.holeExtras;
			m_holeLayer = Singleton<ConfiguracionGeneral>.instance.layers.holePrimario;
			base.transform.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = m_layer;
			});
			hole.transform.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = m_holeLayer;
			});
			base.AwakeUnityEvent();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_suckWeightAlSellarCalculed = false;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!hole.isStared)
			{
				hole.ManualStart();
			}
			if (labios.enabled && !labios.isStared)
			{
				labios.ManualStart();
			}
			GetComponentsInChildren(includeInactive: true, m_allColliders);
			IgnoreAllSelfCollisions();
			m_LayerDeCheckAisladaBoca = Singleton<ConfiguracionGeneral>.instance.layers.layerToMaleInteractionAll | m_labios.puntos[0].puntoCollider.main.gameObject.layer.ToLayerMask();
			m_ignoreAllLayer = Singleton<ConfiguracionGeneral>.instance.layers.ignoreAll;
		}

		public sealed override void OnUpdateEvent1()
		{
			UpdateSelladoState();
			bool signalExiste = m_presionEstaAisladaFrame != m_presionEstaAisladaBuffered;
			if (!m_asiladaBuffer.IsBuffered(signalExiste, out var _))
			{
				m_presionEstaAisladaBuffered = m_presionEstaAisladaFrame;
			}
			if (m_presionEstaAisladaFrame || m_presionEstaAisladaBuffered)
			{
				if (m_suckWeightAlSellar >= 0f)
				{
					m_aisladoWeight = Mathf.Lerp(0.1f, 1f, Mathf.InverseLerp(m_suckWeightAlSellar, 1f, m_LabiosSuckPose.currentWeight).InPow(2f));
				}
				else
				{
					m_aisladoWeight = 0.1f;
				}
			}
			else
			{
				m_aisladoWeight = 0f;
			}
		}

		private void UpdateSelladoState()
		{
			m_presionEstaAisladaFrame = BocaEstaSellado();
			if (m_presionEstaAisladaFrame && !m_suckWeightAlSellarCalculed)
			{
				m_suckWeightAlSellar = Mathf.Clamp(m_LabiosSuckPose.currentWeight, 0f, 0.9999f);
				m_suckWeightAlSellarCalculed = true;
			}
			if (!m_presionEstaAisladaFrame && !m_presionEstaAisladaBuffered)
			{
				m_suckWeightAlSellar = -1f;
				m_suckWeightAlSellarCalculed = false;
			}
		}

		public bool BocaEstaSellado()
		{
			IReadOnlyList<LabioPoint> puntos = m_labios.puntos;
			int count = puntos.Count;
			bool result = true;
			for (int i = 0; i < count; i++)
			{
				LabioPointCollider puntoCollider = puntos[i].puntoCollider;
				SphereCollider main = puntoCollider.main;
				int layer = main.gameObject.layer;
				main.gameObject.layer = m_ignoreAllLayer;
				bool num = PhysicsCast.CheckCollider(main, puntoCollider.escala, puntoCollider.contactOffset * sellamientoCastOffsetMod, m_LayerDeCheckAisladaBoca, QueryTriggerInteraction.Ignore);
				main.gameObject.layer = layer;
				if (!num)
				{
					result = false;
					break;
				}
			}
			return result;
		}

		public void IgnoreAllSelfCollisions()
		{
			m_allColliders.Colisionar(delegate(Collider a, Collider b)
			{
				Physics.IgnoreCollision(a, b);
			});
		}
	}
}
