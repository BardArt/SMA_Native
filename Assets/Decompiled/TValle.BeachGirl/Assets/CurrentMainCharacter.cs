using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets
{
	public abstract class CurrentMainCharacter<TSingle, TCharacter> : Singleton<TSingle> where TSingle : CurrentMainCharacter<TSingle, TCharacter> where TCharacter : Component
	{
		public delegate void ChangedHandler(TCharacter nuevo, TCharacter viejo, TSingle sender);

		[ReadOnlyUI]
		[SerializeField]
		private TCharacter m_main;

		private Dictionary<Type, WeakReference> m_ComponentsTEMP = new Dictionary<Type, WeakReference>();

		private Dictionary<Type, WeakReference> m_CharactersComponentsTEMP = new Dictionary<Type, WeakReference>();

		public static TCharacter current
		{
			get
			{
				if (!Singleton<TSingle>.IsInScene)
				{
					return null;
				}
				return Singleton<TSingle>.instance.main;
			}
		}

		public TCharacter main => m_main;

		public event ChangedHandler changed;

		public void SetMain(TCharacter mainchar)
		{
			if (mainchar == null)
			{
				throw new ArgumentNullException("mainchar", "mainchar null reference.");
			}
			TCharacter viejo = m_main;
			if (m_main != null)
			{
				RemoveMain();
			}
			else
			{
				viejo = null;
			}
			m_main = mainchar;
			OnChanged(mainchar, viejo);
			this.changed?.Invoke(mainchar, viejo, (TSingle)this);
		}

		public void RemoveMain()
		{
			if (!(m_main == null))
			{
				TCharacter viejo = m_main;
				m_main = null;
				OnChanged(null, viejo);
				this.changed?.Invoke(null, viejo, (TSingle)this);
			}
		}

		public void RemoveMain(TCharacter mainchar)
		{
			if (!(m_main != mainchar))
			{
				RemoveMain();
			}
		}

		protected virtual void OnChanged(TCharacter nuevo, TCharacter viejo)
		{
			m_ComponentsTEMP.Clear();
			m_CharactersComponentsTEMP.Clear();
		}

		public T GetCachedComponent<T>() where T : class
		{
			if (!m_ComponentsTEMP.TryGetValue(typeof(T), out var value))
			{
				TCharacter val = m_main;
				T val2 = (((object)val != null) ? val.GetComponent<T>() : null);
				if (val2 != null)
				{
					value = new WeakReference(val2);
					m_ComponentsTEMP.Add(typeof(T), value);
				}
			}
			return value?.Target as T;
		}

		public bool TryGetCachedComponent<T>(out T component) where T : class
		{
			component = GetCachedComponent<T>();
			return component != null;
		}

		public T GetCachedComponentInCharacter<T>() where T : class
		{
			if (!m_CharactersComponentsTEMP.TryGetValue(typeof(T), out var value))
			{
				TCharacter val = m_main;
				T val2 = (((object)val != null) ? val.GetComponentEnRoot<T>() : null);
				if (val2 != null)
				{
					value = new WeakReference(val2);
					m_CharactersComponentsTEMP.Add(typeof(T), value);
				}
			}
			return value?.Target as T;
		}
	}
}
