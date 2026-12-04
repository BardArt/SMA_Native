using System;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.IK
{
	[Serializable]
	public struct LookAtEstadisticas
	{
		[SerializeField]
		private float m_anguloVertical;

		[SerializeField]
		private float m_anguloHorizontal;

		[SerializeField]
		private float m_anguloVerticalOnPlane;

		public float anguloVertical => m_anguloVertical;

		public float anguloHorizontal => m_anguloHorizontal;

		public float anguloVerticalOnPlane => m_anguloVerticalOnPlane;

		public float anguloVerticalOnPlaneAbs => Mathf.Abs(anguloVerticalOnPlane);

		public float anguloVerticalAbs => Mathf.Abs(anguloVertical);

		public float anguloHorizontalAbs => Mathf.Abs(anguloHorizontal);

		public bool haciaAtras => anguloHorizontalAbs >= 90f;

		public bool haciaArriba => anguloVertical >= 0f;

		public float haciaLadosMod
		{
			get
			{
				float num = anguloHorizontalAbs;
				if (num <= 90f)
				{
					return Mathf.InverseLerp(0f, 90f, num);
				}
				return Mathf.InverseLerp(180f, 90f, num);
			}
		}

		public float haciaLadosModAprox
		{
			get
			{
				float num = anguloHorizontalAbs;
				if (num <= 90f)
				{
					return Mathf.InverseLerp(55f, 90f, num);
				}
				return Mathf.InverseLerp(125f, 90f, num);
			}
		}

		public float haciaAdelanteModAprox
		{
			get
			{
				float value = anguloHorizontalAbs;
				return Mathf.InverseLerp(135f, 45f, value);
			}
		}

		public float haciaAtrasModAprox
		{
			get
			{
				float value = anguloHorizontalAbs;
				return Mathf.InverseLerp(45f, 135f, value);
			}
		}

		public float haciaAtrasMod
		{
			get
			{
				float value = anguloHorizontalAbs;
				return Mathf.InverseLerp(90f, 179f, value);
			}
		}

		public float haciaArribaMod => Mathf.InverseLerp(0f, 90f, anguloVertical);

		public float haciaArribaAprox => Mathf.InverseLerp(25f, 85f, anguloVertical);

		public float haciaAbajoMod => Mathf.InverseLerp(0f, -90f, anguloVertical);

		public float haciaAbajoAprox => Mathf.InverseLerp(-25f, -85f, anguloVertical);

		public float verticalOnPlaneModAprox => Mathf.InverseLerp(25f, 85f, anguloVerticalOnPlaneAbs);

		public float verticalMod => Mathf.InverseLerp(0f, 90f, anguloVerticalAbs);

		public float verticalModAprox => Mathf.InverseLerp(25f, 85f, anguloVerticalAbs);

		public float extremosModAprox
		{
			get
			{
				float value = (haciaAtrasModAprox + verticalModAprox) * 0.5f;
				return Mathf.InverseLerp(0f, 0.5f, value);
			}
		}

		public void Actualizar(BoneState estado, Vector3 worldDirection)
		{
			Math3dTvalle.GetDirectionAngle(out m_anguloVertical, out m_anguloVerticalOnPlane, out m_anguloHorizontal, estado.rotation * estado.offSetToForward, worldDirection, polarity: true);
		}

		public void Actualizar(Vector3 forward, Vector3 up, Vector3 worldDirection)
		{
			Math3dTvalle.GetDirectionAngle(out m_anguloVertical, out m_anguloVerticalOnPlane, out m_anguloHorizontal, Quaternion.LookRotation(forward, up), worldDirection, polarity: true);
		}

		public void Actualizar(Quaternion rotation, Vector3 worldDirection)
		{
			Math3dTvalle.GetDirectionAngle(out m_anguloVertical, out m_anguloVerticalOnPlane, out m_anguloHorizontal, rotation, worldDirection, polarity: true);
		}
	}
}
