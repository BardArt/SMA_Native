using System;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.Bones.V2.Abstracts;
using Assets._ReusableScripts.Bones.V2.Modificadores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Componentes
{
	public class ScaladorLocalDeBone<TAlteradorPorcentaje> : ComponenteConTransform<TAlteradorPorcentaje> where TAlteradorPorcentaje : AlteradorPorcentaje
	{
		private BaseBone m_bone;

		private ModificadorDeFloat x;

		private ModificadorDeFloat y;

		private ModificadorDeFloat z;

		[Obsolete("Ahora se va a usar bone modificable", true)]
		public bool actualizarScalaInicialSiLoRequiere = true;

		protected ModificableDeScalaLocalDeBone modificable => m_bone.modificableDeScalaLocal;

		private new object transform => null;

		public bool ignorarScalaDeParent
		{
			get
			{
				return m_bone.ignorarLocalScalaDeParent;
			}
			set
			{
				m_bone.ignorarLocalScalaDeParent = value;
			}
		}

		private Vector3 m_scalaLocalDefault => modificable.bone.initialLocalScale;

		public ScaladorLocalDeBone(TAlteradorPorcentaje alterador, Transform transform)
			: base(alterador, transform)
		{
			m_bone = transform.GetComponentNotNull<BaseBone, BoneHijo>();
			m_bone.controlaScalaLocal = true;
			ModificableDeScalaLocalDeBone modificableDeScalaLocalDeBone = modificable;
			x = modificableDeScalaLocalDeBone.x.modificable.ObtenerModificadorNotNull(alterador.nombre);
			y = modificableDeScalaLocalDeBone.y.modificable.ObtenerModificadorNotNull(alterador.nombre);
			z = modificableDeScalaLocalDeBone.z.modificable.ObtenerModificadorNotNull(alterador.nombre);
		}

		protected override void Destroyed(bool quitting)
		{
			x?.TryRemoverDeOwner();
			y?.TryRemoverDeOwner();
			z?.TryRemoverDeOwner();
		}

		private void ChangeScale(Vector3 nuevaScala)
		{
			Vector3 scalaLocalDefault = m_scalaLocalDefault;
			x.valor.valor = nuevaScala.x / scalaLocalDefault.x;
			y.valor.valor = nuevaScala.y / scalaLocalDefault.y;
			z.valor.valor = nuevaScala.z / scalaLocalDefault.z;
		}

		public void ScalarADefault()
		{
			ChangeScale(m_scalaLocalDefault);
		}

		public void Scalar(Axis aAxis, Axis bAxis, float aAxisMin, float aAxisMax, float bAxisMin, float bAxisMax, float aMod, float bMod)
		{
			float num = m_scalaLocalDefault.x;
			float num2 = m_scalaLocalDefault.y;
			float num3 = m_scalaLocalDefault.z;
			switch (aAxis)
			{
			case Axis.x:
				num = MathfExtension.LerpPolarizado(aAxisMin, m_scalaLocalDefault.x, aAxisMax, aMod);
				break;
			case Axis.y:
				num2 = MathfExtension.LerpPolarizado(aAxisMin, m_scalaLocalDefault.y, aAxisMax, aMod);
				break;
			case Axis.z:
				num3 = MathfExtension.LerpPolarizado(aAxisMin, m_scalaLocalDefault.z, aAxisMax, aMod);
				break;
			default:
				throw new ArgumentOutOfRangeException(aAxis.ToString());
			}
			switch (bAxis)
			{
			case Axis.x:
				num = MathfExtension.LerpPolarizado(bAxisMin, m_scalaLocalDefault.x, bAxisMax, bMod);
				break;
			case Axis.y:
				num2 = MathfExtension.LerpPolarizado(bAxisMin, m_scalaLocalDefault.y, bAxisMax, bMod);
				break;
			case Axis.z:
				num3 = MathfExtension.LerpPolarizado(bAxisMin, m_scalaLocalDefault.z, bAxisMax, bMod);
				break;
			default:
				throw new ArgumentOutOfRangeException(aAxis.ToString());
			}
			Vector3 nuevaScala = new Vector3(num, num2, num3);
			ChangeScale(nuevaScala);
		}

		public void Scalar(Vector3? negativo, Vector3 positivo, float modPol)
		{
			Vector3 nuevaScala = ((!negativo.HasValue) ? Vector3.Lerp(m_scalaLocalDefault, positivo, modPol) : MathfExtension.LerpPolarizado(negativo.Value, m_scalaLocalDefault, positivo, modPol));
			ChangeScale(nuevaScala);
		}

		public void Scalar(Vector3? negativo, Vector3 positivo, float modPol, Vector3 modificadores)
		{
			float num;
			float num2;
			float num3;
			if (negativo.HasValue)
			{
				Vector3 value = negativo.Value;
				num = MathfExtension.LerpPolarizado(value.x, m_scalaLocalDefault.x, positivo.x, modPol * Mathf.Clamp01(modificadores.x));
				num2 = MathfExtension.LerpPolarizado(value.y, m_scalaLocalDefault.y, positivo.y, modPol * Mathf.Clamp01(modificadores.y));
				num3 = MathfExtension.LerpPolarizado(value.z, m_scalaLocalDefault.z, positivo.z, modPol * Mathf.Clamp01(modificadores.z));
			}
			else
			{
				num = Mathf.Lerp(m_scalaLocalDefault.x, positivo.x, modPol * Mathf.Clamp01(modificadores.x));
				num2 = Mathf.Lerp(m_scalaLocalDefault.y, positivo.y, modPol * Mathf.Clamp01(modificadores.y));
				num3 = Mathf.Lerp(m_scalaLocalDefault.z, positivo.z, modPol * Mathf.Clamp01(modificadores.z));
			}
			Vector3 nuevaScala = new Vector3(num, num2, num3);
			ChangeScale(nuevaScala);
		}

		public void Scalar(Vector3? negativo, Vector3 positivo, float modPolGeneral, float modPolX, float modPolY, float modPolZ)
		{
			float num;
			float num2;
			float num3;
			if (negativo.HasValue)
			{
				Vector3 value = negativo.Value;
				num = MathfExtension.LerpPolarizado(value.x, m_scalaLocalDefault.x, positivo.x, modPolGeneral, modPolX);
				num2 = MathfExtension.LerpPolarizado(value.y, m_scalaLocalDefault.y, positivo.y, modPolGeneral, modPolY);
				num3 = MathfExtension.LerpPolarizado(value.z, m_scalaLocalDefault.z, positivo.z, modPolGeneral, modPolZ);
			}
			else
			{
				num = Mathf.Lerp(m_scalaLocalDefault.x, positivo.x, modPolGeneral);
				num2 = Mathf.Lerp(m_scalaLocalDefault.y, positivo.y, modPolGeneral);
				num3 = Mathf.Lerp(m_scalaLocalDefault.z, positivo.z, modPolGeneral);
				num = Mathf.Lerp(num, positivo.x, modPolX);
				num2 = Mathf.Lerp(num2, positivo.y, modPolY);
				num3 = Mathf.Lerp(num3, positivo.z, modPolZ);
			}
			Vector3 nuevaScala = new Vector3(num, num2, num3);
			ChangeScale(nuevaScala);
		}

		protected sealed override void Init(TAlteradorPorcentaje alterador)
		{
		}

		protected override void OnStart()
		{
		}

		protected sealed override void ResetToStart()
		{
			x.valor.valor = 1f;
			y.valor.valor = 1f;
			z.valor.valor = 1f;
		}

		protected sealed override bool IsChanged()
		{
			return false;
		}

		protected sealed override void Apply()
		{
		}

		protected sealed override void Applyed()
		{
		}

		protected sealed override void SaveChanges()
		{
		}

		protected sealed override void Updated()
		{
		}

		public float DiferenciaModificador()
		{
			return Mathf.Pow(x.valor.valor * y.valor.valor * z.valor.valor, 1f / 3f);
		}

		public float DiferenciaModificadorDelAxisMenor()
		{
			return Mathf.Min(x.valor.valor, y.valor.valor, z.valor.valor);
		}

		public void DiferenciaModificadorDeAxis(out float xMod, out float yMod, out float zMod)
		{
			xMod = x.valor.valor;
			yMod = y.valor.valor;
			zMod = z.valor.valor;
		}
	}
}
