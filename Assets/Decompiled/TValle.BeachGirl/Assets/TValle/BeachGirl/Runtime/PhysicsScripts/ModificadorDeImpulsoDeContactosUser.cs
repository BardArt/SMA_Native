using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts
{
	[Obsolete("bugueado en esta version")]
	public class ModificadorDeImpulsoDeContactosUser : ModificadorDeContactosUserBase<ModificadorDeImpulsoDeContactos.Data>
	{
		[Serializable]
		public class Modificables
		{
			[SerializeField]
			private ModificableDeFloat m_startSeparacionPromediable = new ModificableDeFloat(0.0075f);

			[SerializeField]
			private ModificableDeFloat m_endSeparacionPromediable = new ModificableDeFloat(0.0075f);

			[SerializeField]
			private ModificableDeFloat m_impulseCapLimitable = new ModificableDeFloat(float.MaxValue);

			public ModificableDeFloat startSeparacionPromediable => m_startSeparacionPromediable;

			public ModificableDeFloat endSeparacionPromediable => m_endSeparacionPromediable;

			public ModificableDeFloat impulseCapLimitable => m_impulseCapLimitable;
		}

		private const float defaultContactOffset = 0.0075f;

		[SerializeField]
		private ModificadorDeImpulsoDeContactos.Data m_data;

		[SerializeField]
		private Modificables m_modificables = new Modificables();

		[SerializeField]
		private Modificables[] m_perLayerModificables = new Modificables[32];

		public override ModificadorDeImpulsoDeContactos.Data data => m_data;

		public Modificables modificables => m_modificables;

		public Modificables GetAgaintsLayerModificable(int layer)
		{
			Modificables modificables = m_perLayerModificables[layer];
			if (modificables == null)
			{
				modificables = new Modificables();
				m_perLayerModificables[layer] = modificables;
			}
			return modificables;
		}

		protected override void AwakeUnityEvent()
		{
			m_data = default(ModificadorDeImpulsoDeContactos.Data);
			m_data.separationRangePerLayer = new float2[32];
			m_data.impulseCapPerLayer = new float[32];
			base.AwakeUnityEvent();
		}

		public override void UpdateData()
		{
			float num = Physics.defaultContactOffset;
			m_data.layer = base.gameObject.layer;
			m_data.separationRange = new float2((m_modificables.startSeparacionPromediable.Count == 0) ? num : m_modificables.startSeparacionPromediable.PromediarSinValor(), (m_modificables.endSeparacionPromediable.Count == 0) ? num : m_modificables.endSeparacionPromediable.PromediarSinValor());
			m_data.impulseCap = m_modificables.impulseCapLimitable.MinimoValorIncluyendo(float.MaxValue);
			for (int i = 0; i < 32; i++)
			{
				Modificables modificables = m_perLayerModificables[i];
				if (modificables == null)
				{
					m_data.separationRangePerLayer[i] = new float2(num, num);
					m_data.impulseCapPerLayer[i] = float.MaxValue;
				}
				else
				{
					m_data.separationRangePerLayer[i] = new float2((modificables.startSeparacionPromediable.Count == 0) ? num : modificables.startSeparacionPromediable.PromediarSinValor(), (modificables.endSeparacionPromediable.Count == 0) ? num : modificables.endSeparacionPromediable.PromediarSinValor());
					m_data.impulseCapPerLayer[i] = modificables.impulseCapLimitable.MinimoValorIncluyendo(float.MaxValue);
				}
			}
		}

		protected override void Subcribe()
		{
			Singleton<ModificadorDeImpulsoDeContactos>.instance.Add(this);
		}

		protected override void UnSubcribe()
		{
			if (Singleton<ModificadorDeImpulsoDeContactos>.IsInScene)
			{
				Singleton<ModificadorDeImpulsoDeContactos>.instance.Remove(this);
			}
		}
	}
}
