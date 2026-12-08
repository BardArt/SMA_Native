using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public abstract class ColisionBasicaV2 : IClearable, IColisionDataInyector
	{
		private static readonly Dictionary<Rigidbody, IStepVelocitySaverEmulated> s_velocitySaverCache = new Dictionary<Rigidbody, IStepVelocitySaverEmulated>(256);

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetVelocitySaverCache()
		{
			s_velocitySaverCache.Clear();
		}

		private static IStepVelocitySaverEmulated GetOrAddVelocitySaver(Rigidbody rb)
		{
			if (s_velocitySaverCache.TryGetValue(rb, out var cached) && (!(cached is UnityEngine.Object unityObj) || unityObj != null))
			{
				return cached;
			}
			if (!rb.TryGetComponent<IStepVelocitySaverEmulated>(out var saver))
			{
				saver = rb.gameObject.AddComponent<EmulatedStepVelocitySaver>();
			}
			if (s_velocitySaverCache.Count > 2048)
			{
				s_velocitySaverCache.Clear();
			}
			s_velocitySaverCache[rb] = saver;
			return saver;
		}
		private IStepVelocitySaverEmulated m_nosotrosSaver;

		private IStepVelocitySaverEmulated m_otherRigidbodySaver;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_velocidadEmuladaRelativa;

		private float? m_velocidadMagEmuladaRelativa;

		[SerializeField]
		[ReadOnlyUI]
		private TipoDeColision m_Tipo;

		[SerializeField]
		[ReadOnlyUI]
		private Vector m_point;

		[SerializeField]
		[ReadOnlyUI]
		private Vector m_normalDeSuperficie;

		[NonSerialized]
		private bool m_poblado;

		public abstract bool usaPhyscisVelocidadRelativa { get; }

		public abstract Vector3 physcisVelocidadRelativa { get; }

		public bool chocandonosTieneRigidbody => otherVelocitySaver.usaRigidBody;

		public abstract Collider colliderChocandonos { get; }

		public abstract Rigidbody rigidbodyChocandonos { get; }

		public IStepVelocitySaverEmulated nosotrosVelocitySaver => m_nosotrosSaver;

		public IStepVelocitySaverEmulated otherVelocitySaver => m_otherRigidbodySaver;

		public bool poblado => m_poblado;

		public Vector point => m_point;

		public Vector normalDeSuperficie => m_normalDeSuperficie;

		public Vector3 velocidadEmuladaRelativa => m_velocidadEmuladaRelativa;

		public float velocidadMagEmuladaRelativa
		{
			get
			{
				if (!m_velocidadMagEmuladaRelativa.HasValue)
				{
					m_velocidadMagEmuladaRelativa = m_velocidadEmuladaRelativa.magnitude;
				}
				return m_velocidadMagEmuladaRelativa.Value;
			}
		}

		public TipoDeColision tipo => m_Tipo;

		TipoDeColision IColisionDataInyector.tipo
		{
			get
			{
				return m_Tipo;
			}
			set
			{
				m_Tipo = value;
			}
		}

		protected void Poblar(Vector3 normalDeSuperficieGlobal, Vector3 puntoGlobal, IStepVelocitySaverEmulated nosotrosSaver)
		{
			if (ExtendedMonoBehaviour.AlmostEqual(Vector3.zero, normalDeSuperficieGlobal))
			{
				throw new InvalidOperationException("normal de la collision es zero o casi zero");
			}
			if (m_poblado)
			{
				throw new InvalidOperationException("poblando una collision dos veces antes de limpiarla");
			}
			m_poblado = true;
			m_nosotrosSaver = nosotrosSaver;
			m_point.Poblar(Vector.TipoDeVector.punto, puntoGlobal);
			m_normalDeSuperficie.Poblar(Vector.TipoDeVector.normal, normalDeSuperficieGlobal);
			PoblarVelocidadesEmuladas();
		}

		protected void Poblar(Transform referenciaParaVectores, Vector3 normalDeSuperficieGlobal, Vector3 puntoGlobal, IStepVelocitySaverEmulated nosotrosSaver)
		{
			if (m_poblado)
			{
				throw new InvalidOperationException("poblando una collision dos veces antes de limpiarla");
			}
			m_poblado = true;
			m_nosotrosSaver = nosotrosSaver;
			m_point.Poblar(Vector.TipoDeVector.punto, puntoGlobal, referenciaParaVectores);
			m_normalDeSuperficie.Poblar(Vector.TipoDeVector.normal, normalDeSuperficieGlobal, referenciaParaVectores);
			PoblarVelocidadesEmuladas();
		}

		private void PoblarVelocidadesEmuladas()
		{
			if (m_nosotrosSaver == null)
			{
				throw new ArgumentNullException("nosotrosSaver", "nosotrosSaver null reference.");
			}
			Rigidbody otherRigid = rigidbodyChocandonos;
			if (otherRigid != null)
			{
				m_otherRigidbodySaver = GetOrAddVelocitySaver(otherRigid);
				if (m_otherRigidbodySaver == m_nosotrosSaver)
				{
					throw new InvalidOperationException();
				}
			}
			SetStepEmulatedRelativeVelocity();
		}

		private void SetStepEmulatedRelativeVelocity()
		{
			if (m_otherRigidbodySaver == null)
			{
				m_velocidadEmuladaRelativa = Vector3.zero;
				return;
			}
			Vector3 metrosPorSegundo = m_nosotrosSaver.metrosPorSegundo;
			Vector3 metrosPorSegundo2 = m_otherRigidbodySaver.metrosPorSegundo;
			m_velocidadEmuladaRelativa = metrosPorSegundo2 - metrosPorSegundo;
		}

		public void Clear()
		{
			m_poblado = false;
			m_nosotrosSaver = null;
			m_otherRigidbodySaver = null;
			m_normalDeSuperficie = default(Vector);
			m_point = default(Vector);
			m_velocidadMagEmuladaRelativa = null;
			m_velocidadEmuladaRelativa = Vector3.zero;
			m_Tipo = TipoDeColision.stay;
			OnClear();
		}

		protected abstract void OnClear();
	}
}
