using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[Serializable]
	public class PenetradorHits : ILimpiarPenisHit, IAñadirPenisHit
	{
		private int m_cantidadRealDeHitsContraPartes;

		private HashSet<Collider> m_todosLosCollidersDePenesSet;

		private Queue<PenisPartHit> pool = new Queue<PenisPartHit>();

		public PenisPartHit primero
		{
			get
			{
				if (todos.Count == 0)
				{
					return null;
				}
				return todos[0];
			}
		}

		private List<PenisPartHit> todos { get; set; }

		private Dictionary<PenisPart, PenisPartHit> partesDic { get; set; }

		public IEnumerable<KeyValuePair<PenisPart, PenisPartHit>> diccEnumerable => partesDic;

		public int cantidadRealDeHitsContraPartes => m_cantidadRealDeHitsContraPartes;

		public bool hayHits => todos.Count > 0;

		public int count
		{
			get
			{
				if (todos.Count != partesDic.Count)
				{
					throw new InvalidOperationException();
				}
				return todos.Count;
			}
		}

		public PenisPartHit this[PenisPart i]
		{
			get
			{
				if (partesDic.TryGetValue(i, out var value))
				{
					return value;
				}
				return null;
			}
		}

		public PenisPartHit this[int i]
		{
			get
			{
				if (todos.Count >= i + 1)
				{
					return todos[i];
				}
				return null;
			}
		}

		internal PenetradorHits()
		{
			todos = new List<PenisPartHit>();
			m_todosLosCollidersDePenesSet = new HashSet<Collider>();
			partesDic = new Dictionary<PenisPart, PenisPartHit>();
		}

		public bool ContainsKey(PenisPart key)
		{
			return partesDic.ContainsKey(key);
		}

		public bool ContainsCollider(Collider peneCollider)
		{
			return m_todosLosCollidersDePenesSet.Contains(peneCollider);
		}

		public void Clear()
		{
			((ILimpiarPenisHit)this).Limpiar();
		}

		public bool Contiene(Character chara)
		{
			if (chara == null)
			{
				return false;
			}
			for (int i = 0; i < todos.Count; i++)
			{
				PenisPartHit penisPartHit = todos[i];
				if (penisPartHit.penis.inmediateOwner == chara || penisPartHit.penis.GetRootOwner() == chara)
				{
					return true;
				}
			}
			return false;
		}

		public void Remove(PenisPart key)
		{
			if (partesDic.TryGetValue(key, out var value))
			{
				partesDic.Remove(key);
				todos.Remove(value);
				for (int i = 0; i < key.mainCollider.collidersV2.Count; i++)
				{
					m_todosLosCollidersDePenesSet.Remove(key.mainCollider.collidersV2[i]);
				}
				for (int j = 0; j < key.complementoCollider.collidersV2.Count; j++)
				{
					m_todosLosCollidersDePenesSet.Remove(key.complementoCollider.collidersV2[j]);
				}
				((ILimpiarPenisHit)value).Limpiar();
				pool.Enqueue(value);
			}
		}

		public void Remove(IPeneConPartes owner)
		{
			foreach (PenisPart item in owner.enumerator)
			{
				Remove(item);
			}
		}

		public void ObtenerPenes(IList<IPeneConPartes> result)
		{
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			if (result.Count > 0)
			{
				result.Clear();
			}
			for (int i = 0; i < todos.Count; i++)
			{
				Penetrador penis = todos[i].penis;
				if (penis != null && !result.Contains(penis))
				{
					result.Add(penis);
				}
			}
		}

		public void ObtenerPenes(IList<Penetrador> result)
		{
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			if (result.Count > 0)
			{
				result.Clear();
			}
			for (int i = 0; i < todos.Count; i++)
			{
				Penetrador penis = todos[i].penis;
				if (penis != null && !result.Contains(penis))
				{
					result.Add(penis);
				}
			}
		}

		void ILimpiarPenisHit.Limpiar()
		{
			m_cantidadRealDeHitsContraPartes = 0;
			if (partesDic.Count > 0)
			{
				partesDic.Clear();
			}
			if (todos.Count > 0)
			{
				foreach (PenisPartHit todo in todos)
				{
					((ILimpiarPenisHit)todo).Limpiar();
					pool.Enqueue(todo);
				}
				todos.Clear();
			}
			m_todosLosCollidersDePenesSet.Clear();
		}

		void IAñadirPenisHit.Añadir(Dictionary<PenisPart, RaycastHit> hits, float largoAgujero, int CantidadRealDeHitsContraPartes)
		{
			if (hits.Count == 0)
			{
				throw new InvalidOperationException();
			}
			m_cantidadRealDeHitsContraPartes = CantidadRealDeHitsContraPartes;
			foreach (KeyValuePair<PenisPart, RaycastHit> hit in hits)
			{
				if (Poblar(hit, largoAgujero, out var resultado))
				{
					todos.Add(resultado);
					for (int i = 0; i < hit.Key.mainCollider.collidersV2.Count; i++)
					{
						m_todosLosCollidersDePenesSet.Add(hit.Key.mainCollider.collidersV2[i]);
					}
					for (int j = 0; j < hit.Key.complementoCollider.collidersV2.Count; j++)
					{
						m_todosLosCollidersDePenesSet.Add(hit.Key.complementoCollider.collidersV2[j]);
					}
				}
			}
			todos.Sort((PenisPartHit a, PenisPartHit b) => a.hit.Value.distance.CompareTo(b.hit.Value.distance));
			for (int num = 0; num < todos.Count; num++)
			{
				PenisPartHit penisPartHit = todos[num];
				try
				{
					partesDic.Add(penisPartHit.penisPart, penisPartHit);
				}
				catch (Exception ex)
				{
					Debug.LogError(ex);
					throw ex;
				}
			}
		}

		private bool Poblar(KeyValuePair<PenisPart, RaycastHit> h, float largoAgujero, out PenisPartHit resultado)
		{
			resultado = Get();
			return ((IPoblarPenisHit)resultado).Poblar(h.Value, h.Key, largoAgujero);
		}

		private PenisPartHit Get()
		{
			if (pool.Count == 0)
			{
				return new PenisPartHit();
			}
			return pool.Dequeue();
		}
	}
}
