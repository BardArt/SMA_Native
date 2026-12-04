using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Panel(width = 920, height = 670, posX = -130, tipo = TipoDePanel.panel1by1)]
	[Modelo]
	[UnTittle]
	[Cerrable(accion = CerrableAttribute.Accion.destruir)]
	public class EntrevistaInfoCampaing : BindableModel
	{
		[Ignore]
		public bool canGoNextPhase;

		[ParentPanelTarget(index = 0)]
		[Modelo]
		public EntrevistaInfoCampaingProfile profile = new EntrevistaInfoCampaingProfile();

		[ParentPanelTarget(index = 1)]
		[Modelo]
		public EntrevistaInfoCampaingInfo info = new EntrevistaInfoCampaingInfo();

		public event Action onGoNextPhase;

		[Label("Go Next Phase", "US")]
		[BotonDePanelConfirmable(confirmar = true)]
		[AccionName("GoNextCampaingPhase")]
		[ConfirmablePregunta("Moving on to the next phase will mean replacing all of the models from this phase with new ones.\n Do you want to progress to the next campaign phase?", "US")]
		public void GoNextPhase()
		{
			if (!canGoNextPhase)
			{
				throw new InvalidOperationException();
			}
			this.onGoNextPhase?.Invoke();
		}

		[ActivatedDelegates(para = "GoNextPhase")]
		private bool CanGoNextPhase()
		{
			return canGoNextPhase;
		}

		protected override void Binded(IUIPanel to)
		{
			base.Binded(to);
		}

		protected override void Cleared()
		{
			base.Cleared();
			profile.Cleared();
		}
	}
}
