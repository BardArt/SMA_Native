using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime.Shapes;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts
{
	public abstract class HoleShapesReductorPorScale : CustomUpdatedMonobehaviourBase
	{
		private Circular8BoneChain m_hole;

		protected ControlladorDeShapeDeVagAndAnusHoles m_holeShapesController;

		[SerializeField]
		private float m_lastMod;

		[SerializeField]
		private ModificadorDeFloat[] m_mods;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.afterFixedUpdates1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_hole = GetComponent<Circular8BoneChain>();
			m_holeShapesController = this.GetComponentEnRoot<ControlladorDeShapeDeVagAndAnusHoles>();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!m_hole.isStared)
			{
				yield return null;
			}
			while (!m_holeShapesController.isStared)
			{
				yield return null;
			}
			IReadOnlyList<string> holeShapeNames = GetHoleShapeNames();
			m_mods = holeShapeNames.Select((string n) => m_holeShapesController.GetModificablesDeShape(n).modificable.ObtenerModificadorNotNull(this)).ToArray();
		}

		protected abstract IReadOnlyList<string> GetHoleShapeNames();

		public override void OnUpdateEvent1()
		{
			float num = Mathf.Clamp(m_hole.estadoDePuntos.actualLocal.minLocalHole - 0.01f, 1E-05f, float.MaxValue);
			m_lastMod = Mathf.Clamp(0.01f / (num * 4f), 1E-06f, 1f);
			for (int i = 0; i < m_mods.Length; i++)
			{
				m_mods[i].valor.valor = m_lastMod;
			}
		}
	}
}
