using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts
{
	public class ModificadorDeMasaDeContactosUser : ModificadorDeContactosUserBase<ModificadorDeMasaDeContactos.Data>
	{
		[SerializeField]
		private ModificadorDeMasaDeContactos.Data m_data;

		[SerializeReference]
		private ModificableDeFloat m_otherMassScaleMod = new ModificableDeFloat(1f);

		[SerializeReference]
		private ModificableDeFloat m_MassScaleMod = new ModificableDeFloat(1f);

		[SerializeReference]
		private ModificableDeFloat[] m_perLayerMassScaleMod = new ModificableDeFloat[32];

		public override ModificadorDeMasaDeContactos.Data data => m_data;

		public ModificableDeFloat otherMassScaleMod => m_otherMassScaleMod;

		public ModificableDeFloat massScaleModificable => m_MassScaleMod;

		public ModificableDeFloat GetAgaintsLayerModificable(int layer)
		{
			ModificableDeFloat modificableDeFloat = m_perLayerMassScaleMod[layer];
			if (modificableDeFloat == null)
			{
				modificableDeFloat = new ModificableDeFloat(1f);
				m_perLayerMassScaleMod[layer] = modificableDeFloat;
			}
			return modificableDeFloat;
		}

		protected override void AwakeUnityEvent()
		{
			m_data = default(ModificadorDeMasaDeContactos.Data);
			m_data.inverseMassScalePerLayer = new float[32];
			base.AwakeUnityEvent();
		}

		protected override void Subcribe()
		{
			Singleton<ModificadorDeMasaDeContactos>.instance.Add(this);
		}

		protected override void UnSubcribe()
		{
			if (Singleton<ModificadorDeMasaDeContactos>.IsInScene)
			{
				Singleton<ModificadorDeMasaDeContactos>.instance.Remove(this);
			}
		}

		public override void UpdateData()
		{
			m_data.layer = base.gameObject.layer;
			m_data.otherInverseMassScaleMod = m_otherMassScaleMod.ModificarValor(1f);
			m_data.inverseMassScaleMod = 1f / m_MassScaleMod.ModificarValor(1f);
			for (int i = 0; i < m_perLayerMassScaleMod.Length; i++)
			{
				ModificableDeFloat modificableDeFloat = m_perLayerMassScaleMod[i];
				if (modificableDeFloat == null)
				{
					m_data.inverseMassScalePerLayer[i] = 1f;
				}
				else
				{
					m_data.inverseMassScalePerLayer[i] = 1f / modificableDeFloat.ModificarValor(1f);
				}
			}
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			for (int i = 0; i < m_perLayerMassScaleMod.Length; i++)
			{
				if (m_perLayerMassScaleMod[i] == null)
				{
					m_perLayerMassScaleMod[i] = new ModificableDeFloat(1f);
				}
			}
		}
	}
}
