using System;
using Assets.Base.Controllers;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Characters;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Masculinos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Alteradores.Holders.Masculinos;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime
{
	public class MaleCharacterInfo : CustomMonobehaviour, IMaleCharAtributos
	{
		private ModificableDeFloat m_sumadorDePorcentageUbicacion = new ModificableDeFloat(0f);

		private ModificableDeFloat m_sumadorDePorcentageOutfit = new ModificableDeFloat(0f);

		private ControlladorDeMaleShapes m_ControlladorDeMaleShapes;

		private ControlladorDeMaleHeight m_ControlladorDeMaleHeight;

		float IMaleCharAtributos.muscle => ((ControllerGenericoDeShapesKey)(object)m_ControlladorDeMaleShapes).GetModificablesDeShape(MapaSingleton<MapaDeMaleBlendShapes>.instance.muscle).valorCalculado;

		float IMaleCharAtributos.thin => ((ControllerGenericoDeShapesKey)(object)m_ControlladorDeMaleShapes).GetModificablesDeShape(MapaSingleton<MapaDeMaleBlendShapes>.instance.thin).valorCalculado;

		float IMaleCharAtributos.old => ((ControllerGenericoDeShapesKey)(object)m_ControlladorDeMaleShapes).GetModificablesDeShape(MapaSingleton<MapaDeMaleBlendShapes>.instance.old).valorCalculado;

		float IMaleCharAtributos.fat => ((ControllerGenericoDeShapesKey)(object)m_ControlladorDeMaleShapes).GetModificablesDeShape(MapaSingleton<MapaDeMaleBlendShapes>.instance.fat).valorCalculado;

		public float package => ((ControllerGenericoDeShapesKey)(object)m_ControlladorDeMaleShapes).GetModificablesDeShape(MapaSingleton<MapaDeMaleBlendShapes>.instance.package).valorCalculado;

		public float altura => MathfExtension.InverseLerpConMedio(minAlturaMod, 1f, maxAlturaMod, m_ControlladorDeMaleHeight.alturaModding.valorCalculado) * 100f;

		public float money
		{
			get
			{
				if (m_sumadorDePorcentageUbicacion.Count > 0 && m_sumadorDePorcentageOutfit.Count > 0)
				{
					return (m_sumadorDePorcentageUbicacion.AdicinarValorIncluyendo(0f) + m_sumadorDePorcentageOutfit.AdicinarValorIncluyendo(0f)) / 2f;
				}
				if (m_sumadorDePorcentageUbicacion.Count > 0)
				{
					return m_sumadorDePorcentageUbicacion.AdicinarValorIncluyendo(0f);
				}
				if (m_sumadorDePorcentageOutfit.Count > 0)
				{
					return m_sumadorDePorcentageOutfit.AdicinarValorIncluyendo(0f);
				}
				return 0f;
			}
		}

		public ModificableDeFloat sumadorDePorcentageUbicacion => m_sumadorDePorcentageUbicacion;

		public ModificableDeFloat sumadorDePorcentageOutfit => m_sumadorDePorcentageOutfit;

		public float maxAlturaMod => 2f;

		public float minAlturaMod => 0.2f;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControlladorDeMaleShapes = this.GetComponentEnRoot<ControlladorDeMaleShapes>();
			if ((UnityEngine.Object)(object)m_ControlladorDeMaleShapes == null)
			{
				throw new ArgumentNullException("m_ControlladorDeMaleShapes", "m_ControlladorDeMaleShapes null reference.");
			}
			m_ControlladorDeMaleHeight = this.GetComponentEnRoot<ControlladorDeMaleHeight>();
			if (m_ControlladorDeMaleHeight == null)
			{
				throw new ArgumentNullException("m_ControlladorDeMaleHeight", "m_ControlladorDeMaleHeight null reference.");
			}
		}
	}
}
