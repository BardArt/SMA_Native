using System;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi.Interactables;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Ropa
{
	[RequireComponent(typeof(GuiaDeRopaInteractable))]
	public class EstimulosDeGuiaDeRopaInteractable : CustomMonobehaviour
	{
		private GuiaDeRopaInteractable m_GuiaDeRopaInteractable;

		private CoolDown m_coolDownDeGeneracionDeEstimulo = new CoolDown();

		private EstimulosPorQuitarPrendasDeRopa m_EstimulosPorQuitarPrendasDeRopa;

		private Character m_own;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_GuiaDeRopaInteractable = GetComponent<GuiaDeRopaInteractable>();
			m_EstimulosPorQuitarPrendasDeRopa = this.GetComponentEnRoot<EstimulosPorQuitarPrendasDeRopa>();
			m_own = this.GetComponentEnRoot<Character>();
			if (m_EstimulosPorQuitarPrendasDeRopa == null)
			{
				throw new ArgumentNullException("m_EstimulosPorQuitarPrendasDeRopa", "m_EstimulosPorQuitarPrendasDeRopa null reference.");
			}
			if (m_own == null)
			{
				throw new ArgumentNullException("m_own", "m_own null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_GuiaDeRopaInteractable.piezaChanged += M_GuiaDeRopaInteractable_piezaChanged;
			m_GuiaDeRopaInteractable.weigthChanged += M_GuiaDeRopaInteractable_weigthChanged;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_GuiaDeRopaInteractable != null)
			{
				m_GuiaDeRopaInteractable.piezaChanged -= M_GuiaDeRopaInteractable_piezaChanged;
				m_GuiaDeRopaInteractable.weigthChanged -= M_GuiaDeRopaInteractable_weigthChanged;
			}
		}

		private void M_GuiaDeRopaInteractable_weigthChanged(float last, float current, bool siendoAgarrada, GuiaVisualInteractable sender)
		{
			GuiaDeRopaInteractable guiaDeRopaInteractable = (GuiaDeRopaInteractable)sender;
			if (sender?.currentAgarradoPor?.character != null && !m_coolDownDeGeneracionDeEstimulo.isOn && siendoAgarrada && last < 0.1f && current >= 0.1f)
			{
				SiendoDesvestidoFrameData data = new SiendoDesvestidoFrameData(sender.currentAgarradoPor.character as Character, guiaDeRopaInteractable.interactableCon.dataDeRopa.stringId, m_own, guiaDeRopaInteractable.interactableCon, guiaDeRopaInteractable.currentInteraccionExponiendoFlags, esParcial: true, SoloUnaVez: true);
				m_EstimulosPorQuitarPrendasDeRopa.conjuntoDeRopaLoader.InyectData(ref data);
				m_coolDownDeGeneracionDeEstimulo.ApplyNext(2f);
			}
		}

		private void M_GuiaDeRopaInteractable_piezaChanged(AgarranteObjeto agarradoPor, MapaDeRopa.RopaData.Interacciones interaccion, PiezaDeRopaBase siendoRemovida, GuiaDeRopaInteractable sender)
		{
			if (agarradoPor?.character != null)
			{
				SiendoDesvestidoFrameData data = new SiendoDesvestidoFrameData(agarradoPor.character as Character, siendoRemovida.dataDeRopa.stringId, m_own, siendoRemovida, sender.currentInteraccionExponiendoFlags, esParcial: false, SoloUnaVez: true);
				m_EstimulosPorQuitarPrendasDeRopa.conjuntoDeRopaLoader.InyectData(ref data);
			}
		}
	}
}
