using Assets._ReusableScripts.CuchiCuchi.AI.Ropa;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Skins.Semen.Heredacion
{
	[RequireComponent(typeof(ControlladorDeGuiasDeInteraccionDeRopa))]
	public class AdderDeListinersDeGuiaInteractableDeRopaParaHeredarSemen : CustomMonobehaviour
	{
		private ControlladorDeGuiasDeInteraccionDeRopa m_ControlladorDeGuiasDeInteraccionDeRopa;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControlladorDeGuiasDeInteraccionDeRopa = GetComponent<ControlladorDeGuiasDeInteraccionDeRopa>();
			if (!m_ControlladorDeGuiasDeInteraccionDeRopa.isAwaken)
			{
				m_ControlladorDeGuiasDeInteraccionDeRopa.ManualAwake();
			}
			for (int i = 0; i < m_ControlladorDeGuiasDeInteraccionDeRopa.guias.Count; i++)
			{
				m_ControlladorDeGuiasDeInteraccionDeRopa.guias[i].GetComponentNotNull<ListinersDeGuiaInteractableDeRopaParaHeredarSemen>();
			}
		}
	}
}
