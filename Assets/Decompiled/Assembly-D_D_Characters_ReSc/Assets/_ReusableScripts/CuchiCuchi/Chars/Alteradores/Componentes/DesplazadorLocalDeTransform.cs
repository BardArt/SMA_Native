using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes
{
	public class DesplazadorLocalDeTransform<TAlteradorPorcentaje> : ComponenteConTransform<TAlteradorPorcentaje> where TAlteradorPorcentaje : AlteradorPorcentaje
	{
		public bool invertirDesplazamintoPolarizadoX;

		public bool invertirDesplazamintoPolarizadoY;

		public bool invertirDesplazamintoPolarizadoZ;

		public bool actualizarPosicionInicialSiLoRequiere = true;

		public bool actualizarRotacionInicialSiLoRequiere;

		private Vector3 m_posicionLocalInicial2;

		private Quaternion m_RotationLocalInicial2;

		private Vector3 m_posicionLocalDefault;

		private Quaternion m_RotationLocalDefault;

		private Vector3 m_UltimaPosicionLocal;

		private Quaternion m_UltimaRotationLocal;

		public Vector3 posicionGlobalInicial => transform.parent.TransformPoint(m_posicionLocalDefault);

		public Vector3 posicionGlobal => transform.position;

		public DesplazadorLocalDeTransform(TAlteradorPorcentaje alterador, Transform transform)
			: base(alterador, transform)
		{
		}

		protected override void Destroyed(bool quitting)
		{
		}

		public void DesplazarADefault()
		{
			transform.localPosition = m_posicionLocalDefault;
		}

		public void DesplazaGlobalmente(Vector3 direccionGlobal)
		{
			Vector3 position = transform.parent.TransformPoint(m_posicionLocalDefault) + direccionGlobal;
			Vector3 localPosition = transform.parent.InverseTransformPoint(position);
			transform.localPosition = localPosition;
		}

		public void Desplazar(Vector3? negativo, Vector3 positivo, float xModPol, float yModPol, float zModPol)
		{
			float x;
			float y;
			float z;
			if (negativo.HasValue)
			{
				Vector3 value = negativo.Value;
				x = MathfExtension.LerpPolarizadoDeDespalzamiento(value.x, 0f, positivo.x, xModPol, invertirDesplazamintoPolarizadoX);
				y = MathfExtension.LerpPolarizadoDeDespalzamiento(value.y, 0f, positivo.y, yModPol, invertirDesplazamintoPolarizadoY);
				z = MathfExtension.LerpPolarizadoDeDespalzamiento(value.z, 0f, positivo.z, zModPol, invertirDesplazamintoPolarizadoZ);
			}
			else
			{
				x = Mathf.Lerp(0f, positivo.x, xModPol);
				y = Mathf.Lerp(0f, positivo.y, yModPol);
				z = Mathf.Lerp(0f, positivo.z, zModPol);
			}
			transform.localPosition = m_posicionLocalDefault + m_RotationLocalDefault * new Vector3(x, y, z);
		}

		public void Desplazar(float? negativo, float positivo, float modPol, AxisPolarizado axis)
		{
			Vector3 vector = Vector3.zero;
			ResolverAxis(ref vector, negativo, positivo, modPol, axis);
			transform.localPosition = m_posicionLocalDefault + m_RotationLocalDefault * vector;
		}

		public void Desplazar(float? negativoA, float positivoA, float aModPol, AxisPolarizado axisA, float? negativoB, float positivoB, float bModPol, AxisPolarizado axisB)
		{
			Vector3 vector = Vector3.zero;
			ResolverAxis(ref vector, negativoA, positivoA, aModPol, axisA);
			ResolverAxis(ref vector, negativoB, positivoB, bModPol, axisB);
			transform.localPosition = m_posicionLocalDefault + m_RotationLocalDefault * vector;
		}

		private void ResolverAxis(ref Vector3 vector, float? negativo, float positivo, float modPol, AxisPolarizado axis)
		{
			float num;
			if (negativo.HasValue)
			{
				bool invertir = EsDesplazamintoInvertido(axis);
				num = MathfExtension.LerpPolarizadoDeDespalzamiento(negativo.Value, 0f, positivo, modPol, invertir);
			}
			else
			{
				num = Mathf.Lerp(0f, positivo, modPol);
			}
			switch (axis)
			{
			case AxisPolarizado.xPositive:
				vector.x = num;
				break;
			case AxisPolarizado.yPositive:
				vector.y = num;
				break;
			case AxisPolarizado.zPositive:
				vector.z = num;
				break;
			case AxisPolarizado.xNegative:
				vector.x = 0f - num;
				break;
			case AxisPolarizado.yNegative:
				vector.y = 0f - num;
				break;
			case AxisPolarizado.zNegative:
				vector.z = 0f - num;
				break;
			default:
				throw new ArgumentOutOfRangeException(axis.ToString());
			}
		}

		private bool EsDesplazamintoInvertido(AxisPolarizado axis)
		{
			switch (axis)
			{
			case AxisPolarizado.xPositive:
			case AxisPolarizado.xNegative:
				return invertirDesplazamintoPolarizadoX;
			case AxisPolarizado.yPositive:
			case AxisPolarizado.yNegative:
				return invertirDesplazamintoPolarizadoY;
			case AxisPolarizado.zPositive:
			case AxisPolarizado.zNegative:
				return invertirDesplazamintoPolarizadoZ;
			default:
				throw new ArgumentOutOfRangeException(axis.ToString());
			}
		}

		protected sealed override void Init(TAlteradorPorcentaje alterador)
		{
		}

		protected sealed override void OnStart()
		{
			m_posicionLocalDefault = (m_posicionLocalInicial2 = (m_UltimaPosicionLocal = transform.localPosition));
			m_RotationLocalDefault = (m_RotationLocalInicial2 = (m_UltimaRotationLocal = transform.localRotation));
		}

		protected sealed override void ResetToStart()
		{
			m_posicionLocalDefault = (m_UltimaPosicionLocal = m_posicionLocalInicial2);
			m_RotationLocalDefault = (m_UltimaRotationLocal = m_RotationLocalInicial2);
		}

		protected sealed override bool IsChanged()
		{
			bool flag = !ExtendedMonoBehaviour.AlmostEqual(transform.localPosition, m_UltimaPosicionLocal, 0.01f);
			bool flag2 = !ExtendedMonoBehaviour.AlmostEqual(transform.localRotation, m_UltimaRotationLocal, 0.01f);
			if (!flag && !flag2)
			{
				return false;
			}
			if (actualizarPosicionInicialSiLoRequiere && flag)
			{
				Vector3 vector = transform.localPosition - m_UltimaPosicionLocal;
				m_posicionLocalDefault += vector;
			}
			if (actualizarRotacionInicialSiLoRequiere && flag2)
			{
				m_RotationLocalDefault = transform.localRotation;
			}
			return true;
		}

		protected sealed override void Apply()
		{
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void SaveChanges()
		{
			m_UltimaPosicionLocal = transform.localPosition;
			m_UltimaRotationLocal = transform.localRotation;
		}

		protected sealed override void Updated()
		{
		}
	}
}
