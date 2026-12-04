using System;
using System.Collections.Generic;
using System.Linq;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	[Serializable]
	public class InteraccionInfo
	{
		private Dictionary<int, InteraccionEffectorParInfo> m_interaccionEffectorsSet;

		[Header("No compatible con modificacion de items en runtime")]
		[SerializeField]
		[CoolArrayItem]
		private List<InteraccionEffectorParInfo> interaccionEffectors = new List<InteraccionEffectorParInfo>();

		public IReadOnlyList<InteraccionEffectorParInfo> effectorsInteractions => interaccionEffectors;

		public IReadOnlyDictionary<int, InteraccionEffectorParInfo> effectorsInteractionsDictionary => m_interaccionEffectorsSet;

		public bool isValid
		{
			get
			{
				if (interaccionEffectors.Count == 0)
				{
					return false;
				}
				for (int i = 0; i < interaccionEffectors.Count; i++)
				{
					InteraccionEffectorParInfo interaccionEffectorParInfo = interaccionEffectors[i];
					if (interaccionEffectorParInfo.activado)
					{
						if (interaccionEffectorParInfo == null)
						{
							return false;
						}
						if (!interaccionEffectorParInfo.isValid)
						{
							return false;
						}
					}
				}
				return true;
			}
		}

		public void Init()
		{
			m_interaccionEffectorsSet = interaccionEffectors.ToDictionary((InteraccionEffectorParInfo i) => (int)i.fullBodyBipedEffector);
		}

		public float ObtenerDuracion()
		{
			float num = 0f;
			for (int i = 0; i < interaccionEffectors.Count; i++)
			{
				InteraccionEffectorParInfo interaccionEffectorParInfo = interaccionEffectors[i];
				if (interaccionEffectorParInfo.activado && interaccionEffectorParInfo.isValid && interaccionEffectorParInfo.interactionObject.length > num)
				{
					num = interaccionEffectorParInfo.interactionObject.length;
				}
			}
			return num;
		}

		public InteraccionEffectorParInfo BuscarParaEffector(FullBodyBipedEffector effector)
		{
			for (int i = 0; i < interaccionEffectors.Count; i++)
			{
				if (interaccionEffectors[i].fullBodyBipedEffector == effector)
				{
					return interaccionEffectors[i];
				}
			}
			return null;
		}
	}
}
