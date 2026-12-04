using System;
using Assets._ReusableScripts.Bones.V2.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.Bones.V2.Modificadores
{
	[RequireComponent(typeof(BaseBone))]
	public class ModificableDeRotationLocalDeBone : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class ValorFlotante
		{
			[SerializeField]
			private float m_base;

			public ModificableDeFloat modificable = new ModificableDeFloat(0f);

			public float valorMidifcado => modificable.ModificarValor(@base);

			public float valorPromediado => modificable.PromediarConValor(@base);

			public float valorSumado => modificable.AdicinarValorIncluyendo(@base);

			public float @base
			{
				get
				{
					return m_base;
				}
				set
				{
					m_base = value;
				}
			}

			public void LoadBase(float val)
			{
				@base = val;
			}
		}

		private BaseBone m_bone;

		public ValorFlotante x = new ValorFlotante();

		public ValorFlotante y = new ValorFlotante();

		public ValorFlotante z = new ValorFlotante();

		public ValorFlotante x2 = new ValorFlotante();

		public ValorFlotante y2 = new ValorFlotante();

		public ValorFlotante z2 = new ValorFlotante();

		public float w1;

		public float w2;

		public BaseBone bone
		{
			get
			{
				if (!base.isAwaken)
				{
					m_bone = GetComponent<BaseBone>();
				}
				return m_bone;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_bone = GetComponent<BaseBone>();
			if (!m_bone.isAwaken)
			{
				m_bone.ManualAwake();
			}
			x.@base = 0f;
			y.@base = 0f;
			z.@base = 0f;
			x2.@base = 0f;
			y2.@base = 0f;
			z2.@base = 0f;
		}

		public void Actualizar()
		{
			w1 = Mathf.Clamp01(w1);
			w2 = Mathf.Clamp01(w2);
			float num = Mathf.Clamp01(w1 - w2);
			float num2 = Mathf.Clamp01(w2 - num);
			Vector3 vector = new Vector3(x.valorSumado, y.valorSumado, z.valorSumado) * num;
			Vector3 vector2 = new Vector3(x2.valorSumado, y2.valorSumado, z2.valorSumado) * num2;
			Quaternion quaternion = m_bone.initialLocalRotation * Quaternion.Euler(vector + vector2);
			if (!ExtendedMonoBehaviour.AlmostEqual(m_bone.transform.localRotation, quaternion, 0.01f))
			{
				m_bone.transform.localRotation = quaternion;
			}
		}
	}
}
