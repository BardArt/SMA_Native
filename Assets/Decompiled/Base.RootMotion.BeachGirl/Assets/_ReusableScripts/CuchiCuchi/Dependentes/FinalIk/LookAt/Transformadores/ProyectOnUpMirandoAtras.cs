using System;
using Assets.TValle.BeachGirl.Runtime.IK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.LookAt.Transformadores
{
	public sealed class ProyectOnUpMirandoAtras : CustomUpdatedMonobehaviourBase, ILookAtIKTargetTransformer
	{
		[SerializeField]
		private int m_order = 3;

		public bool debugDraw;

		public bool activar = true;

		[Range(0f, 1f)]
		public float weight = 1f;

		[Range(0f, 2f)]
		public float upOffSetMod = 1.015f;

		public OrientacionMod haciaAdelanteMods = new OrientacionMod
		{
			power = 1f,
			weight = 1f
		};

		public OrientacionMod verticalMods = new OrientacionMod
		{
			power = 30f,
			weight = 0.15f
		};

		public OrientacionMod haciaArribaMods = new OrientacionMod
		{
			power = 5.5f,
			weight = 0.25f
		};

		public OrientacionMod haciaArribaAdelanteMods = new OrientacionMod
		{
			power = 1f,
			weight = 0f
		};

		public LookAtEstadisticas estadisticas;

		private ICharacter m_char;

		public int order => 3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_char = this.GetComponentEnRoot<ICharacter>();
			if (m_char == null)
			{
				throw new ArgumentNullException("m_char", "m_char null reference.");
			}
		}

		public Vector3 Transformar(Vector3 position, Quaternion rotation, Vector3 targetPosition)
		{
			if (upOffSetMod < 0f)
			{
				upOffSetMod = 0f;
			}
			float num = upOffSetMod - 1f;
			estadisticas.Actualizar(rotation, targetPosition - position);
			Vector3 vector = rotation * Vector3.up;
			float escala = m_char.escala;
			Vector3 vector2 = vector * (num * escala);
			Vector3 planePoint = position + vector2;
			Vector3 b = Math3d.ProjectPointOnPlane(vector, planePoint, targetPosition);
			float num2 = 1f - Mathf.Clamp01(estadisticas.verticalModAprox.InPow(verticalMods.power) * verticalMods.weight);
			float num3 = 1f - Mathf.Clamp01(estadisticas.haciaAdelanteModAprox.InPow(haciaAdelanteMods.power) * haciaAdelanteMods.weight);
			if (haciaArribaAdelanteMods.weight > 0f)
			{
				num3 += Mathf.Clamp01(estadisticas.haciaArribaMod.InPow(haciaArribaAdelanteMods.power) * haciaArribaAdelanteMods.weight);
				num3 = Mathf.Clamp01(num3);
			}
			float num4 = 1f - Mathf.Clamp01(estadisticas.haciaArribaMod.InPow(haciaArribaMods.power) * haciaArribaMods.weight);
			Vector3 result = Vector3.Slerp(targetPosition, b, weight * num4 * num2 * num3);
			_ = debugDraw;
			return result;
		}

		bool ILookAtIKTargetTransformer.isActiveAndEnabled => base.isActiveAndEnabled;
	}
}
