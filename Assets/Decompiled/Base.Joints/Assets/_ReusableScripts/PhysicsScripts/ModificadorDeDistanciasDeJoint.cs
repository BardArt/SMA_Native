using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[Serializable]
	public class ModificadorDeDistanciasDeJoint : IValuable<ModificadorDeDistanciasDeJoint.Data>
	{
		[Serializable]
		public struct Data : IValorModificable<Data>
		{
			public float linearLimit;

			public float zTargetPosition;

			public static Data @default => new Data
			{
				linearLimit = 1f,
				zTargetPosition = 1f
			};

			public void Modificar(ref Data other)
			{
				linearLimit *= other.linearLimit;
				zTargetPosition *= other.zTargetPosition;
			}

			public void Adicionar(ref Data other)
			{
				linearLimit += other.linearLimit;
				zTargetPosition += other.zTargetPosition;
			}

			public void DividorPor(float dividendo)
			{
				linearLimit /= dividendo;
				zTargetPosition /= dividendo;
			}

			public void DividorPor(ref Data dividendo)
			{
				linearLimit /= dividendo.linearLimit;
				zTargetPosition /= dividendo.zTargetPosition;
			}

			public void Max(ref Data other)
			{
				linearLimit = Mathf.Max(linearLimit, other.linearLimit);
				zTargetPosition = Mathf.Max(zTargetPosition, other.zTargetPosition);
			}

			public void Min(ref Data other)
			{
				linearLimit = Mathf.Min(linearLimit, other.linearLimit);
				zTargetPosition = Mathf.Min(zTargetPosition, other.zTargetPosition);
			}

			public void MaxAbs(ref Data other)
			{
				if (Mathf.Abs(linearLimit) < Mathf.Abs(other.linearLimit))
				{
					linearLimit = other.linearLimit;
				}
				if (Mathf.Abs(zTargetPosition) < Mathf.Abs(other.zTargetPosition))
				{
					zTargetPosition = other.zTargetPosition;
				}
			}
		}

		[ReadOnlyUI]
		[SerializeField]
		private int m_id;

		[SerializeField]
		private Data m_Data = Data.@default;

		public IFixableEstirableJointAdmin admin { get; private set; }

		public int id => m_id;

		public float linearLimit
		{
			get
			{
				return m_Data.linearLimit;
			}
			set
			{
				m_Data.linearLimit = value;
				admin.FixEstiracion();
			}
		}

		public float zTargetPosition
		{
			get
			{
				return m_Data.zTargetPosition;
			}
			set
			{
				m_Data.zTargetPosition = value;
				admin.FixEstiracion();
			}
		}

		public Data valor
		{
			get
			{
				return m_Data;
			}
			set
			{
				m_Data = value;
			}
		}

		void IValuable<Data>.EditorOverrideKey(int overridingKey)
		{
			if (!Application.isEditor)
			{
				throw new NotSupportedException();
			}
			m_id = overridingKey;
		}

		public ModificadorDeDistanciasDeJoint(IFixableEstirableJointAdmin admin, int id)
		{
			if (admin == null)
			{
				throw new ArgumentNullException("admin", "admin null reference.");
			}
			this.admin = admin;
			m_id = id;
		}

		public void SetLinearLimitTo(float value, bool silence = false)
		{
			m_Data.linearLimit = value;
			if (!silence)
			{
				admin.FixEstiracion();
			}
		}

		public void SetZTargetPositionTo(float value, bool silence = false)
		{
			m_Data.zTargetPosition = value;
			if (!silence)
			{
				admin.FixEstiracion();
			}
		}
	}
}
