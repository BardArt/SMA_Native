using System;
using Assets._ReusableScripts.CuchiCuchi.Holes.Controlladores;

namespace Assets._ReusableScripts.CuchiCuchi.Controllers
{
	public class HolesControllersCollection : CustomUpdatedMonobehaviourBase
	{
		public VagController vagController;

		public AnusController anusController;

		public HoleController bocaController;

		public bool isPenetrated
		{
			get
			{
				if (!vagController.vagHoleController.hole.isPenetrated && !anusController.anusHoleController.hole.isPenetrated)
				{
					if (bocaController != null)
					{
						return bocaController.hole.isPenetrated;
					}
					return false;
				}
				return true;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			vagController = GetComponentInChildren<VagController>();
			anusController = GetComponentInChildren<AnusController>();
			if (anusController == null)
			{
				throw new ArgumentNullException("anusController", "anusController null reference.");
			}
			if (vagController == null)
			{
				throw new ArgumentNullException("vagController", "vagController null reference.");
			}
		}
	}
}
