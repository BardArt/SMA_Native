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
	[Panel(width = 480, height = 550, childForceExpandWidth = false)]
	[Modelo]
	[UnTittle]
	public class EntrevistaStartCampaingProfile
	{
		[Texto(height = 90)]
		public string GuiaProf = "*For this new campaign, what kind of model are you looking for?";

		[LayoutConfigUI(width = 270, height = 453)]
		[SelfDrawing(metodo = "ProductorDeGrupoUI", setConfig = true)]
		public MultipleValorElemento<string, bool> profile;

		public GrupoProfileIndependiente grupo;

		public event Action<GrupoProfileIndependiente> onNew;

		public event Action<GrupoProfileIndependiente> onCambiar;

		public event Action<GrupoProfileIndependiente> onEditar;

		protected IUIElemento ProductorDeGrupoUI(IUIPanel panel)
		{
			if (grupo != null)
			{
				UnityEngine.Object.Destroy(grupo);
			}
			grupo = UnityEngine.Object.Instantiate(MapaSingleton<MapaSingletonDeUIPrefabs>.instance.profileIndependiente);
			grupo.Init(0);
			SubscribeToGroups(grupo);
			grupo.DoLoad(string.Empty, GrupoProfile.LoadingMode.none);
			return grupo;
		}

		public void Cleared()
		{
			if (grupo != null)
			{
				UnSubscribeToGroups(grupo);
				UnityEngine.Object.Destroy(grupo);
			}
			grupo = null;
		}

		private void SubscribeToGroups(GrupoProfileIndependiente grupo)
		{
			grupo.onCambiar += Grupo_onCambiar;
			grupo.onEditar += Grupo_onEditar;
			grupo.onNew += Grupo_onNew;
		}

		private void UnSubscribeToGroups(GrupoProfileIndependiente grupo)
		{
			grupo.onCambiar -= Grupo_onCambiar;
			grupo.onEditar -= Grupo_onEditar;
			grupo.onNew -= Grupo_onNew;
		}

		private void Grupo_onNew(GrupoProfile obj)
		{
			this.onNew?.Invoke(grupo);
		}

		private void Grupo_onEditar(GrupoProfile obj)
		{
			this.onEditar?.Invoke(grupo);
		}

		private void Grupo_onCambiar(GrupoProfile obj)
		{
			this.onCambiar?.Invoke(grupo);
		}
	}
}
