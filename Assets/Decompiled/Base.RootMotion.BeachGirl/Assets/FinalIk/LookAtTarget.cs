using System;
using UnityEngine;

namespace Assets.FinalIk
{
	[Serializable]
	public class LookAtTarget
	{
		[Serializable]
		public class Config
		{
			public bool puedeActualizarce = true;

			public bool usarMaxAngleDeVision = true;

			public float lookAtVelocityMod = 1f;

			public void CopyFrom(Config other)
			{
				if (other == this)
				{
					throw new InvalidOperationException();
				}
				puedeActualizarce = other.puedeActualizarce;
				usarMaxAngleDeVision = other.usarMaxAngleDeVision;
				lookAtVelocityMod = other.lookAtVelocityMod;
			}
		}

		public enum Tipo
		{
			None,
			transform,
			posicionGlobal,
			posicionLocal
		}

		public bool debugDraw;

		public Config config = new Config();

		[SerializeField]
		private Vector3 m_posicionGlobal;

		[SerializeField]
		private Vector3 m_vector;

		[SerializeField]
		private Transform m_Transform;

		[SerializeField]
		private Tipo m_Tipo;

		public Tipo tipo => m_Tipo;

		public Transform transform => m_Transform;

		public Vector3 vector => m_vector;

		public Vector3 posicionGlobal => m_posicionGlobal;

		public bool esValido
		{
			get
			{
				switch (m_Tipo)
				{
				case Tipo.None:
					return false;
				case Tipo.transform:
				case Tipo.posicionLocal:
					return m_Transform != null;
				case Tipo.posicionGlobal:
					return true;
				default:
					throw new ArgumentOutOfRangeException(m_Tipo.ToString());
				}
			}
		}

		public void Clear()
		{
			ClearTarget();
			config.lookAtVelocityMod = 1f;
		}

		private void ClearTarget()
		{
			m_Transform = null;
			m_Tipo = Tipo.None;
		}

		public void Set(Transform trasnform)
		{
			ClearTarget();
			if (trasnform == null)
			{
				throw new ArgumentNullException("trasnform", "trasnform null reference.");
			}
			m_Transform = trasnform;
			m_Tipo = Tipo.transform;
		}

		public void Set(Vector3 posicionGlobal)
		{
			ClearTarget();
			m_Tipo = Tipo.posicionGlobal;
			m_vector = posicionGlobal;
		}

		public void Set(Transform trasnform, Vector3 posicionLocal)
		{
			ClearTarget();
			if (trasnform == null)
			{
				throw new ArgumentNullException("trasnform", "trasnform null reference.");
			}
			m_Tipo = Tipo.posicionLocal;
			m_vector = posicionLocal;
			m_Transform = trasnform;
		}

		public void CopyFrom(LookAtTarget other)
		{
			if (other == this)
			{
				throw new InvalidOperationException();
			}
			ClearTarget();
			config.CopyFrom(other.config);
			m_vector = other.m_vector;
			m_Transform = other.m_Transform;
			m_Tipo = other.m_Tipo;
		}

		public void Update()
		{
			try
			{
				if (config.puedeActualizarce)
				{
					switch (m_Tipo)
					{
					case Tipo.None:
						throw new InvalidOperationException();
					case Tipo.transform:
						m_posicionGlobal = m_Transform.position;
						break;
					case Tipo.posicionGlobal:
						m_posicionGlobal = m_vector;
						break;
					case Tipo.posicionLocal:
						m_posicionGlobal = m_Transform.TransformPoint(m_vector);
						break;
					default:
						throw new ArgumentOutOfRangeException(m_Tipo.ToString());
					}
				}
			}
			finally
			{
				_ = debugDraw;
			}
		}
	}
}
