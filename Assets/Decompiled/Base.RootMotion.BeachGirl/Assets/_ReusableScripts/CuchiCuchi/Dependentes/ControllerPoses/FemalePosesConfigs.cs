using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.ControllerPoses
{
	public sealed class FemalePosesConfigs : Singleton<FemalePosesConfigs>
	{
		private Dictionary<int, ConfiguracionDePoscionSexual> m_ConfigDePose = new Dictionary<int, ConfiguracionDePoscionSexual>();

		[SerializeField]
		[CoolArrayItem]
		private List<ConfiguracionDePoscionSexual> m_configuracionesDePose;

		protected override void InitData(bool esEditorTime)
		{
			foreach (ConfiguracionDePoscionSexual item in m_configuracionesDePose)
			{
				if (!m_ConfigDePose.ContainsKey((int)item.pose))
				{
					m_ConfigDePose.Add((int)item.pose, item);
				}
				else
				{
					Debug.LogError("id de pose repetida: " + item.pose, this);
				}
			}
		}

		public bool ContieneConfig(TipoDePose pose)
		{
			return m_ConfigDePose.ContainsKey((int)pose);
		}

		public ConfiguracionDePoscionSexual GetConfig(TipoDePose pose)
		{
			if (m_ConfigDePose.TryGetValue((int)pose, out var value))
			{
				return value;
			}
			throw new InvalidOperationException("no existe posicion sexual con id: " + pose);
		}
	}
}
