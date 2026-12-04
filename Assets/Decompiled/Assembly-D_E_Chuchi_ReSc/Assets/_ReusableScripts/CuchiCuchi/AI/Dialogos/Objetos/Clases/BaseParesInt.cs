using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	public abstract class BaseParesInt<T_Par, T_Flag> where T_Par : BaseParInt<T_Flag>
	{
		[Tooltip("para todos menos:")]
		public bool invertirFlags;

		public BaseParesIntCualquieraConfig cualquieraConfig = new BaseParesIntCualquieraConfig();

		[Range(0f, 1f)]
		public float modDePuntaje = 1f;

		[SerializeField]
		[CoolArrayItem]
		protected List<T_Par> pares = new List<T_Par>();

		private Dictionary<int, T_Par> m_dicc;

		[NonSerialized]
		private bool m_init;

		public abstract int GetInt(T_Flag flag);

		public bool ContieneFlag(T_Flag flag, out T_Par par)
		{
			checkInit();
			return m_dicc.TryGetValue(GetInt(flag), out par);
		}

		private void checkInit()
		{
			if (m_init)
			{
				return;
			}
			if (Application.isPlaying)
			{
				m_init = true;
			}
			m_dicc = new Dictionary<int, T_Par>();
			float num = float.MaxValue;
			foreach (T_Par pare in pares)
			{
				if (!m_dicc.TryGetValue(pare.GetInt(), out var _))
				{
					m_dicc.Add(pare.GetInt(), pare);
					if (pare.puntaje <= 0f)
					{
						Debug.LogWarning("puntaje de par " + pare.GetType().Name + ", de Config " + GetType().Name + " es zero, pusible error al momento de configurar");
					}
					if (pare.puntaje < num)
					{
						num = pare.puntaje;
					}
				}
			}
			if ((invertirFlags || pares.Count == 0) && cualquieraConfig.puntajeParaCualquiera == 0f)
			{
				Debug.LogWarning("puntaje para cualquiera es zero en mapa de: " + GetType().Name);
			}
		}
	}
}
