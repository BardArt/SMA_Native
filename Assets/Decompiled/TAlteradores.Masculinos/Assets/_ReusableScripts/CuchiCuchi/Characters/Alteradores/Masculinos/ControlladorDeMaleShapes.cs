using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Controladores.Shapes.Runtime;
using Assets.Base.Controllers;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Masculinos
{
	public class ControlladorDeMaleShapes : ControlladorDeShapeDeBody
	{
		private CoolDown m_updateScalaCoolDown = new CoolDown();

		private ModificadorDeFloat m_cheatModMuscle;

		private ModificadorDeFloat m_cheatModTin;

		private ModificadorDeFloat m_cheatModFat;

		private ModificadorDeFloat m_cheatModOld;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.lateUpdate3;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			ConfiguracionGeneralDeCheats instance = Singleton<ConfiguracionGeneralDeCheats>.instance;
			m_cheatModMuscle = GetModificablesDeShape(MapaSingleton<MapaDeMaleBlendShapes>.instance.muscle).modificable.ObtenerModificadorNotNull(instance);
			m_cheatModTin = GetModificablesDeShape(MapaSingleton<MapaDeMaleBlendShapes>.instance.thin).modificable.ObtenerModificadorNotNull(instance);
			m_cheatModFat = GetModificablesDeShape(MapaSingleton<MapaDeMaleBlendShapes>.instance.fat).modificable.ObtenerModificadorNotNull(instance);
			m_cheatModOld = GetModificablesDeShape(MapaSingleton<MapaDeMaleBlendShapes>.instance.old).modificable.ObtenerModificadorNotNull(instance);
		}

		public override void OnUpdateEvent1()
		{
			if (!m_updateScalaCoolDown.isOn)
			{
				ConfiguracionGeneralDeCheats instance = Singleton<ConfiguracionGeneralDeCheats>.instance;
				if (instance.appearanceCheatActivated)
				{
					ConfiguracionGeneralDeCheats.UserData current = instance.current;
					m_cheatModMuscle.valor.valor = Mathf.Clamp(current.heroMuscular, 0.01f, 100f);
					m_cheatModTin.valor.valor = Mathf.Clamp(current.heroThin, 0.01f, 100f);
					m_cheatModFat.valor.valor = Mathf.Clamp(current.heroFat, 0.01f, 100f);
					m_cheatModOld.valor.valor = Mathf.Clamp(current.heroOld, 0.01f, 100f);
				}
				else
				{
					m_cheatModMuscle.valor.valor = 1f;
					m_cheatModTin.valor.valor = 1f;
					m_cheatModFat.valor.valor = 1f;
					m_cheatModOld.valor.valor = 1f;
				}
				m_updateScalaCoolDown.ApplyNext(0.5f);
			}
		}

		[Obsolete("", true)]
		protected override void GetTargetShapeKeys(List<string> resultado)
		{
			MapaDeMaleBlendShapes instance = MapaSingleton<MapaDeMaleBlendShapes>.instance;
			resultado.Add(instance.fat);
			resultado.Add(instance.thin);
			resultado.Add(instance.muscle);
			resultado.Add(instance.old);
			resultado.Add(instance.package);
		}

		protected override void InstantiateShapeKeys(List<IShapeKey> resultado)
		{
			MapaDeMaleBlendShapes instance = MapaSingleton<MapaDeMaleBlendShapes>.instance;
			resultado.Add(new ShapeKey(instance.fat));
			resultado.Add(new ShapeKey(instance.thin));
			resultado.Add(new ShapeKey(instance.muscle));
			resultado.Add(new ShapeKey(instance.old));
			resultado.Add(new ShapeKey(instance.package));
		}

		protected override void OnShapeKeyValoresCreado(ShapeKeyValores valores, IShapeKey shapeKey)
		{
			base.OnShapeKeyValoresCreado(valores, shapeKey);
			valores.range = new ClampRange
			{
				minValue = (shapeKey.polar ? (-100f) : 0f),
				maxValue = 100f
			};
		}
	}
}
