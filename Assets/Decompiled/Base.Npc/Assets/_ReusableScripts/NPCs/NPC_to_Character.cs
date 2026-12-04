using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.NPCs
{
	[RequireComponent(typeof(IBuscadorDeCharactersUnicosExistentes))]
	public class NPC_to_Character : Singleton<NPC_to_Character>
	{
		private IBuscadorDeCharactersUnicosExistentes m_buscador;

		protected override void Awaking()
		{
			base.Awaking();
			m_buscador = GetComponent<IBuscadorDeCharactersUnicosExistentes>();
			if (m_buscador == null)
			{
				throw new ArgumentNullException("someObject", "someObject null reference.");
			}
		}

		public ICharacterUnico TryGet(INpcIdentificable npc)
		{
			if (npc == null)
			{
				return null;
			}
			return m_buscador.TryFind(npc.NpcID);
		}

		public ICharacterUnico TryGet(Guid id)
		{
			if (id == Guid.Empty)
			{
				return null;
			}
			return m_buscador.TryFind(id);
		}

		public ICharacterUnico TryGet(string id)
		{
			if (string.IsNullOrWhiteSpace(id) || !Guid.TryParse(id, out var result))
			{
				return null;
			}
			return m_buscador.TryFind(result);
		}
	}
}
