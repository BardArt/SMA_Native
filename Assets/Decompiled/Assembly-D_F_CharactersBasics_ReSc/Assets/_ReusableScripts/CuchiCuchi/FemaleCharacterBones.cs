using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public sealed class FemaleCharacterBones : CustomUpdatedMonobehaviourBase
	{
		private bool m_charLoaded;

		private Character m_Character;

		private Dictionary<(ParteDelCuerpoHumano, Side), Transform> m_scalersSegunParteSide = new Dictionary<(ParteDelCuerpoHumano, Side), Transform>();

		public Character character
		{
			get
			{
				if (!m_charLoaded)
				{
					m_Character = this.GetComponentEnRoot<Character>();
					m_charLoaded = true;
				}
				return m_Character;
			}
		}

		public Transform ObtenerScaleBone(ParteDelCuerpoHumano parte, Side side)
		{
			(ParteDelCuerpoHumano, Side) key = (parte, side);
			if (m_scalersSegunParteSide.TryGetValue(key, out var value))
			{
				return value;
			}
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string text = instance.ObtenerNombreDeHuesoScaler(parte, side);
			if (text == null)
			{
				throw new ArgumentNullException("n", "n null reference.");
			}
			value = instance.ObtenerHueso(text, character.bodyAnimator);
			if (value == null)
			{
				throw new ArgumentNullException("trans", "trans null reference.");
			}
			m_scalersSegunParteSide.Add(key, value);
			return value;
		}
	}
}
