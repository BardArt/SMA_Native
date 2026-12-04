using System;
using Assets.Base.Tiempo.Runtime.Eventos;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Eventos
{
	[MemoriaRelatedBehaviour]
	public class EmailsInbox : EventosUnicosLocales<Character, EmailRecivedEvento>
	{
		public const string MemID = "EmailsInbox";

		private IJsonMemoryNode m_memoria;

		private MemoriaDeCharacterGeneralPermanente m_memoriaPermanente;

		private BuffDeCharacter m_BuffDeCharacter;

		protected override IJsonMemoryNode memoria => m_memoria;

		protected override bool checkEndDateOnLoad => false;

		public static void Add(EmailRecivedEvento email, string emailsInboxOwnerID, UnityEngine.Object context)
		{
			IJsonMemoryNode allEventsMemory = (IJsonMemoryNode)MemoriaDeCharacterBase.GetPermanentMemoria(MemoriaDeCharacterBase.GetRutaCompleta(MemoriaDeCharacterBase.defaultRuta, emailsInboxOwnerID, MemoriaDeCharacterGeneral.selfMemKeyNameOfMemoriaDeCharacterGeneral)).FindChildNotNull("EmailsInbox");
			EventosUnicosLocales<Character, EmailRecivedEvento, EventosLocales<EmailRecivedEvento>, AconteciendoLocalmente<EmailRecivedEvento>>.SaveToMemory(email, allEventsMemory, context);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_memoriaPermanente = base.owner.GetComponentInChildren<MemoriaDeCharacterGeneralPermanente>();
			if (m_memoriaPermanente == null)
			{
				throw new ArgumentNullException("memoriaPermanente", "memoriaPermanente null reference.");
			}
			m_BuffDeCharacter = base.owner.GetComponentInChildren<BuffDeCharacter>();
			if (m_BuffDeCharacter == null)
			{
				throw new ArgumentNullException("m_BuffDeCharacter", "m_BuffDeCharacter null reference.");
			}
		}

		protected override bool WasMemoryLoaded()
		{
			if (m_BuffDeCharacter.isStared)
			{
				return base.owner.isMemoryLoaded;
			}
			return false;
		}

		protected override void OnMemoryLoaded()
		{
			m_memoria = MemoriaDeCharacterBase.LeerDeep(m_memoriaPermanente, "EmailsInbox", crear: true);
		}

		protected override EmailRecivedEvento ProducirInstanciaDesdeMemoria(IJsonMemoryNode eventoMem, string eventoID)
		{
			return Activator.CreateInstance(new SerializableType(eventoMem.FindData("type"))) as EmailRecivedEvento;
		}

		protected override void ShowLoadingPanel(string msg)
		{
		}

		protected override void HideLoadingPanel()
		{
		}
	}
}
