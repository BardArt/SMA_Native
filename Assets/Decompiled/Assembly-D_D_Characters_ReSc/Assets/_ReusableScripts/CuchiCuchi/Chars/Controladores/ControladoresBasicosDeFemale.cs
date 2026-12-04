using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores
{
	public class ControladoresBasicosDeFemale : CustomUpdatedMonobehaviourBase, IHolesDesgastables
	{
		private VagController m_vagController;

		private AnusController m_anusController;

		private BocaSexController m_bocaController;

		public VagController vagController => m_vagController;

		public AnusController anusController => m_anusController;

		public BocaSexController bocaController => m_bocaController;

		IHoleDesgastable IHolesDesgastables.vag => m_vagController;

		IHoleDesgastable IHolesDesgastables.anus => m_anusController;

		IHoleDesgastable IHolesDesgastables.boca => m_bocaController;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_vagController = GetComponentInChildren<VagController>();
			if (m_vagController == null)
			{
				throw new ArgumentNullException("m_vagController", "m_vagController null reference.");
			}
			m_anusController = GetComponentInChildren<AnusController>();
			if (m_anusController == null)
			{
				throw new ArgumentNullException("m_anusController", "m_anusController null reference.");
			}
			m_bocaController = GetComponentInChildren<BocaSexController>();
			if (m_bocaController == null)
			{
				throw new ArgumentNullException("m_bocaController", "m_bocaController null reference.");
			}
		}
	}
}
