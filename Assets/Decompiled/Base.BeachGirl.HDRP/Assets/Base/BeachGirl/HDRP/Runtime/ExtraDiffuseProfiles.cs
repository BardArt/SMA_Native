using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

namespace Assets.Base.BeachGirl.HDRP.Runtime
{
	public class ExtraDiffuseProfiles : Singleton<ExtraDiffuseProfiles>
	{
		private Dictionary<DiffusionProfileSettings, int> m_cantidadDeReferencias;

		[ReadOnlyUI]
		[SerializeField]
		private List<DiffusionProfileSettings> m_current = new List<DiffusionProfileSettings>();

		public IReadOnlyList<DiffusionProfileSettings> current => m_current;

		public event Action<ExtraDiffuseProfiles> changed;

		public void Add(DiffusionProfileSettings profile)
		{
			if (!(profile == null))
			{
				if (!m_cantidadDeReferencias.TryGetValue(profile, out var value))
				{
					value = 0;
					m_cantidadDeReferencias.Add(profile, value);
					m_current.Add(profile);
					this.changed?.Invoke(this);
				}
				m_cantidadDeReferencias[profile] = value + 1;
			}
		}

		public void Remove(DiffusionProfileSettings profile)
		{
			bool flag = false;
			for (int num = m_current.Count - 1; num >= 0; num--)
			{
				DiffusionProfileSettings diffusionProfileSettings = m_current[num];
				if (diffusionProfileSettings == null)
				{
					m_current.RemoveAt(num);
					m_cantidadDeReferencias.Remove(diffusionProfileSettings);
					flag = true;
				}
			}
			if (m_cantidadDeReferencias.TryGetValue(profile, out var value))
			{
				value--;
				if (value <= 0)
				{
					m_cantidadDeReferencias.Remove(profile);
					flag = true;
				}
				else
				{
					m_cantidadDeReferencias[profile] = value - 1;
				}
			}
			if (flag)
			{
				this.changed?.Invoke(this);
			}
		}
	}
}
