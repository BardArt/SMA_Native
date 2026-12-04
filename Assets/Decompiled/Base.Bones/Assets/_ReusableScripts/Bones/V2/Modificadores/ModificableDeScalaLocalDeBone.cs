using System;
using Assets._ReusableScripts.Bones.V2.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.Bones.V2.Modificadores
{
	[RequireComponent(typeof(BaseBone))]
	public class ModificableDeScalaLocalDeBone : CustomUpdatedMonobehaviourBase, ITransformScaleModificable
	{
		[Serializable]
		public class ValorFlotante
		{
			[SerializeField]
			private float m_base;

			public ModificableDeFloat modificable = new ModificableDeFloat(1f);

			public float valorMidifcado => modificable.ModificarValor(@base);

			public float valorPromediado => modificable.PromediarConValor(@base);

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

		public float w;

		public ValorFlotante x = new ValorFlotante();

		public ValorFlotante y = new ValorFlotante();

		public ValorFlotante z = new ValorFlotante();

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

		ModificableDeFloat ITransformScaleModificable.x => x.modificable;

		ModificableDeFloat ITransformScaleModificable.y => y.modificable;

		ModificableDeFloat ITransformScaleModificable.z => z.modificable;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_bone = GetComponent<BaseBone>();
			if (!m_bone.isAwaken)
			{
				m_bone.ManualAwake();
			}
			Vector3 initialLocalScale = m_bone.initialLocalScale;
			x.@base = initialLocalScale.x;
			y.@base = initialLocalScale.y;
			z.@base = initialLocalScale.z;
		}

		public void Actualizar()
		{
			w = Mathf.Clamp01(w);
			Vector3 vector = new Vector3(x.valorMidifcado, y.valorMidifcado, z.valorMidifcado);
			if (m_bone.ignorarLocalScalaDeParent)
			{
				vector = vector.Dividir(m_bone.parentCurrentLocalScaleMod);
			}
			vector = Vector3.Lerp(m_bone.initialLocalScale, vector, w);
			if (!ExtendedMonoBehaviour.AlmostEqual(m_bone.transform.localScale, vector, 0.0001f))
			{
				m_bone.transform.localScale = vector;
			}
		}
	}
}
