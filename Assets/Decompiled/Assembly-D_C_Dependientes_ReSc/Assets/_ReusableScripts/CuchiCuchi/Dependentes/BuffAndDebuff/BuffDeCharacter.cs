using System;
using Assets.Base.Tiempo.Runtime.Eventos;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff
{
	[MemoriaRelatedBehaviour]
	public sealed class BuffDeCharacter : EventosUnicosLocales<Character, BuffEvento, BuffEnEspera, BuffAconteciendo>
	{
		public const string MemID = "Buff";

		private IJsonMemoryNode m_memoria;

		[SerializeField]
		private MemoriaDeCharacterBase m_memoriaPermanenteTarget;

		[SerializeReference]
		private ModificadorDeBool m_showingLadingPanel;

		protected override IJsonMemoryNode memoria => m_memoria;

		protected override bool checkEndDateOnLoad => true;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_memoriaPermanenteTarget == null)
			{
				throw new ArgumentNullException("m_memoriaPermanente", "m_memoriaPermanente null reference.");
			}
			if (!m_memoriaPermanenteTarget.permanente)
			{
				throw new InvalidOperationException();
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_showingLadingPanel = Singleton<LoadingPanel>.instance.hidingModificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_showingLadingPanel?.TryRemoverDeOwner();
		}

		protected override bool WasMemoryLoaded()
		{
			return base.owner.isMemoryLoaded;
		}

		protected override void OnMemoryLoaded()
		{
			m_memoria = MemoriaDeCharacterBase.LeerDeep(m_memoriaPermanenteTarget, "Buff", crear: true);
		}

		protected override BuffEvento ProducirInstanciaDesdeMemoria(IJsonMemoryNode eventoMem, string eventoID)
		{
			return Activator.CreateInstance(new SerializableType(eventoMem.FindData("type"))) as BuffEvento;
		}

		protected override void ShowLoadingPanel(string msg)
		{
			if (!string.IsNullOrWhiteSpace(msg))
			{
				Singleton<LoadingPanel>.instance.nextUserText = Singleton<LoadingPanel>.instance.defaultText + msg;
			}
			m_showingLadingPanel.valor.valor = false;
		}

		protected override void HideLoadingPanel()
		{
			m_showingLadingPanel.valor.valor = true;
		}
	}
}
