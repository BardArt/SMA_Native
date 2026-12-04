using System;
using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.Chars.Memorias;
using Assets._ReusableScripts.Memorias;
using Assets._ReusableScripts.Memorias.JsonMemorias;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Memorias.Abstracts
{
	[MemoriaRelatedBehaviour]
	public abstract class SingleControllerDeMemoriaDeCharacter : CustomMonobehaviour
	{
		protected IJsonMemoryNode m_memoria;

		protected Character m_Character;

		protected MemoriaDeCharacterGeneralPermanente m_memoriaPermanente;

		protected abstract string nodeID { get; }

		public static IJsonMemoryNode GetMemoria(MemoriaDeCharacterGeneralPermanente m_memoriaPermanente, string nodeID)
		{
			return MemoriaDeCharacterBase.LeerDeep(m_memoriaPermanente, nodeID, crear: true);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = GetComponentInParent<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_memoriaPermanente = m_Character.GetComponentEnRoot<MemoriaDeCharacterGeneralPermanente>();
			if (m_memoriaPermanente == null)
			{
				throw new ArgumentNullException("memoriaPermanente", "memoriaPermanente null reference.");
			}
			SetYieldStart();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!m_Character.isMemoryLoaded)
			{
				yield return null;
			}
			m_memoria = GetMemoria(m_memoriaPermanente, nodeID);
			LoadFromMemory();
			Subscribe();
		}

		private void Subscribe()
		{
			m_Character.memoryOnSave += M_Character_memoryOnSave;
			m_Character.memoryOnLoad += M_Character_memoryOnLoad;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_Character)
			{
				m_Character.memoryOnSave -= M_Character_memoryOnSave;
				m_Character.memoryOnLoad -= M_Character_memoryOnLoad;
			}
		}

		public abstract void LoadFromMemory();

		public abstract void SaveToMemory();

		[Obsolete("reemplazar por charater guardable", true)]
		private void Memoria_loaded(IMemoryNode<string, string> obj)
		{
			LoadFromMemory();
		}

		[Obsolete("reemplazar por charater guardable", true)]
		private void Memoria_saving(IMemoryNode<string, string> obj)
		{
			SaveToMemory();
		}

		private void M_Character_memoryOnSave(object toMemory, ICharacterGuardableToMemory character)
		{
			SaveToMemory();
		}

		private void M_Character_memoryOnLoad(object fromMemory, ICharacterGuardableToMemory character)
		{
			LoadFromMemory();
		}
	}
}
