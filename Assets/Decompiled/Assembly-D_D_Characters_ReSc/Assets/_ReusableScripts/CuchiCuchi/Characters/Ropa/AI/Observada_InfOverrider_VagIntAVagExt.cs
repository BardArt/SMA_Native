using System;
using Assets._ReusableScripts.CuchiCuchi.Characters.AI.Informers.Overriders.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Ropa.AI
{
	public class Observada_InfOverrider_VagIntAVagExt : InformerOverriderDePartePrincipalEstimuladaBase
	{
		private IRopaManager m_IRopaManager;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_IRopaManager = this.GetComponentEnRoot<IRopaManager>();
			if (m_IRopaManager == null)
			{
				throw new ArgumentNullException("m_IRopaManager", "m_IRopaManager null reference.");
			}
		}

		public override ParteDelCuerpoHumano? IsOverriden(ParteDelCuerpoHumano principal, InteracionEstimulanteBasica estimulo)
		{
			if (!base.isStared || !base.enabled)
			{
				return null;
			}
			if (!principal.EsVaginalInteraction())
			{
				return null;
			}
			int cubriendoFlags = (int)m_IRopaManager.cubriendoFlags;
			if (principal.TryParce(out var cubre) && cubriendoFlags.HasFlag((int)cubre))
			{
				return ParteDelCuerpoHumano.vientreBajo;
			}
			return null;
		}
	}
}
