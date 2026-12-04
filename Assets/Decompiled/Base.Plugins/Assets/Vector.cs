using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public struct Vector
	{
		public enum TipoDeEspacio
		{
			None,
			global,
			local
		}

		public enum TipoDeVector
		{
			None,
			punto,
			normal
		}

		[ReadOnlyUI]
		[SerializeField]
		private TipoDeVector m_TipoDeVector;

		[ReadOnlyUI]
		[SerializeField]
		private TipoDeEspacio m_TipoDeEspacio;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_referencia;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_vector;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_originalVector;

		public Vector3 originalVector => m_originalVector;

		public Transform referencia => m_referencia;

		public TipoDeVector tipo => m_TipoDeVector;

		public bool isValid => m_TipoDeVector switch
		{
			TipoDeVector.None => false, 
			TipoDeVector.punto => m_TipoDeEspacio switch
			{
				TipoDeEspacio.None => false, 
				TipoDeEspacio.global => true, 
				TipoDeEspacio.local => m_referencia != null, 
				_ => throw new ArgumentOutOfRangeException(m_TipoDeEspacio.ToString()), 
			}, 
			TipoDeVector.normal => m_TipoDeEspacio switch
			{
				TipoDeEspacio.None => false, 
				TipoDeEspacio.global => true, 
				TipoDeEspacio.local => m_referencia != null, 
				_ => throw new ArgumentOutOfRangeException(m_TipoDeEspacio.ToString()), 
			}, 
			_ => throw new ArgumentOutOfRangeException(m_TipoDeVector.ToString()), 
		};

		public Vector3 ObtenerVectorGlobal()
		{
			if (!isValid)
			{
				return m_originalVector;
			}
			return m_TipoDeVector switch
			{
				TipoDeVector.None => throw new InvalidOperationException(), 
				TipoDeVector.punto => m_TipoDeEspacio switch
				{
					TipoDeEspacio.None => throw new InvalidOperationException(), 
					TipoDeEspacio.global => m_vector, 
					TipoDeEspacio.local => m_referencia.TransformPoint(m_vector), 
					_ => throw new ArgumentOutOfRangeException(m_TipoDeEspacio.ToString()), 
				}, 
				TipoDeVector.normal => m_TipoDeEspacio switch
				{
					TipoDeEspacio.None => throw new InvalidOperationException(), 
					TipoDeEspacio.global => m_vector, 
					TipoDeEspacio.local => m_referencia.TransformDirection(m_vector), 
					_ => throw new ArgumentOutOfRangeException(m_TipoDeEspacio.ToString()), 
				}, 
				_ => throw new ArgumentOutOfRangeException(m_TipoDeVector.ToString()), 
			};
		}

		private void SetTipo(TipoDeVector tipoVector)
		{
			if (tipoVector == TipoDeVector.None)
			{
				throw new InvalidOperationException();
			}
			m_TipoDeVector = tipoVector;
		}

		public void Poblar(TipoDeVector tipoVector, Vector3 vectorGlobal)
		{
			Poblar(tipoVector, vectorGlobal, null);
		}

		public void Poblar(TipoDeVector tipoVector, Vector3 vectorGlobal, Transform referencia)
		{
			SetTipo(tipoVector);
			m_referencia = referencia;
			m_originalVector = vectorGlobal;
			m_TipoDeEspacio = ((!m_referencia) ? TipoDeEspacio.global : TipoDeEspacio.local);
			switch (m_TipoDeEspacio)
			{
			case TipoDeEspacio.None:
				throw new InvalidCastException();
			case TipoDeEspacio.global:
				m_vector = vectorGlobal;
				break;
			case TipoDeEspacio.local:
				switch (m_TipoDeVector)
				{
				case TipoDeVector.None:
					throw new InvalidOperationException();
				case TipoDeVector.punto:
					m_vector = m_referencia.InverseTransformPoint(vectorGlobal);
					break;
				case TipoDeVector.normal:
					m_vector = m_referencia.InverseTransformDirection(vectorGlobal);
					break;
				default:
					throw new ArgumentOutOfRangeException(m_TipoDeVector.ToString());
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(m_TipoDeEspacio.ToString());
			}
		}

		public void Clear()
		{
			m_referencia = null;
			m_TipoDeVector = TipoDeVector.None;
			m_TipoDeEspacio = TipoDeEspacio.None;
			m_originalVector = (m_vector = Vector3.zero);
		}
	}
}
