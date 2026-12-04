using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Elementos.AutoRatingProfilesDeGrupos;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Panel(width = 400, height = 550, childForceExpandWidth = false)]
	[Modelo]
	[UnTittle]
	public class EntrevistaInfoCampaingProfile
	{
		public delegate void LoaderHandler(string profileName, ref Texture2D image);

		[IgnoreValue]
		[LayoutConfigUI(width = 270, height = 453)]
		[SelfDrawing(metodo = "ProductorDeGrupoUI", setConfig = true)]
		public MultipleValorElemento<string, bool> profile;

		public GrupoProfileIndependiente grupo;

		public event LoaderHandler onPortraitLoad;

		protected IUIElemento ProductorDeGrupoUI(IUIPanel panel)
		{
			if (grupo != null)
			{
				UnityEngine.Object.Destroy(grupo);
			}
			grupo = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.profileIndependiente);
			grupo.Init(0);
			grupo.DoLoad(profile.item1, GrupoProfile.LoadingMode.displayOnly, CustomLoaderHandler);
			return grupo;
		}

		public void Cleared()
		{
			if (grupo != null)
			{
				UnityEngine.Object.Destroy(grupo);
			}
			grupo = null;
		}

		private void CustomLoaderHandler(string archivoNombre, ref Texture2D image)
		{
			this.onPortraitLoad?.Invoke(archivoNombre, ref image);
		}
	}
}
