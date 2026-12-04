using System;
using Assets._ReusableScripts.Controllers;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	public class AperturaDeBocaSegunAnchoDePenetracion : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public Vector3 entradaDownward = Vector3.down;
		}

		public Config config = new Config();

		private Transform m_root;

		private BocaHole m_hole;

		private Vector3 m_initialLocalRectDirection;

		private float m_initialLocalRectDirectionMag;

		private IControladorDeJaw m_controladorDeJaw;

		[SerializeField]
		private ModificadorDeFloat m_modAperturaJaw;

		private Vector3 m_current12_virtuaPosition;

		private Vector3 m_current6_virtuaPosition;

		private Vector3 m_currentRectAngleIntersection;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.afterFixedUpdates1;

		public IControladorDeJaw controladorDeJaw => m_controladorDeJaw;

		public Vector3 current12_virtuaPosition => m_current12_virtuaPosition;

		public Vector3 current6_virtuaPosition => m_current6_virtuaPosition;

		public Vector3 currentRectAngleIntersection => m_currentRectAngleIntersection;

		public float currentJawAngleFromWalls => m_modAperturaJaw.valor.valor;

		public event Action<AperturaDeBocaSegunAnchoDePenetracion> updated;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_hole = GetComponentInChildren<BocaHole>();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
			m_controladorDeJaw = this.GetComponentEnRoot<IControladorDeJaw>();
			if (m_controladorDeJaw == null)
			{
				throw new ArgumentNullException("m_controladorDeJaw", "m_controladorDeJaw null reference.");
			}
			if (m_controladorDeJaw.isStared)
			{
				JawControStared(m_hole);
			}
			else
			{
				m_controladorDeJaw.stared += JawControStared;
			}
			if (m_hole.isStared)
			{
				HoleStared(m_hole);
			}
			else
			{
				m_hole.stared += HoleStared;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_modAperturaJaw.TryRemoverDeOwner();
		}

		private void HoleStared(object hole)
		{
			m_root = base.transform.FindDeepChild(MapaSingleton<MapaSingletonDeFemaleBones>.instance.LabiosRoot);
			Transform transform = m_hole._12.otherBody.transform;
			m_initialLocalRectDirection = m_root.InverseTransformPoint(transform.position);
			m_initialLocalRectDirectionMag = m_initialLocalRectDirection.magnitude;
			m_initialLocalRectDirection = m_initialLocalRectDirection.normalized;
		}

		private void JawControStared(object hole)
		{
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = m_controladorDeJaw.ObtenerOrdenesDeID("x", ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto);
			m_modAperturaJaw = ordenesDeID.modificable.ObtenerModificadorNotNull(this);
		}

		public override void OnUpdateEvent1()
		{
			if (!m_controladorDeJaw.isStared || !m_hole.isStared)
			{
				return;
			}
			m_modAperturaJaw.valor.valor = 0f;
			float maxLimpiaLocalHole = m_hole.estadoDePuntos.actualLocal.maxLimpiaLocalHole;
			try
			{
				if (!((double)maxLimpiaLocalHole <= 0.0001))
				{
					m_current12_virtuaPosition = m_initialLocalRectDirection * m_initialLocalRectDirectionMag;
					Quaternion quaternion = Quaternion.Inverse(m_root.rotation) * m_hole.entradaTransform.rotation;
					m_current6_virtuaPosition = m_current12_virtuaPosition + quaternion * config.entradaDownward * maxLimpiaLocalHole;
					if (!Math3d.LinePlaneIntersection(out m_currentRectAngleIntersection, Vector3.zero, m_current6_virtuaPosition.normalized, m_initialLocalRectDirection, m_current12_virtuaPosition))
					{
						throw new InvalidOperationException("No se pudo calcular la Intersection");
					}
					float num = Mathf.Acos(m_current12_virtuaPosition.magnitude / m_currentRectAngleIntersection.magnitude);
					num *= 57.29578f;
					m_modAperturaJaw.valor.valor = num;
				}
			}
			finally
			{
				this.updated?.Invoke(this);
			}
		}
	}
}
