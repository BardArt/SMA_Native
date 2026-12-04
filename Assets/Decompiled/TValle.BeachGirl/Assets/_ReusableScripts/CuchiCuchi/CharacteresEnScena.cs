using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public abstract class CharacteresEnScena<TSystema> : Singleton<TSystema> where TSystema : CharacteresEnScena<TSystema>
	{
		private Dictionary<Guid, ICharacterUnico> m_characteresPorID = new Dictionary<Guid, ICharacterUnico>();

		private List<ICharacterUnico> m_ICharacteresUnicos = new List<ICharacterUnico>();

		[SerializeField]
		private List<Component> m_ICharacterUnicoObjectsEditor = new List<Component>();

		private Dictionary<ICharacter, List<ICharacter>> m_slavesDeMaster = new Dictionary<ICharacter, List<ICharacter>>();

		private List<(ICharacter, ICharacter)> m_masterDeSlave = new List<(ICharacter, ICharacter)>();

		private SimplePoolDeCollection<List<ICharacter>, ICharacter> m_poolDeSlaveList = new SimplePoolDeCollection<List<ICharacter>, ICharacter>();

		private ForcedUpdateId m_lastUpdateMasterID;

		private Dictionary<ICharacter, Dictionary<Type, WeakReference>> m_characterSingleComponentsCache = new Dictionary<ICharacter, Dictionary<Type, WeakReference>>();

		public IReadOnlyList<ICharacterUnico> characteres => m_ICharacteresUnicos;

		public event Action<TSystema> changed;

		public void Registrar(ICharacterUnico character)
		{
			if (m_characteresPorID.ContainsKey(character.ID_Unico))
			{
				Debug.LogError("Character con id: " + character.ID_Unico.ToString() + " ya esta registrado");
				return;
			}
			m_characteresPorID.Add(character.ID_Unico, character);
			m_ICharacteresUnicos.Add(character);
			if (Application.isEditor)
			{
				m_ICharacterUnicoObjectsEditor.Add(character as Component);
			}
			this.changed?.Invoke((TSystema)this);
		}

		public void Unregistrar(ICharacterUnico character)
		{
			if (m_characteresPorID.Remove(character.ID_Unico))
			{
				m_ICharacteresUnicos.Remove(character);
				m_characterSingleComponentsCache.Remove(character);
				if (Application.isEditor)
				{
					m_ICharacterUnicoObjectsEditor.Remove(character as Component);
				}
				this.changed?.Invoke((TSystema)this);
			}
		}

		public void FindSingleCachedComponents<T>(IList<T> result, bool includeInactive) where T : class
		{
			for (int i = 0; i < m_ICharacteresUnicos.Count; i++)
			{
				T val = FindCachedComponent<T>(m_ICharacteresUnicos[i], m_characterSingleComponentsCache, includeInactive);
				if (val != null)
				{
					result.Add(val);
				}
			}
		}

		public T FindSingleCachedComponent<T>(Guid id, bool includeInactive) where T : class
		{
			if (!m_characteresPorID.TryGetValue(id, out var value))
			{
				return null;
			}
			return FindCachedComponent<T>(value, m_characterSingleComponentsCache, includeInactive);
		}

		private static T FindCachedComponent<T>(ICharacter target, Dictionary<ICharacter, Dictionary<Type, WeakReference>> mainDicc, bool includeInactive) where T : class
		{
			if (!mainDicc.TryGetValue(target, out var value))
			{
				value = new Dictionary<Type, WeakReference>();
				mainDicc.Add(target, value);
			}
			return FindCachedComponent<T>(target, value, includeInactive);
		}

		private static T FindCachedComponent<T>(ICharacter target, Dictionary<Type, WeakReference> dicc, bool includeInactive) where T : class
		{
			if (!dicc.TryGetValue(typeof(T), out var value))
			{
				T val = ((target != null) ? target.GetComponentInChildren<T>(includeInactive) : null);
				if (val != null)
				{
					value = new WeakReference(val);
					dicc.Add(typeof(T), value);
				}
			}
			return value?.Target as T;
		}

		public ICharacterUnico Obtener(Guid id)
		{
			if (m_characteresPorID.TryGetValue(id, out var value))
			{
				return value;
			}
			return null;
		}

		public T_Char Obtener<T_Char>(string id) where T_Char : class, ICharacterUnico
		{
			Guid id2 = Guid.Parse(id);
			return Obtener<T_Char>(id2);
		}

		public T_Char Obtener<T_Char>(Guid id) where T_Char : class, ICharacterUnico
		{
			if (m_characteresPorID.TryGetValue(id, out var value))
			{
				return (value as T_Char) ?? value.GetComponentEnRoot<T_Char>();
			}
			return null;
		}

		public void Obtener<T_Char>(ICollection<T_Char> resultado, T_Char ignorar = null) where T_Char : class, ICharacterUnico
		{
			for (int i = 0; i < m_ICharacteresUnicos.Count; i++)
			{
				ICharacterUnico characterUnico = m_ICharacteresUnicos[i];
				if (characterUnico != null && characterUnico != ignorar)
				{
					T_Char val = (characterUnico as T_Char) ?? characterUnico.GetComponentEnRoot<T_Char>();
					if (val != null)
					{
						resultado.Add(val);
					}
				}
			}
		}

		public void UpdateMasterCharacters()
		{
			foreach (KeyValuePair<ICharacter, List<ICharacter>> item in m_slavesDeMaster)
			{
				m_poolDeSlaveList.ReturnItem(item.Value);
			}
			m_slavesDeMaster.Clear();
			m_masterDeSlave.Clear();
			for (int i = 0; i < m_ICharacteresUnicos.Count; i++)
			{
				ICharacter character = m_ICharacteresUnicos[i];
				if (character != null)
				{
					m_masterDeSlave.Add((character, character.GetMasterRoot()));
				}
			}
			for (int j = 0; j < m_masterDeSlave.Count; j++)
			{
				(ICharacter, ICharacter) tuple = m_masterDeSlave[j];
				if (tuple.Item2 != null)
				{
					if (!m_slavesDeMaster.TryGetValue(tuple.Item2, out var value))
					{
						value = m_poolDeSlaveList.GetItem();
						m_slavesDeMaster.Add(tuple.Item2, value);
					}
					value.Add(tuple.Item1);
				}
			}
			m_lastUpdateMasterID = ForcedUpdateId.current;
		}

		public IReadOnlyList<ICharacter> GetSlavesDe(ICharacter master)
		{
			if (!m_lastUpdateMasterID.IsCurrent())
			{
				UpdateMasterCharacters();
			}
			if (m_slavesDeMaster.TryGetValue(master, out var value))
			{
				return value;
			}
			return null;
		}

		public T_Tipo GetSlaveDe<T_Tipo>(ICharacter master) where T_Tipo : class
		{
			if (!m_lastUpdateMasterID.IsCurrent())
			{
				UpdateMasterCharacters();
			}
			if (m_slavesDeMaster.TryGetValue(master, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					if (value[i] is T_Tipo result)
					{
						return result;
					}
				}
			}
			return null;
		}

		public void GetSlavesDe<T_Tipo>(ICharacter master, IList<T_Tipo> result, ISet<T_Tipo> resultSet = null) where T_Tipo : class
		{
			if (!m_lastUpdateMasterID.IsCurrent())
			{
				UpdateMasterCharacters();
			}
			if (!m_slavesDeMaster.TryGetValue(master, out var value))
			{
				return;
			}
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i] is T_Tipo item && (resultSet == null || resultSet.Add(item)))
				{
					result.Add(item);
				}
			}
		}

		public void GetSlavesDeIgnoring<T_Tipo>(ICharacter master, IList<T_Tipo> result, IReadOnlyCollection<T_Tipo> ignore) where T_Tipo : class
		{
			if (!m_lastUpdateMasterID.IsCurrent())
			{
				UpdateMasterCharacters();
			}
			if (!m_slavesDeMaster.TryGetValue(master, out var value))
			{
				return;
			}
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i] is T_Tipo val && !ignore.Contains(val))
				{
					result.Add(val);
				}
			}
		}

		public override SingletonEditorBotones Boton2()
		{
			return new SingletonEditorBotones
			{
				text = "Prin Registrados",
				editorTimeVisible = false
			};
		}

		public override void Aplicar2()
		{
			base.Aplicar2();
			foreach (KeyValuePair<Guid, ICharacterUnico> item in m_characteresPorID)
			{
				MonoBehaviour.print(item.Value.nombreCompleto);
			}
		}

		protected override void InitData(bool esEditorTime)
		{
		}
	}
}
