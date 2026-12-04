using System.Collections;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables.Penetradores
{
	[RequireComponent(typeof(InteraccionRootRecorridoLinear))]
	public class RecorridoLinearDePenetrador : RecorridoLinearDePenetradorBase
	{
		[ReadOnlyUI]
		[SerializeField]
		protected Penis m_Penis;

		public override Penetrador penetrador => m_Penis;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_Penis = null;
			while (m_Penis == null)
			{
				yield return null;
				m_Penis = this.GetComponentEnRoot<Penis>();
			}
			m_PuntosGuiasRecorridoLinear.puntos = m_Penis.partesEnOrden.Select((PenisPart p) => p.physicBone.transform).ToList();
			m_PuntosGuiasRecorridoLinear.puntos.Add(m_Penis.tipPhysics);
		}
	}
}
