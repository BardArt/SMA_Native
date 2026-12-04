using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts
{
	public abstract class ModificadorDeContactosUserBase<TData> : AplicableCustomMonobehaviour where TData : struct
	{
		[SerializeField]
		private List<Collider> m_Colliders;

		public IReadOnlyList<Collider> colliders => m_Colliders;

		public abstract TData data { get; }

		public abstract void UpdateData();

		protected abstract void Subcribe();

		protected abstract void UnSubcribe();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetManualStart();
			SetInicializable();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Subcribe();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				Subcribe();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (base.isStared)
			{
				UnSubcribe();
			}
		}

		public void InitializedIgnoring(IReadOnlyList<Collider> IgnoreColliders = null)
		{
			if (base.isInitiated)
			{
				throw new InvalidOperationException();
			}
			m_Colliders = new List<Collider>();
			GetComponentsInChildren(m_Colliders);
			m_Colliders = m_Colliders.Where((Collider col) => !col.isTrigger).ToList();
			if (IgnoreColliders != null && IgnoreColliders.Count > 0)
			{
				m_Colliders = m_Colliders.Except(IgnoreColliders).ToList();
			}
			Initialize();
			ManualStart();
		}

		public void InitializedIncluding(IEnumerable<Collider> including)
		{
			if (base.isInitiated)
			{
				throw new InvalidOperationException();
			}
			if (including == null)
			{
				throw new ArgumentNullException("including", "including null reference.");
			}
			m_Colliders = new List<Collider>(including);
			Initialize();
			ManualStart();
		}

		public void InitializedIncluding(Collider including)
		{
			if (base.isInitiated)
			{
				throw new InvalidOperationException();
			}
			if (including == null)
			{
				throw new ArgumentNullException("including", "including null reference.");
			}
			m_Colliders = new List<Collider> { including };
			Initialize();
			ManualStart();
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			if (!base.isInitiated)
			{
				InitializedIgnoring();
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Init",
				editorTimeVisible = false
			};
		}
	}
}
