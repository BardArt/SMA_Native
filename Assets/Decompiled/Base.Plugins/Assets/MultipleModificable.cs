using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public abstract class MultipleModificable<T_Mod, T_Val> : IModificable<T_Mod, T_Val>, IModificable, ISerializationCallbackReceiver where T_Mod : class, IValuable<T_Val> where T_Val : struct, IValorModificable<T_Val>
	{
		private int NextObjectModifierId = int.MinValue;

		private readonly Dictionary<int, T_Mod> m_modificadores = new Dictionary<int, T_Mod>();

		private readonly Dictionary<EntityId, int> ObjectModifierIds = new Dictionary<EntityId, int>();

		private readonly Dictionary<int, EntityId> ModifierEntities = new Dictionary<int, EntityId>();

		[SerializeField]
		private List<T_Mod> m_mods = new List<T_Mod>();

		public IReadOnlyDictionary<int, T_Mod> modificadores => m_modificadores;

		public int Count => m_mods.Count;

		protected T_Mod this[int i] => m_mods[i];

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		public void SetAllTo(T_Val val)
		{
			for (int i = 0; i < m_mods.Count; i++)
			{
				m_mods[i].valor = val;
			}
		}

		public bool TryAddModificador(T_Mod mod)
		{
			if (mod == null)
			{
				return false;
			}
			if (mod is ISingleOwnerValuable<T_Val> singleOwnerValuable && singleOwnerValuable.owner != this)
			{
				Debug.LogError("no se puede añadir un modificador de un solo owner");
				return false;
			}
			if (m_modificadores.ContainsKey(mod.id))
			{
				return false;
			}
			m_modificadores.Add(mod.id, mod);
			m_mods.Add(mod);
			return true;
		}

		public T_Mod AddModificador(string id)
		{
			try
			{
				return AddModificador(id.GetHashCode());
			}
			catch (Exception)
			{
				throw;
			}
		}

		public bool Contiene(T_Mod mod)
		{
			if (mod == null)
			{
				return false;
			}
			if (mod is ISingleOwnerValuable<T_Val> singleOwnerValuable && singleOwnerValuable.owner != this)
			{
				Debug.LogError("modificador de un solo owner no pertenece a este modificable");
				TryRemoverModificador(mod);
				return false;
			}
			return m_modificadores.ContainsKey(mod.id);
		}

		public bool Contiene(object mod)
		{
			return Contiene(mod as T_Mod);
		}

		public bool TryRemoverModificador(T_Mod mod)
		{
			return mod != null && RemoverModificador(mod.id);
		}

		public bool TryRemoverModificadorAndSetNull(ref T_Mod mod)
		{
			if (TryRemoverModificador(mod))
			{
				mod = null;
				return true;
			}
			return false;
		}

		public bool TryRemoverModificador(object mod)
		{
			return TryRemoverModificador(mod as T_Mod);
		}

		public bool TryLoadModificador(object mod)
		{
			return TryAddModificador(mod as T_Mod);
		}

		public T_Mod AddModificador(int id)
		{
			try
			{
				if (m_modificadores.TryGetValue(id, out var value))
				{
					return value;
				}
				value = InstanciarModificador(id);
				m_modificadores.Add(id, value);
				m_mods.Add(value);
				return value;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public void ModificarValor(ref T_Val valor)
		{
			for (int i = 0; i < m_mods.Count; i++)
			{
				T_Val other = m_mods[i].valor;
				valor.Modificar(ref other);
			}
		}

		public void MaximoValorIncluyendo(ref T_Val valor)
		{
			for (int i = 0; i < m_mods.Count; i++)
			{
				T_Val other = m_mods[i].valor;
				valor.Max(ref other);
			}
		}

		public T_Val? TryAdicionarValorIncluyendo()
		{
			if (m_mods.Count == 0)
			{
				return null;
			}
			T_Val valor = default(T_Val);
			AdicionarValorIncluyendo(ref valor);
			return valor;
		}

		public void AdicionarValorIncluyendo(ref T_Val valor)
		{
			if (m_mods.Count != 0)
			{
				for (int i = 0; i < m_mods.Count; i++)
				{
					T_Val other = m_mods[i].valor;
					valor.Adicionar(ref other);
				}
			}
		}

		public void PromediarConValor(ref T_Val valor)
		{
			if (m_mods.Count != 0)
			{
				AdicionarValorIncluyendo(ref valor);
				valor.DividorPor(m_mods.Count + 1);
			}
		}

		public void PromediarNormalizadoConValor(ref T_Val valor)
		{
			if (m_mods.Count != 0)
			{
				T_Val val = valor;
				T_Val valor2 = valor;
				AdicionarValorIncluyendo(ref valor2);
				T_Val val2 = default(T_Val);
				for (int i = -1; i < m_mods.Count; i++)
				{
					T_Val other = ((i >= 0) ? m_mods[i].valor : val);
					T_Val other2 = other;
					other2.DividorPor(ref valor2);
					other.Modificar(ref other2);
					val2.Adicionar(ref other);
				}
				valor = val2;
			}
		}

		public void PromediarSinValor(out T_Val result)
		{
			result = default(T_Val);
			if (m_mods.Count != 0)
			{
				for (int i = 0; i < m_mods.Count; i++)
				{
					T_Val other = m_mods[i].valor;
					result.Adicionar(ref other);
				}
				result.DividorPor(m_mods.Count);
			}
		}

		public void MinimoValorIncluyendo(ref T_Val valor)
		{
			for (int i = 0; i < m_mods.Count; i++)
			{
				T_Val other = m_mods[i].valor;
				valor.Min(ref other);
			}
		}

		public void MaximoValorAbsolutoIncluyendo(ref T_Val valor)
		{
			for (int i = 0; i < m_mods.Count; i++)
			{
				T_Val other = m_mods[i].valor;
				valor.MaxAbs(ref other);
			}
		}

		public T_Mod ObtenerModificadorNotNull(int id)
		{
			if (m_modificadores.TryGetValue(id, out var value))
			{
				return value;
			}
			return AddModificador(id);
		}

		public T_Mod ObtenerModificadorNotNull(string id)
		{
			int hashCode = id.GetHashCode();
			if (m_modificadores.TryGetValue(hashCode, out var value))
			{
				return value;
			}
			return AddModificador(hashCode);
		}

		public T_Mod ObtenerModificadorNotNull(UnityEngine.Object ObjID)
		{
			var entityId = ObjID.GetEntityId();
			if (ObjectModifierIds.TryGetValue(entityId, out var id))
			{
				return m_modificadores[id];
			}
			do
			{
				id = NextObjectModifierId++;
			}
			while (m_modificadores.ContainsKey(id));

			var modifier = AddModificador(id);
			TrackObjectModifier(entityId, id);
			return modifier;
		}

		public void LoadModificador(ref T_Mod mod, UnityEngine.Object ObjID)
		{
			if (mod == null)
			{
				mod = ObtenerModificadorNotNull(ObjID);
				return;
			}
			if (!m_modificadores.TryGetValue(mod.id, out var existing))
			{
				if (mod is ISingleOwnerValuable<T_Val> singleOwnerValuable && singleOwnerValuable.owner != this)
				{
					Debug.LogError("no se puede añadir un modificador de otro owner", ObjID);
					return;
				}
				m_modificadores.Add(mod.id, mod);
				m_mods.Add(mod);
			}
			else if (!ReferenceEquals(existing, mod))
			{
				return;
			}
			if (ObjID != null)
			{
				TrackObjectModifier(ObjID.GetEntityId(), mod.id);
			}
		}

		private void TrackObjectModifier(EntityId Entity, int Id)
		{
			if (!ModifierEntities.ContainsKey(Id) && ObjectModifierIds.TryAdd(Entity, Id))
			{
				ModifierEntities.Add(Id, Entity);
			}
		}

		public bool TryRemoverModificador(string id)
		{
			return RemoverModificador(id.GetHashCode());
		}

		public void RemoverModificador(string id)
		{
			RemoverModificador(id.GetHashCode());
		}

		public bool RemoverModificador(int id)
		{
			if (!m_modificadores.Remove(id, out var value))
			{
				return false;
			}
			if (ModifierEntities.Remove(id, out var entityId))
			{
				ObjectModifierIds.Remove(entityId);
			}
			m_mods.Remove(value);
			return true;
		}

		public void RemoverModificador(UnityEngine.Object ObjID)
		{
			if (ObjectModifierIds.TryGetValue(ObjID.GetEntityId(), out var id))
			{
				RemoverModificador(id);
			}
		}

		public void RemoverModificador(T_Mod mod)
		{
			RemoverModificador(mod.id);
		}

		protected abstract T_Mod InstanciarModificador(int id);

		public T_Val? TryObtenerMaximoValor()
		{
			if (m_mods.Count == 0)
			{
				return null;
			}
			T_Val valor = m_mods[0].valor;
			if (m_mods.Count == 1)
			{
				return valor;
			}
			for (int i = 1; i < m_mods.Count; i++)
			{
				T_Val other = m_mods[i].valor;
				valor.Max(ref other);
			}
			return valor;
		}

		public T_Val? TryObtenerMinimoValor()
		{
			if (m_mods.Count == 0)
			{
				return null;
			}
			T_Val valor = m_mods[0].valor;
			if (m_mods.Count == 1)
			{
				return valor;
			}
			for (int i = 1; i < m_mods.Count; i++)
			{
				T_Val other = m_mods[i].valor;
				valor.Min(ref other);
			}
			return valor;
		}

		public T_Val? TryObtenerMaximoValorAbsoluto()
		{
			if (m_mods.Count == 0)
			{
				return null;
			}
			T_Val valor = m_mods[0].valor;
			if (m_mods.Count == 1)
			{
				return valor;
			}
			for (int i = 1; i < m_mods.Count; i++)
			{
				T_Val other = m_mods[i].valor;
				valor.MaxAbs(ref other);
			}
			return valor;
		}

		public T_Val? TryObtenerModificador()
		{
			if (m_mods.Count == 0)
			{
				return null;
			}
			T_Val valor = m_mods[0].valor;
			if (m_mods.Count == 1)
			{
				return valor;
			}
			for (int i = 1; i < m_mods.Count; i++)
			{
				T_Val other = m_mods[i].valor;
				valor.Modificar(ref other);
			}
			return valor;
		}

		public T_Val? TryObtenerPromedio()
		{
			if (m_mods.Count == 0)
			{
				return null;
			}
			T_Val valor = m_mods[0].valor;
			if (m_mods.Count == 1)
			{
				return valor;
			}
			for (int i = 1; i < m_mods.Count; i++)
			{
				T_Val other = m_mods[i].valor;
				valor.Adicionar(ref other);
			}
			valor.DividorPor(m_mods.Count);
			return valor;
		}

		public T_Val? TryObtenerPromedioNormalizado()
		{
			if (m_mods.Count == 0)
			{
				return null;
			}
			if (m_mods.Count == 1)
			{
				return m_mods[0].valor;
			}
			T_Val valor = default(T_Val);
			AdicionarValorIncluyendo(ref valor);
			T_Val value = default(T_Val);
			for (int i = 0; i < m_mods.Count; i++)
			{
				T_Val other = m_mods[i].valor;
				T_Val other2 = other;
				other2.DividorPor(ref valor);
				other.Modificar(ref other2);
				value.Adicionar(ref other);
			}
			return value;
		}
	}
}
