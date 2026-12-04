using System;
using System.Collections.Generic;
using UnityEngine;
using com.ootii.Actors.AnimationControllers;
using com.ootii.Geometry;
using com.ootii.Messages;

namespace com.ootii.Actors.LifeCores
{
	public class InteractableCore : MonoBehaviour, IInteractableCore, ILifeCore
	{
		private static string[] MATERIAL_COLORS = new string[4] { "_Color", "_MainColor", "_BorderColor", "_OutlineColor" };

		public bool _IsEnabled = true;

		public string _Motion = "BasicInteraction";

		public int _Form;

		public bool _ForcePosition = true;

		public bool _ForceRotation = true;

		public Transform _TargetLocation;

		public float _TargetDistance = 2f;

		public bool _UseRaycast = true;

		public Collider _RaycastCollider;

		public Collider _TriggerCollider;

		public Renderer _HighlightRenderer;

		public Material _HighlightMaterial;

		public Color _HighlightColor = Color.white;

		protected bool mHasFocus;

		public MessageEvent ActivatedEvent;

		protected Material mMaterialInstance;

		protected MotionController mActivator;

		protected BasicInteraction mMotion;

		protected List<Collider> mTriggeredList;

		public bool IsEnabled
		{
			get
			{
				return _IsEnabled;
			}
			set
			{
				_IsEnabled = value;
			}
		}

		public string Motion
		{
			get
			{
				return _Motion;
			}
			set
			{
				_Motion = value;
			}
		}

		public int Form
		{
			get
			{
				return _Form;
			}
			set
			{
				_Form = value;
			}
		}

		public bool ForcePosition
		{
			get
			{
				return _ForcePosition;
			}
			set
			{
				_ForcePosition = value;
			}
		}

		public bool ForceRotation
		{
			get
			{
				return _ForceRotation;
			}
			set
			{
				_ForceRotation = value;
			}
		}

		public Transform TargetLocation
		{
			get
			{
				return _TargetLocation;
			}
			set
			{
				_TargetLocation = value;
			}
		}

		public float TargetDistance
		{
			get
			{
				return _TargetDistance;
			}
			set
			{
				_TargetDistance = value;
			}
		}

		public bool UseRaycast
		{
			get
			{
				return _UseRaycast;
			}
			set
			{
				_UseRaycast = value;
			}
		}

		public Collider RaycastCollider
		{
			get
			{
				return _RaycastCollider;
			}
			set
			{
				_RaycastCollider = value;
			}
		}

		public Collider TriggerCollider
		{
			get
			{
				return _TriggerCollider;
			}
			set
			{
				_TriggerCollider = value;
			}
		}

		public Renderer HighlightRenderer
		{
			get
			{
				return _HighlightRenderer;
			}
			set
			{
				_HighlightRenderer = value;
			}
		}

		public Material HighlightMaterial
		{
			get
			{
				return _HighlightMaterial;
			}
			set
			{
				_HighlightMaterial = value;
			}
		}

		public Color HighlightColor
		{
			get
			{
				return _HighlightColor;
			}
			set
			{
				_HighlightColor = value;
			}
		}

		public bool HasFocus
		{
			get
			{
				return mHasFocus;
			}
			set
			{
				mHasFocus = value;
			}
		}

		protected virtual void Start()
		{
			if (_TriggerCollider != null)
			{
				mTriggeredList = new List<Collider>();
				ColliderProxy colliderProxy = _TriggerCollider.gameObject.GetComponent<ColliderProxy>();
				if (colliderProxy == null)
				{
					colliderProxy = _TriggerCollider.gameObject.AddComponent<ColliderProxy>();
				}
				colliderProxy.Target = base.gameObject;
			}
		}

		protected virtual void LateUpdate()
		{
			if (!mHasFocus && mMaterialInstance != null)
			{
				StopFocus();
			}
			mHasFocus = false;
		}

		public virtual bool TestActivator(Transform rActivator)
		{
			if (_TriggerCollider != null)
			{
				for (int num = mTriggeredList.Count - 1; num >= 0; num--)
				{
					if (mTriggeredList[num] == null)
					{
						mTriggeredList.RemoveAt(num);
					}
					else if ((object)mTriggeredList[num].transform == rActivator)
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}

		public virtual void StartFocus()
		{
			mHasFocus = true;
			if (mMaterialInstance == null)
			{
				AddMaterial(_HighlightRenderer, _HighlightMaterial);
			}
		}

		public virtual void StopFocus()
		{
			if (mMaterialInstance != null)
			{
				RemoveMaterial(_HighlightRenderer, mMaterialInstance);
			}
			mHasFocus = false;
			mMaterialInstance = null;
		}

		public virtual void OnActivated(BasicInteraction rMotion)
		{
			mMotion = rMotion;
			if (ActivatedEvent != null)
			{
				Message message = Message.Allocate();
				message.ID = EnumMessageID.MSG_INTERACTION_ACTIVATE;
				message.Data = base.gameObject;
				ActivatedEvent.Invoke(message);
				Message.Release(message);
			}
		}

		public virtual void OnActivatedCompleted()
		{
		}

		protected virtual void OnTriggerEnter(Collider rCollider)
		{
			if (!(rCollider == null) && !mTriggeredList.Contains(rCollider))
			{
				mTriggeredList.Add(rCollider);
			}
		}

		protected virtual void OnTriggerStay(Collider rCollider)
		{
		}

		protected virtual void OnTriggerExit(Collider rCollider)
		{
			if (mTriggeredList.Contains(rCollider))
			{
				mTriggeredList.Remove(rCollider);
			}
		}

		protected virtual void AddMaterial(Renderer rRenderer, Material rMaterial)
		{
			if (rRenderer == null || rMaterial == null || !(rRenderer != null))
			{
				return;
			}
			for (int i = 0; i < rRenderer.materials.Length; i++)
			{
				if (rRenderer.materials[i] == mMaterialInstance)
				{
					return;
				}
			}
			Material[] array = new Material[rRenderer.materials.Length + 1];
			Array.Copy(rRenderer.materials, array, rRenderer.materials.Length);
			array[rRenderer.materials.Length] = rMaterial;
			rRenderer.materials = array;
			mMaterialInstance = rRenderer.materials[rRenderer.materials.Length - 1];
			for (int j = 0; j < MATERIAL_COLORS.Length; j++)
			{
				if (mMaterialInstance.HasProperty(MATERIAL_COLORS[j]))
				{
					mMaterialInstance.SetColor(MATERIAL_COLORS[j], HighlightColor);
					break;
				}
			}
		}

		protected virtual void RemoveMaterial(Renderer rRenderer, Material rMaterialInstance)
		{
			if (rRenderer == null || rMaterialInstance == null || !(rRenderer != null))
			{
				return;
			}
			bool flag = false;
			for (int i = 0; i < rRenderer.materials.Length; i++)
			{
				if (rRenderer.materials[i] == mMaterialInstance)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return;
			}
			int num = 0;
			Material[] array = new Material[rRenderer.materials.Length - 1];
			for (int j = 0; j < rRenderer.materials.Length; j++)
			{
				if (rRenderer.materials[j] != rMaterialInstance)
				{
					array[num] = rRenderer.materials[j];
					num++;
				}
			}
			rRenderer.materials = array;
			mMaterialInstance = null;
		}

		GameObject ILifeCore.gameObject => base.gameObject;
	}
}
