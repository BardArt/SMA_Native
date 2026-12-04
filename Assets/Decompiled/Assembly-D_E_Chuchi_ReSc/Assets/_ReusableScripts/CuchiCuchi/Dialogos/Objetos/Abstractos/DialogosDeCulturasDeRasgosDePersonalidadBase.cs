using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos.Abstractos
{
	public abstract class DialogosDeCulturasDeRasgosDePersonalidadBase<T_dialogos, T_dialogoInfo> : SimpleHolderDeDialogosDeCulturas<T_dialogos, T_dialogoInfo> where T_dialogos : ListaDeDialogos<T_dialogoInfo> where T_dialogoInfo : DialogoInfo, new()
	{
		public bool cualquierRasgo;

		[NonSerialized]
		[Range(0f, 1f)]
		public float scoreModificadorParaCualquierRasgo = 0.66f;

		[SerializeField]
		[CoolArrayItem]
		private RansgoDePersonalidadPuntajeInfo[] m_rasgosInfo;

		private DiccionaryEnum<PersonalidadRasgo, RansgoDePersonalidadPuntajeInfo> m_dic;

		[NonSerialized]
		private bool m_init;

		public ICollection<int> rasgosQContiene
		{
			get
			{
				CheckInit();
				return m_dic.Keys;
			}
		}

		public override bool paraCualquierRasgo => cualquierRasgo;

		public override bool ContieneRasgo(PersonalidadRasgo rasgo)
		{
			CheckInit();
			if (!cualquierRasgo)
			{
				return m_dic.ContainsKey(rasgo);
			}
			return true;
		}

		[Obsolete("TODO: alterar el puntajeBuscando con las emociones del character")]
		public override bool Proc(PersonalidadRasgo rasgo, float puntajeBuscando, out float score)
		{
			score = 0f;
			CheckInit();
			if (!ContieneRasgo(rasgo))
			{
				return false;
			}
			float num = 1f;
			float num2;
			if (!m_dic.TryGetValue(rasgo, out var value))
			{
				num2 = 50f;
				num = scoreModificadorParaCualquierRasgo;
			}
			else
			{
				num2 = value.puntaje;
			}
			float num3 = Mathf.Clamp01(Mathf.Abs(puntajeBuscando - num2) / 100f);
			float num4 = Mathf.Clamp01(Mathf.Abs(puntajeBuscando - 50f) / 100f);
			if ((double)num3 < 0.05)
			{
				score = num;
				return true;
			}
			float num5 = Mathf.Lerp(0.15f, 0.51f, num4 * 2f);
			if (num3 >= num5)
			{
				return false;
			}
			num3 = 1f - num3;
			score = num3 * num;
			num3 = num3.OutPow(2f);
			return num3 >= UnityEngine.Random.value;
		}

		private void CheckInit()
		{
			if (m_init)
			{
				return;
			}
			if (Application.isPlaying)
			{
				m_init = true;
			}
			m_dic = new DiccionaryEnum<PersonalidadRasgo, RansgoDePersonalidadPuntajeInfo>((PersonalidadRasgo i) => (int)i);
			RansgoDePersonalidadPuntajeInfo[] rasgosInfo = m_rasgosInfo;
			foreach (RansgoDePersonalidadPuntajeInfo ransgoDePersonalidadPuntajeInfo in rasgosInfo)
			{
				if (!m_dic.ContainsKey(ransgoDePersonalidadPuntajeInfo.rasgo))
				{
					m_dic.Add(ransgoDePersonalidadPuntajeInfo.rasgo, ransgoDePersonalidadPuntajeInfo);
				}
			}
		}
	}
}
