using System;
using Assets._ReusableScripts.Genetica.NPCs;
using InterfaceFields;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Genetica
{
	public class NPCCharacter : MonoBehaviour, INpcCharacter
	{
		[ConstraintType(typeof(ISujetoNpc), true)]
		[SerializeField]
		private UnityEngine.Object m_npcMap;

		public ISujetoNpc npcMap
		{
			get
			{
				return m_npcMap as ISujetoNpc;
			}
			private set
			{
				m_npcMap = value as UnityEngine.Object;
			}
		}

		public void Init(ISujetoNpc sujetoNPC)
		{
			if (sujetoNPC == null)
			{
				throw new ArgumentNullException("sujetoNPC", "sujetoNPC null reference.");
			}
			npcMap = sujetoNPC;
		}
	}
}
