using System;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.Bones.V2.Abstracts;
using Assets._ReusableScripts.Bones.V2.Modificadores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes
{
	[Serializable]
	public class DesplazadorLocalDeBone<TAlteradorPorcentaje> : ComponenteConTransform<TAlteradorPorcentaje> where TAlteradorPorcentaje : AlteradorPorcentaje
	{
		private BaseBone m_bone;

		[SerializeField]
		private ModificadorDeFloat x;

		[SerializeField]
		private ModificadorDeFloat y;

		[SerializeField]
		private ModificadorDeFloat z;

		public bool invertirDesplazamintoPolarizadoX;

		public bool invertirDesplazamintoPolarizadoY;

		public bool invertirDesplazamintoPolarizadoZ;

		protected ModificableDePosicionLocalDeBone modificable => m_bone.modificableDePosicionLocal;

		private new object transform => null;

		public Vector3 currentLocalPosition
		{
			get
			{
				Vector3 initialLocalPosition = m_bone.initialLocalPosition;
				return new Vector3(x.valor.valor + initialLocalPosition.x, y.valor.valor + initialLocalPosition.y, z.valor.valor + initialLocalPosition.z);
			}
		}

		public Vector3 currentWorldPosition => m_bone.transform.parent.TransformPoint(currentLocalPosition);

		public Vector3 posicionGlobalInicial => m_bone.transform.parent.TransformPoint(m_bone.initialLocalPosition);

		public DesplazadorLocalDeBone(TAlteradorPorcentaje alterador, Transform bone)
			: base(alterador, bone)
		{
			m_bone = bone.GetComponentNotNull<BaseBone, BoneHijo>();
			m_bone.controlaPosicionLocal = true;
			ModificableDePosicionLocalDeBone modificableDePosicionLocalDeBone = modificable;
			x = modificableDePosicionLocalDeBone.x.modificable.ObtenerModificadorNotNull(alterador.nombre);
			y = modificableDePosicionLocalDeBone.y.modificable.ObtenerModificadorNotNull(alterador.nombre);
			z = modificableDePosicionLocalDeBone.z.modificable.ObtenerModificadorNotNull(alterador.nombre);
		}

		protected override void Destroyed(bool quitting)
		{
			x?.TryRemoverDeOwner();
			y?.TryRemoverDeOwner();
			z?.TryRemoverDeOwner();
		}

		public void DesplazarADefault()
		{
			x.valor.valor = 0f;
			y.valor.valor = 0f;
			z.valor.valor = 0f;
		}

		public void DesplazaGlobalmente(Vector3 direccionGlobal)
		{
			Vector3 position = posicionGlobalInicial + direccionGlobal;
			Vector3 vector = m_bone.transform.parent.InverseTransformPoint(position);
			vector -= m_bone.initialLocalPosition;
			x.valor.valor = vector.x;
			y.valor.valor = vector.y;
			z.valor.valor = vector.z;
		}

		public void Desplazar(Vector3? negativo, Vector3 positivo, float xModPol, float yModPol, float zModPol)
		{
			float num;
			float num2;
			float num3;
			if (negativo.HasValue)
			{
				Vector3 value = negativo.Value;
				num = MathfExtension.LerpPolarizadoDeDespalzamiento(value.x, 0f, positivo.x, xModPol, invertirDesplazamintoPolarizadoX);
				num2 = MathfExtension.LerpPolarizadoDeDespalzamiento(value.y, 0f, positivo.y, yModPol, invertirDesplazamintoPolarizadoY);
				num3 = MathfExtension.LerpPolarizadoDeDespalzamiento(value.z, 0f, positivo.z, zModPol, invertirDesplazamintoPolarizadoZ);
			}
			else
			{
				num = Mathf.Lerp(0f, positivo.x, xModPol);
				num2 = Mathf.Lerp(0f, positivo.y, yModPol);
				num3 = Mathf.Lerp(0f, positivo.z, zModPol);
			}
			Vector3 vector = m_bone.initialLocalRotation * new Vector3(num, num2, num3);
			x.valor.valor = vector.x;
			y.valor.valor = vector.y;
			z.valor.valor = vector.z;
		}

		public void Desplazar(float? negativo, float positivo, float modPol, AxisPolarizado axis)
		{
			Vector3 vector = Vector3.zero;
			ResolverAxis(ref vector, negativo, positivo, modPol, axis);
			Vector3 vector2 = m_bone.initialLocalRotation * vector;
			x.valor.valor = vector2.x;
			y.valor.valor = vector2.y;
			z.valor.valor = vector2.z;
		}

		public void Desplazar(float? negativoA, float positivoA, float aModPol, AxisPolarizado axisA, float? negativoB, float positivoB, float bModPol, AxisPolarizado axisB)
		{
			Vector3 vector = Vector3.zero;
			ResolverAxis(ref vector, negativoA, positivoA, aModPol, axisA);
			ResolverAxis(ref vector, negativoB, positivoB, bModPol, axisB);
			Vector3 vector2 = m_bone.initialLocalRotation * vector;
			x.valor.valor = vector2.x;
			y.valor.valor = vector2.y;
			z.valor.valor = vector2.z;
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

		protected override void Apply()
		{
		}

		protected override void Applyed()
		{
		}

		protected override void Init(TAlteradorPorcentaje alterador)
		{
		}

		protected override bool IsChanged()
		{
			return false;
		}

		protected override void OnStart()
		{
		}

		protected override void ResetToStart()
		{
			x.valor.valor = 0f;
			y.valor.valor = 0f;
			z.valor.valor = 0f;
		}

		protected override void SaveChanges()
		{
		}

		protected override void Updated()
		{
		}
	}
}
