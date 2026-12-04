using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Mapas;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles
{
	public class AutoRatingProfilePreview : Singleton<AutoRatingProfilePreview>
	{
		public LoaderInterpretacionDeApariencia loaderInterpretacionDeApariencia;

		public PreviewCamera frontal;

		public PreviewCamera lateral;

		public PreviewCamera frontalCloseUp;

		public PreviewCamera lateralCloseUp;

		public RenderTexture renderTexture;

		private Dictionary<LuzEnEscena, bool> m_stadoLuces;

		protected override void DoAwake()
		{
			base.DoAwake();
			if (loaderInterpretacionDeApariencia == null)
			{
				throw new ArgumentNullException("loaderInterpretacionDeApariencia", "loaderInterpretacionDeApariencia null reference.");
			}
			if (frontal == null)
			{
				throw new ArgumentNullException("frontal", "frontal null reference.");
			}
			if (lateral == null)
			{
				throw new ArgumentNullException("lateral", "lateral null reference.");
			}
			if (frontalCloseUp == null)
			{
				throw new ArgumentNullException("frontalCloseUp", "frontalCloseUp null reference.");
			}
			if (lateralCloseUp == null)
			{
				throw new ArgumentNullException("lateralCloseUp", "lateralCloseUp null reference.");
			}
			if (renderTexture == null)
			{
				throw new ArgumentNullException("renderTexture", "renderTexture null reference.");
			}
			frontalCloseUp.delay *= 2f;
			lateralCloseUp.delay *= 2f;
			esGlobal = true;
		}

		private void Start()
		{
			GlobalUpdater.instancia.Invokar(Ocultar, 1f);
		}

		public void Mostrar()
		{
			m_stadoLuces = Singleton<LucesEnEscena>.instance.GetCurrentState();
			Singleton<LucesEnEscena>.instance.SetDirectionalsState(enabled: false);
			base.gameObject.SetActive(value: true);
		}

		public void Ocultar()
		{
			loaderInterpretacionDeApariencia.LoadInterpretacion(ref MapaSingleton<MapaSingletonDefaultInterpretacion>.instance.interpretacion);
			base.gameObject.SetActive(value: false);
			if (m_stadoLuces != null)
			{
				Singleton<LucesEnEscena>.instance.SetState(m_stadoLuces);
			}
		}

		public void TakeFrame()
		{
			frontal.TakeFrame();
			lateral.TakeFrame();
			frontalCloseUp.TakeFrame();
			lateralCloseUp.TakeFrame();
		}
	}
}
