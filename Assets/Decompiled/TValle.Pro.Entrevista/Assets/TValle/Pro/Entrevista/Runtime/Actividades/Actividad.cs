using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class Actividad : AplicableCustomMonobehaviour
	{
		public delegate void CharacterChangedHandler(Character nuevo, Character viejo, Actividad sender);

		internal class ComponentCache
		{
			internal Dictionary<Type, object> m_ComponentsTEMP = new Dictionary<Type, object>();
		}

		private static Actividad m_running;

		private static Actividad m_loaded;

		private ComponentCache m_mainPlayerCharacterComponentCache = new ComponentCache();

		private ComponentCache m_mainPlayerCharacterRootComponentCache = new ComponentCache();

		private ComponentCache m_mainNonPlayerCharacterComponentCache = new ComponentCache();

		private ComponentCache m_mainNonPlayerCharacterRootComponentCache = new ComponentCache();

		private IActividadLoader m_loader;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_isInit;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_aborted;

		public static Actividad running => m_running;

		public static Actividad loaded => m_loaded;

		public abstract Character mainPlayerCharacter { get; }

		public abstract Character mainNonPlayerCharacter { get; }

		public virtual bool isInit => m_isInit;

		public virtual bool aborted => m_aborted;

		public abstract string ID { get; }

		public abstract string Name { get; }

		public abstract bool usesCustomLightingByUser { get; }

		public Scene mainScene => loader.mainScene;

		public Scene lightingAndGeometricsScene => loader.lightingAndGeometricsScene;

		public IActividadLoader loader => m_loader;

		public event CharacterChangedHandler mainPlayerChanged;

		public event CharacterChangedHandler mainNonPlayerChanged;

		internal static void ForzeClear()
		{
			m_running = null;
			m_loaded = null;
		}

		public void Init(IActividadLoader Loader)
		{
			if (Loader == null)
			{
				throw new ArgumentNullException("Loader", "Loader null reference.");
			}
			m_loader = Loader;
			OnInit();
			m_isInit = true;
		}

		protected abstract void OnInit();

		internal void OnLoadedByLoader()
		{
			m_loaded = this;
		}

		internal void OnUnLoadedByLoader()
		{
			if (m_loaded == this)
			{
				m_loaded = null;
			}
		}

		internal void OnAborted()
		{
			m_aborted = true;
		}

		protected virtual void OnMainPlayerChanged(Character nuevo, Character viejo)
		{
			m_mainPlayerCharacterComponentCache.m_ComponentsTEMP.Clear();
			m_mainPlayerCharacterRootComponentCache.m_ComponentsTEMP.Clear();
			this.mainPlayerChanged?.Invoke(nuevo, viejo, this);
		}

		protected virtual void OnMainNonPlayerChanged(Character nuevo, Character viejo)
		{
			m_mainNonPlayerCharacterComponentCache.m_ComponentsTEMP.Clear();
			m_mainNonPlayerCharacterRootComponentCache.m_ComponentsTEMP.Clear();
			this.mainPlayerChanged?.Invoke(nuevo, viejo, this);
		}

		public T GetCachedMainPlayerComponent<T>() where T : class
		{
			if (!m_mainPlayerCharacterComponentCache.m_ComponentsTEMP.TryGetValue(typeof(T), out var value))
			{
				Character character = mainPlayerCharacter;
				value = (((object)character != null) ? character.GetComponent<T>() : null);
				m_mainPlayerCharacterComponentCache.m_ComponentsTEMP.Add(typeof(T), value);
			}
			return value as T;
		}

		public T GetCachedMainPlayerComponentInCharacter<T>() where T : class
		{
			if (!m_mainPlayerCharacterRootComponentCache.m_ComponentsTEMP.TryGetValue(typeof(T), out var value))
			{
				Character character = mainPlayerCharacter;
				value = (((object)character != null) ? character.GetComponentEnRoot<T>() : null);
				m_mainPlayerCharacterRootComponentCache.m_ComponentsTEMP.Add(typeof(T), value);
			}
			return value as T;
		}

		public T GetCachedMainNonPlayerComponent<T>() where T : class
		{
			if (!m_mainNonPlayerCharacterComponentCache.m_ComponentsTEMP.TryGetValue(typeof(T), out var value))
			{
				Character character = mainNonPlayerCharacter;
				value = (((object)character != null) ? character.GetComponent<T>() : null);
				m_mainNonPlayerCharacterComponentCache.m_ComponentsTEMP.Add(typeof(T), value);
			}
			return value as T;
		}

		public T GetCachedMainNonPlayerComponentInCharacter<T>() where T : class
		{
			if (!m_mainNonPlayerCharacterRootComponentCache.m_ComponentsTEMP.TryGetValue(typeof(T), out var value))
			{
				Character character = mainNonPlayerCharacter;
				value = (((object)character != null) ? character.GetComponentEnRoot<T>() : null);
				m_mainNonPlayerCharacterRootComponentCache.m_ComponentsTEMP.Add(typeof(T), value);
			}
			return value as T;
		}

		public IEnumerator DoStart()
		{
			if (m_running != null)
			{
				throw new InvalidOperationException();
			}
			m_running = this;
			yield return OnStart();
		}

		protected abstract IEnumerator OnStart();

		public abstract IEnumerator Introduce();

		public abstract void OnNonPlayerMaxEmotionValue(Emotion emotion);

		public abstract bool OnNonPlayerMaxEmotionValueBuffer(Emotion emotion);

		public abstract void OnPlayerMaxEmotionValue(Emotion emotion);

		public abstract bool OnPlayerMaxEmotionValueBuffer(Emotion emotion);

		public abstract void BeforeAnimationsUpdate();

		public abstract void AfterAnimationsUpdate();

		public abstract void BeforePhysicsUpdate();

		public abstract void AfterPhysicsUpdate();

		public abstract void BeforeAIUpdate();

		public abstract void AfterAIUpdate();

		public abstract IEnumerator Conclude();

		public IEnumerator End()
		{
			if (m_running == null)
			{
				throw new InvalidOperationException();
			}
			m_running = null;
			if (Singleton<GameplayObjectives>.IsInScene)
			{
				Singleton<GameplayObjectives>.instance.EndSession();
			}
			yield return OnEnd();
		}

		protected abstract IEnumerator OnEnd();
	}
}
