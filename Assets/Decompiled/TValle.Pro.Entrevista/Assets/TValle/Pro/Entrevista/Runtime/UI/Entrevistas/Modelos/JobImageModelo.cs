using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets._ReusableScripts.UI.Drawing;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[UnTittle]
	[Panel(width = 370, height = 239, controlChildHeight = false, controlChildWidth = false, childForceExpandHeight = false, childForceExpandWidth = false)]
	public class JobImageModelo
	{
		[Imagen(height = 169, width = 300)]
		public Texture portrait;

		public event Action<JobImageModelo> onChangeJobClicked;

		[Label("Change", "US")]
		[Descripcion("-Assign a different job for this model.", "US")]
		[BotonDePanel]
		public void ChangeJob()
		{
			this.onChangeJobClicked?.Invoke(this);
		}
	}
}
