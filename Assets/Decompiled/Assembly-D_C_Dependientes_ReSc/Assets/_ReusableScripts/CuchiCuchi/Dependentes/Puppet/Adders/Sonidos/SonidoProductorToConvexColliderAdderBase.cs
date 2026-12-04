using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Adders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Adders.Sonidos
{
	public abstract class SonidoProductorToConvexColliderAdderBase<TProductor> : SonidoBehaviourAdder<TProductor> where TProductor : SonidoProductor
	{
		private List<TProductor> m_added;

		public float tryingTime = 5f;

		private float? m_currentTryingTime;

		public List<MuscleTexturaPar> texturaOverrides = new List<MuscleTexturaPar>();

		public List<MuscleFormaPar> formaOverrides = new List<MuscleFormaPar>();

		private List<PuppetColliderToConvexV2> m_toConvex = new List<PuppetColliderToConvexV2>();

		public sealed override object addedResult => m_added;

		protected override AddType addType => AddType.custom;

		public override int updateEvent1Index => 0;

		public override void OnUpdateEvent1()
		{
			if (!m_currentTryingTime.HasValue)
			{
				m_currentTryingTime = 0f;
			}
			TryAdd();
			m_currentTryingTime += Time.deltaTime;
			if (m_currentTryingTime >= tryingTime)
			{
				Debug.LogWarning("no se pudo añadir " + typeof(TProductor).Name + ", a to convex colliders");
				base.enabled = false;
			}
		}

		private void TryAdd()
		{
			this.GetComponentsEnRoot(includeInactive: false, m_toConvex);
			if (m_toConvex == null || m_toConvex.Count == 0)
			{
				return;
			}
			m_added = new List<TProductor>();
			for (int i = 0; i < m_toConvex.Count; i++)
			{
				PuppetColliderToConvexV2 m = m_toConvex[i];
				TProductor componentNotNull = m.dynamic.GetComponentNotNull<TProductor>();
				SetConfig(componentNotNull);
				MuscleTexturaPar muscleTexturaPar = texturaOverrides.FirstOrDefault((MuscleTexturaPar par) => par.muscle == m.muscle.props.group);
				MuscleFormaPar muscleFormaPar = formaOverrides.FirstOrDefault((MuscleFormaPar par) => par.muscle == m.muscle.props.group);
				if (muscleTexturaPar != null)
				{
					componentNotNull.textura = muscleTexturaPar.textura;
				}
				if (muscleFormaPar != null)
				{
					componentNotNull.forma = muscleFormaPar.forma;
				}
				m_added.Add(componentNotNull);
				OnSonidoProductorAdded(componentNotNull);
			}
			OnAddBehaviour();
		}

		protected abstract void OnSonidoProductorAdded(TProductor added);

		protected override void AddBehaviour()
		{
		}
	}
}
