using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets._ReusableScripts.UI.Drawing;
using TMPro;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos
{
	[Serializable]
	[Modelo]
	[Label("To-Do For This Game (No Particular Order).", alignment = TextAlignmentOptions.MidlineLeft)]
	[Panel(tipo = TipoDePanel.scrollableFlotante, height = 1221)]
	public class TODO_ModelThisGame
	{
		[ClickableLabelDescriptable]
		[Label("Economic system:", "US")]
		[Descripcion("- Hero can make money.", "US", fontSize = 15)]
		[Descripcion("- Hero can buy items.", "US", fontSize = 15)]
		public void a()
		{
		}

		[ClickableLabelDescriptable]
		[LayoutDynamicUI(height = 150)]
		[Label("Interactions:", "US")]
		[Descripcion("- Kissing.", "US", fontSize = 15)]
		[Descripcion("- Licking.", "US", fontSize = 15)]
		[Descripcion("- Fingering.", "US", fontSize = 15)]
		[Descripcion("- Grabbing.", "US", fontSize = 15)]
		public void b()
		{
		}

		[ClickableLabelDescriptable]
		[LayoutDynamicUI(height = 150)]
		[Label("Tools:", "US")]
		[Descripcion("- Finger.", "US", fontSize = 15)]
		[Descripcion("- Gently grab/guide her (inverse kinematics).", "US", fontSize = 15)]
		[Descripcion("- Forcefully grab her (physics).", "US", fontSize = 15)]
		[Descripcion("- Cloth interactions(temporal and permanent).", "US", fontSize = 15)]
		public void c()
		{
		}

		[ClickableLabelDescriptable]
		[LayoutDynamicUI(height = 200)]
		[Label("Dialogues:", "US")]
		[Descripcion("- Can I look at.", "US", fontSize = 15)]
		[Descripcion("- Can I touch.", "US", fontSize = 15)]
		[Descripcion("- Can I put my finger.", "US", fontSize = 15)]
		[Descripcion("- Can I put my dick.", "US", fontSize = 15)]
		[Descripcion("- Can I kiss.", "US", fontSize = 15)]
		[Descripcion("- Can I lick.", "US", fontSize = 15)]
		public void d()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Better self-interaction:", "US")]
		[Descripcion("- Masturbation.", "US", fontSize = 15)]
		public void e()
		{
		}

		[ClickableLabelDescriptable]
		[LayoutDynamicUI(height = 125)]
		[Label("Small linear history/campaign:", "US")]
		[Descripcion("- Intro.", "US", fontSize = 15)]
		[Descripcion("- Objectives.", "US", fontSize = 15)]
		[Descripcion("- Endings.", "US", fontSize = 15)]
		public void f()
		{
		}

		[ClickableLabelDescriptable]
		[Label("Self-improvement:", "US")]
		[LayoutDynamicUI(height = 175)]
		[Descripcion("- Get fat.", "US", fontSize = 15)]
		[Descripcion("- Get fit.", "US", fontSize = 15)]
		[Descripcion("- Get taller.", "US", fontSize = 15)]
		[Descripcion("- Get bigger.", "US", fontSize = 15)]
		[Descripcion("- Get better clothing.", "US", fontSize = 15)]
		public void g()
		{
		}

		[ClickableLabelDescriptable]
		[LayoutDynamicUI(height = 125)]
		[Label("Rewards per level:", "US")]
		[Descripcion("- Pre females selection.", "US", fontSize = 15)]
		[Descripcion("- Female scoring in bulk.", "US", fontSize = 15)]
		[Descripcion("- ETC.", "US", fontSize = 15)]
		public void h()
		{
		}
	}
}
