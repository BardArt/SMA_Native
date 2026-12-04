using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	public class GuideModel : ConfiguracionDeUsuarioModelo, ISeccionesDeConfiguracionModel
	{
		[Order(98)]
		[Modelo]
		public UI_Guide UI_guide = new UI_Guide();

		[Order(99)]
		[Modelo]
		public Rewards_Model rewards_Model = new Rewards_Model();

		public override SeccionesDeConfiguracion.Sections tipo => SeccionesDeConfiguracion.Sections.guide;

		[Order(1)]
		[Label("Concept:", "US")]
		[Descripcion("-Start a modeling business, launch recruitment campaigns, and hire models to earn money by referring them to other agencies or hiring and assigning them to modeling-related jobs.", "US", fontSize = 14, heightMod = 2f)]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.labelDescriptable)]
		[LayoutConfigUI(height = 160)]
		public void Concept()
		{
		}

		[Order(3)]
		[Label("How To Save A Model To Disk:", "US")]
		[Descripcion("Pull out your phone, and then use the left click to take a picture of her.", "US", fontSize = 14, heightMod = 2f)]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.labelDescriptable)]
		[LayoutConfigUI(height = 90)]
		public void SaveModel()
		{
		}

		[Order(4)]
		[Label("How To Save A Pose To Disk:", "US")]
		[Descripcion("Pull out your phone, click the mouse's middle button, and then use the left click to take a picture of her pose.", "US", fontSize = 14, heightMod = 2f)]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.labelDescriptable)]
		[LayoutConfigUI(height = 90)]
		public void SavePose()
		{
		}

		[Order(5)]
		[Label("How To Save An Outfit To Disk:", "US")]
		[Descripcion("Pull out your camera, click the mouse's middle button, then use the left click to capture a photo of her outfit.", "US", fontSize = 14, heightMod = 2f)]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.labelDescriptable)]
		[LayoutConfigUI(height = 90)]
		public void SaveOutfit()
		{
		}

		[Order(6)]
		[Label("How to pull her clothes:", "US")]
		[Descripcion("Take out the grab tool; this will turn on possible interactions with clothes (red orbs); bring your hand close to these orbs until they turn green; and then use the left mouse button to close the hand and start the interaction.", "US", fontSize = 14, heightMod = 2f)]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.labelDescriptable)]
		[LayoutConfigUI(height = 110)]
		public void PullRopa()
		{
		}

		[Order(7)]
		[Label("How To Gain Favorability:", "US")]
		[Descripcion("-You can gain favorability by selecting the right dialogue option. All models like to hear different types of responses.\n-You can gain favorability through pleasure sessions. If you make the models feel good by interacting with them, you will gain favorability.\n-You can gain favorability by taking pictures of her body. Each body part gives a single bonus.\n-You can gain favorability by taking pictures of her doing\u00a0custom poses. The more bones recluit a pose, the better. Each bone gives a single bonus.\n-You can gain favorability by taking pictures of her while she is missing pieces of clothing. Each exposed body part gives a single bonus.-You can gain favorability by taking photos of her where she was previously exposed (undressed). Each exposed body part gives a single bonus.", "US", fontSize = 14, heightMod = 2f)]
		[GenericUIElement(tipoDeElemento = UIElementoDinamico.labelDescriptable)]
		[LayoutConfigUI(height = 200)]
		public void FavorabilidadGain()
		{
		}
	}
}
