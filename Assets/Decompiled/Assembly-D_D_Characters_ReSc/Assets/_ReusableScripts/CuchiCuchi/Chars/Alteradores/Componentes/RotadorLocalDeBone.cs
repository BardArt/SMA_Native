using System;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.Bones.V2.Abstracts;
using Assets._ReusableScripts.Bones.V2.Modificadores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes
{
	[Serializable]
	public class RotadorLocalDeBone<TAlteradorPorcentaje> : ComponenteConTransform<TAlteradorPorcentaje> where TAlteradorPorcentaje : AlteradorPorcentaje
	{
		private BaseBone m_bone;

		[SerializeField]
		private ModificadorDeFloat x;

		[SerializeField]
		private ModificadorDeFloat y;

		[SerializeField]
		private ModificadorDeFloat z;

		public bool invertirRotacionPolarizadaX;

		public bool invertirRotacionPolarizadaY;

		public bool invertirRotacionPolarizadaZ;

		protected ModificableDeRotationLocalDeBone modificable => m_bone.modificableDeRotationLocal;

		private new object transform => null;

		public Quaternion currentLocalRotation => m_bone.initialLocalRotation * Quaternion.Euler(x.valor.valor, y.valor.valor, z.valor.valor);

		public Quaternion currentWorldRotation => m_bone.transform.parent.rotation * currentLocalRotation;

		public Quaternion rotationGlobalInicial => m_bone.transform.parent.rotation * m_bone.initialLocalRotation;

		public RotadorLocalDeBone(TAlteradorPorcentaje alterador, Transform bone)
			: base(alterador, bone)
		{
			m_bone = bone.GetComponentNotNull<BaseBone, BoneHijo>();
			m_bone.controlaRotacionLocal = true;
			ModificableDeRotationLocalDeBone modificableDeRotationLocalDeBone = modificable;
			x = modificableDeRotationLocalDeBone.x.modificable.ObtenerModificadorNotNull(alterador.nombre);
			y = modificableDeRotationLocalDeBone.y.modificable.ObtenerModificadorNotNull(alterador.nombre);
			z = modificableDeRotationLocalDeBone.z.modificable.ObtenerModificadorNotNull(alterador.nombre);
		}

		protected override void Destroyed(bool quitting)
		{
			x?.TryRemoverDeOwner();
			y?.TryRemoverDeOwner();
			z?.TryRemoverDeOwner();
		}

		public void RotarADefault()
		{
			x.valor.valor = 0f;
			y.valor.valor = 0f;
			z.valor.valor = 0f;
		}

		public void Rotar(float? negativo, float positivo, float modPol, AxisPolarizado axis)
		{
			Vector3 vector = Vector3.zero;
			ResolverAxis(ref vector, negativo, positivo, modPol, axis);
			Vector3 vector2 = vector;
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
				return invertirRotacionPolarizadaX;
			case AxisPolarizado.yPositive:
			case AxisPolarizado.yNegative:
				return invertirRotacionPolarizadaY;
			case AxisPolarizado.zPositive:
			case AxisPolarizado.zNegative:
				return invertirRotacionPolarizadaZ;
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
