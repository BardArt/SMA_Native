using System;
using System.Linq;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Ropa;

namespace Assets.TValle.Pro.Entrevista.Runtime.Modelaje.DialogueSystem
{
	public class UndressAllDonaOptionAction : CustomMonobehaviour
	{
		private IRopaManager m_ropa;

		public void OnClicked(THSDonaController.CurrentUserData currentUserData, THSDonaController dona, THSDonaController.RadialItemData sender, object sender2)
		{
			Character character = ((Actividad.running != null) ? Actividad.running.mainPlayerCharacter : CurrentMainCharacter<CurrentMainChar, MainChar>.current.character);
			PiezaDeRopaBase[] array = m_ropa.piezasPuestas.ToArray();
			foreach (PiezaDeRopaBase piezaDeRopaBase in array)
			{
				m_ropa.RemovePieza(piezaDeRopaBase.dataDeRopa.stringId, destroy: true, character);
			}
			if (THSDonaController.instance.enUso)
			{
				THSDonaController.instance.StopDrawing();
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ropa = this.GetComponentEnRoot<IRopaManager>();
			if (m_ropa == null)
			{
				throw new ArgumentNullException("m_ropa", "m_ropa null reference.");
			}
		}
	}
}
