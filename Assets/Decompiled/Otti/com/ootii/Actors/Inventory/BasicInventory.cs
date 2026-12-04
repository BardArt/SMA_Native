using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using com.ootii.Actors.AnimationControllers;
using com.ootii.Actors.Combat;
using com.ootii.Actors.LifeCores;
using com.ootii.Geometry;
using com.ootii.Helpers;
using com.ootii.Input;
using com.ootii.Messages;

namespace com.ootii.Actors.Inventory
{
	public class BasicInventory : MonoBehaviour, IInventorySource
	{
		public static string[] Properties = new string[3] { "resourcepath", "instance", "quantity" };

		public static string[] UnityBones = null;

		public List<BasicInventoryItem> Items = new List<BasicInventoryItem>();

		public List<BasicInventorySlot> Slots = new List<BasicInventorySlot>();

		public List<BasicInventorySet> WeaponSets = new List<BasicInventorySet>();

		public bool _IsEnabled = true;

		public GameObject _InputSourceOwner;

		[NonSerialized]
		public IInputSource _InputSource;

		public bool _AutoFindInputSource = true;

		public bool _UseNumberKeys = true;

		public string _ToggleWeaponSetAlias = "Inventory Toggle";

		public string _ShiftWeaponSetAlias = "Inventory Shift";

		public bool _AllowMotionSelfActivation;

		public int _ActiveWeaponSet;

		public bool _EquipOnStart;

		protected bool mIsEquippingItem;

		public MessageEvent ItemEquippedEvent;

		public MessageEvent ItemStoredEvent;

		public MessageEvent WeaponSetEquippedEvent;

		public MessageEvent WeaponSetStoredEvent;

		protected MotionController mMotionController;

		protected IActorCore mActorCore;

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

		public GameObject InputSourceOwner
		{
			get
			{
				return _InputSourceOwner;
			}
			set
			{
				_InputSourceOwner = value;
			}
		}

		public IInputSource InputSource
		{
			get
			{
				return _InputSource;
			}
			set
			{
				_InputSource = value;
			}
		}

		public bool AutoFindInputSource
		{
			get
			{
				return _AutoFindInputSource;
			}
			set
			{
				_AutoFindInputSource = value;
			}
		}

		public bool UseNumberKeys
		{
			get
			{
				return _UseNumberKeys;
			}
			set
			{
				_UseNumberKeys = value;
			}
		}

		public string ToggleWeaponSetAlias
		{
			get
			{
				return _ToggleWeaponSetAlias;
			}
			set
			{
				_ToggleWeaponSetAlias = value;
			}
		}

		public string ShiftWeaponSetAlias
		{
			get
			{
				return _ShiftWeaponSetAlias;
			}
			set
			{
				_ShiftWeaponSetAlias = value;
			}
		}

		public virtual bool AllowMotionSelfActivation
		{
			get
			{
				return _AllowMotionSelfActivation;
			}
			set
			{
				_AllowMotionSelfActivation = value;
			}
		}

		public virtual int ActiveWeaponSet
		{
			get
			{
				return _ActiveWeaponSet;
			}
			set
			{
				_ActiveWeaponSet = value;
			}
		}

		public bool EquipOnStart
		{
			get
			{
				return _EquipOnStart;
			}
			set
			{
				_EquipOnStart = value;
			}
		}

		public bool IsEquippingItem => mIsEquippingItem;

		public virtual bool IsEquipStoreAllowed
		{
			get
			{
				if (mMotionController != null)
				{
					MotionControllerMotion activeMotion = mMotionController.ActiveMotion;
					if (activeMotion == null)
					{
						return true;
					}
					if (activeMotion.Category == 1)
					{
						return true;
					}
					if (activeMotion.Category == 2)
					{
						return true;
					}
					if (activeMotion.Category == 3)
					{
						return true;
					}
					if (activeMotion is IWalkRunMotion)
					{
						return true;
					}
					return false;
				}
				return true;
			}
		}

		protected virtual void Awake()
		{
			if (UnityBones == null)
			{
				UnityBones = Enum.GetNames(typeof(HumanBodyBones));
				for (int i = 0; i < UnityBones.Length; i++)
				{
					UnityBones[i] = StringHelper.CleanString(UnityBones[i]);
				}
			}
			if (_InputSourceOwner != null)
			{
				_InputSource = InterfaceHelper.GetComponent<IInputSource>(_InputSourceOwner);
			}
			if (_AutoFindInputSource && _InputSource == null)
			{
				_InputSource = InterfaceHelper.GetComponent<IInputSource>(base.gameObject);
				if (_InputSource != null)
				{
					_InputSourceOwner = base.gameObject;
				}
			}
			if (_AutoFindInputSource && _InputSource == null)
			{
				IInputSource[] components = InterfaceHelper.GetComponents<IInputSource>();
				for (int j = 0; j < components.Length; j++)
				{
					GameObject gameObject = ((MonoBehaviour)components[j]).gameObject;
					if (gameObject.activeSelf && components[j].IsEnabled)
					{
						_InputSource = components[j];
						_InputSourceOwner = gameObject;
					}
				}
			}
			mMotionController = base.gameObject.GetComponent<MotionController>();
			mActorCore = base.gameObject.GetComponent<IActorCore>();
		}

		protected virtual void Start()
		{
			if (WeaponSets.Count == 0)
			{
				_ActiveWeaponSet = -1;
			}
			if (_ActiveWeaponSet >= WeaponSets.Count)
			{
				_ActiveWeaponSet = 0;
			}
			for (int i = 0; i < Items.Count; i++)
			{
				BasicInventoryItem basicInventoryItem = Items[i];
				if (basicInventoryItem.Instance != null)
				{
					basicInventoryItem.DestroyOnStore = false;
					basicInventoryItem.StoredParent = basicInventoryItem.Instance.transform.parent;
					basicInventoryItem.StoredPosition = basicInventoryItem.Instance.transform.localPosition;
					basicInventoryItem.StoredRotation = basicInventoryItem.Instance.transform.localRotation;
				}
			}
			if (_ActiveWeaponSet >= 0 && _EquipOnStart)
			{
				EquipWeaponSet(_ActiveWeaponSet);
			}
		}

		protected virtual void Update()
		{
			bool flag = WeaponSets != null && WeaponSets.Count > 0;
			if (flag)
			{
				flag = mMotionController.IsGrounded;
			}
			if (flag)
			{
				flag = IsEquipStoreAllowed;
			}
			if (_InputSource == null || !_InputSource.IsEnabled || mIsEquippingItem)
			{
				return;
			}
			if (flag && _UseNumberKeys)
			{
				for (int i = 0; i < Mathf.Min(WeaponSets.Count, 8); i++)
				{
					if (i < WeaponSets.Count && WeaponSets[i].IsEnabled && _InputSource.IsJustPressed((KeyCode)(49 + i)))
					{
						flag = false;
						_ActiveWeaponSet = i;
						StartCoroutine(SwapWeaponSet(i));
					}
				}
			}
			if (flag && _ToggleWeaponSetAlias.Length > 0 && _InputSource.GetValue(_ToggleWeaponSetAlias) != 0f)
			{
				flag = false;
				StartCoroutine(SwapWeaponSet(_ActiveWeaponSet));
			}
			if (!flag || _ShiftWeaponSetAlias.Length <= 0)
			{
				return;
			}
			float value = _InputSource.GetValue(_ShiftWeaponSetAlias);
			if (value == 0f)
			{
				return;
			}
			int num = _ActiveWeaponSet;
			for (int j = 0; j < 10; j++)
			{
				num += ((value < -0.1f) ? (-1) : ((value > 0.1f) ? 1 : 0));
				if (num < 0)
				{
					num = WeaponSets.Count - 1;
				}
				else if (num >= WeaponSets.Count)
				{
					num = 0;
				}
				if (WeaponSets[num].IsEnabled || num == _ActiveWeaponSet)
				{
					break;
				}
			}
			if (num != _ActiveWeaponSet)
			{
				flag = false;
				_ActiveWeaponSet = num;
				StartCoroutine(SwapWeaponSet(_ActiveWeaponSet));
			}
		}

		public virtual GameObject EquipItem(string rItemID, string rSlotID, string rResourcePath = "")
		{
			BasicInventoryItem inventoryItem = GetInventoryItem(rItemID);
			if (inventoryItem == null)
			{
				return null;
			}
			string text = rResourcePath;
			if (text.Length == 0)
			{
				text = inventoryItem.ResourcePath;
			}
			Quaternion quaternion = Quaternion.Euler(inventoryItem.LocalRotationEuler);
			if (quaternion == Quaternion.identity && inventoryItem.LocalRotation != Quaternion.identity)
			{
				quaternion = inventoryItem.LocalRotation;
				inventoryItem.LocalRotationEuler = inventoryItem.LocalRotation.eulerAngles;
			}
			if (inventoryItem.Instance == null)
			{
				GameObject gameObject = CreateAndMountItem(base.gameObject, text, inventoryItem.LocalPosition, quaternion, rSlotID);
				if (gameObject != null)
				{
					inventoryItem.Instance = gameObject;
				}
			}
			else
			{
				MountItem(base.gameObject, inventoryItem.Instance, inventoryItem.LocalPosition, quaternion, rSlotID);
			}
			if (inventoryItem.Instance != null)
			{
				inventoryItem.Instance.GetComponent<IItemCore>()?.OnEquipped();
				BasicInventorySlot inventorySlot = GetInventorySlot(rSlotID);
				if (inventorySlot != null)
				{
					inventorySlot.ItemID = rItemID;
				}
				InventoryMessage inventoryMessage = InventoryMessage.Allocate();
				inventoryMessage.ID = EnumMessageID.MSG_INVENTORY_ITEM_EQUIPPED;
				inventoryMessage.InventorySource = this;
				inventoryMessage.ItemID = rItemID;
				inventoryMessage.SlotID = rSlotID;
				inventoryMessage.Form = inventoryItem?.EquipStyle ?? 0;
				inventoryMessage.WeaponSetID = null;
				if (ItemEquippedEvent != null)
				{
					ItemEquippedEvent.Invoke(inventoryMessage);
				}
				if (mActorCore != null)
				{
					mActorCore.SendMessage(inventoryMessage);
				}
				InventoryMessage.Release(inventoryMessage);
			}
			return inventoryItem.Instance;
		}

		public virtual void StoreItem(string rSlotID)
		{
			int num = -1;
			for (int i = 0; i < Slots.Count; i++)
			{
				if (Slots[i].ID == rSlotID)
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				return;
			}
			BasicInventorySlot basicInventorySlot = Slots[num];
			if (basicInventorySlot == null)
			{
				return;
			}
			BasicInventoryItem basicInventoryItem = null;
			for (int j = 0; j < Items.Count; j++)
			{
				if (Items[j].ID == basicInventorySlot.ItemID)
				{
					basicInventoryItem = Items[j];
					break;
				}
			}
			if (basicInventoryItem != null && basicInventoryItem.Instance != null)
			{
				basicInventoryItem.Instance.GetComponent<IItemCore>()?.OnStored();
				ICombatant component = base.gameObject.GetComponent<ICombatant>();
				if (component != null)
				{
					IWeaponCore component2 = basicInventoryItem.Instance.GetComponent<IWeaponCore>();
					if (component2 != null)
					{
						if (component.PrimaryWeapon == component2)
						{
							component.PrimaryWeapon = null;
						}
						if (component.SecondaryWeapon == component2)
						{
							component.SecondaryWeapon = null;
						}
					}
				}
				if (basicInventoryItem.StoredParent == null)
				{
					if (basicInventoryItem.DestroyOnStore)
					{
						UnityEngine.Object.Destroy(basicInventoryItem.Instance);
						basicInventoryItem.Instance = null;
					}
					else
					{
						basicInventoryItem.Instance.SetActive(value: false);
						basicInventoryItem.Instance.hideFlags = HideFlags.HideInHierarchy;
					}
				}
				else if (0 == 0)
				{
					basicInventoryItem.Instance.transform.parent = basicInventoryItem.StoredParent;
					basicInventoryItem.Instance.transform.localPosition = basicInventoryItem.StoredPosition;
					basicInventoryItem.Instance.transform.localRotation = basicInventoryItem.StoredRotation;
				}
				InventoryMessage inventoryMessage = InventoryMessage.Allocate();
				inventoryMessage.ID = EnumMessageID.MSG_INVENTORY_ITEM_STORED;
				inventoryMessage.InventorySource = this;
				inventoryMessage.ItemID = basicInventoryItem?.ID;
				inventoryMessage.SlotID = rSlotID;
				inventoryMessage.Form = basicInventoryItem?.StoreStyle ?? 0;
				inventoryMessage.WeaponSetID = null;
				if (ItemStoredEvent != null)
				{
					ItemStoredEvent.Invoke(inventoryMessage);
				}
				if (mActorCore != null)
				{
					mActorCore.SendMessage(inventoryMessage);
				}
				InventoryMessage.Release(inventoryMessage);
			}
			basicInventorySlot.ItemID = "";
		}

		public virtual string GetItemID(string rSlotID, bool rRequireIsEquipped = true)
		{
			for (int i = 0; i < Slots.Count; i++)
			{
				if (Slots[i].ID == rSlotID)
				{
					return Slots[i].ItemID;
				}
			}
			return "";
		}

		public virtual T GetItemPropertyValue<T>(string rItemID, string rPropertyID)
		{
			string strA = rPropertyID.Replace(" ", string.Empty);
			for (int i = 0; i < Items.Count; i++)
			{
				if (!(Items[i].ID == rItemID))
				{
					continue;
				}
				if (string.Compare(strA, Properties[0], ignoreCase: true) == 0)
				{
					if (typeof(T) == typeof(string))
					{
						return (T)(object)Items[i].ResourcePath;
					}
				}
				else if (string.Compare(strA, Properties[1], ignoreCase: true) == 0)
				{
					if (typeof(T) == typeof(GameObject))
					{
						GameObject instance = Items[i].Instance;
						if (instance != null)
						{
							return (T)(object)instance;
						}
					}
				}
				else if (string.Compare(strA, Properties[2], ignoreCase: true) == 0 && typeof(T) == typeof(int))
				{
					return (T)(object)Items[i].Quantity;
				}
				return default(T);
			}
			return default(T);
		}

		public virtual void SetItemPropertyValue<T>(string rItemID, string rPropertyID, T rValue)
		{
			string strA = rPropertyID.Replace(" ", string.Empty);
			for (int i = 0; i < Items.Count; i++)
			{
				if (!(Items[i].ID == rItemID))
				{
					continue;
				}
				if (string.Compare(strA, Properties[0], ignoreCase: true) == 0)
				{
					if (typeof(T) == typeof(string))
					{
						Items[i].ResourcePath = Convert.ToString(rValue);
					}
				}
				else if (string.Compare(strA, Properties[1], ignoreCase: true) == 0)
				{
					if (typeof(T) == typeof(GameObject))
					{
						Items[i].Instance = Convert.ChangeType(rValue, typeof(GameObject)) as GameObject;
					}
				}
				else if (string.Compare(strA, Properties[2], ignoreCase: true) == 0 && typeof(T) == typeof(int))
				{
					Items[i].Quantity = Convert.ToInt32(rValue);
				}
			}
		}

		public virtual BasicInventorySlot GetInventorySlot(string rSlotID)
		{
			for (int i = 0; i < Slots.Count; i++)
			{
				if (Slots[i].ID == rSlotID)
				{
					return Slots[i];
				}
			}
			return null;
		}

		public virtual BasicInventoryItem GetInventoryItem(string rItemID)
		{
			for (int i = 0; i < Items.Count; i++)
			{
				if (Items[i].ID == rItemID)
				{
					return Items[i];
				}
			}
			return null;
		}

		public virtual BasicInventorySet GetWeaponSet(string rSetID)
		{
			rSetID = StringHelper.CleanString(rSetID);
			for (int i = 0; i < WeaponSets.Count; i++)
			{
				if (StringHelper.CleanString(WeaponSets[i].ID) == rSetID)
				{
					return WeaponSets[i];
				}
			}
			return null;
		}

		public virtual bool IsWeaponSetEquipped(int rIndex = -1)
		{
			if (rIndex < 0)
			{
				rIndex = _ActiveWeaponSet;
			}
			if (rIndex < 0 || rIndex >= WeaponSets.Count)
			{
				return false;
			}
			BasicInventorySet basicInventorySet = WeaponSets[rIndex];
			for (int i = 0; i < basicInventorySet.Items.Count; i++)
			{
				for (int j = 0; j < Slots.Count; j++)
				{
					if (Slots[j].ID == basicInventorySet.Items[i].SlotID && Slots[j].ItemID != basicInventorySet.Items[i].ItemID)
					{
						return false;
					}
				}
			}
			return true;
		}

		public virtual void EquipWeaponSet(int rIndex = -1)
		{
			if (rIndex < 0)
			{
				rIndex = _ActiveWeaponSet;
			}
			StartCoroutine(Internal_EquipWeaponsSet(rIndex));
		}

		public virtual void StoreWeaponSet(int rIndex = -1)
		{
			if (rIndex < 0)
			{
				rIndex = _ActiveWeaponSet;
			}
			StartCoroutine(Internal_StoreWeaponsSet(rIndex));
		}

		public virtual void ToggleWeaponSet(int rIndex = -1)
		{
			if (rIndex < 0)
			{
				rIndex = _ActiveWeaponSet;
			}
			StartCoroutine(SwapWeaponSet(rIndex));
		}

		protected virtual IEnumerator SwapWeaponSet(int rIndex)
		{
			if (mIsEquippingItem || WeaponSets == null || WeaponSets.Count <= rIndex)
			{
				yield break;
			}
			mIsEquippingItem = true;
			bool lEquipItems = false;
			for (int i = 0; i < WeaponSets[rIndex].Items.Count; i++)
			{
				BasicInventorySlot lSlot = GetInventorySlot(WeaponSets[rIndex].Items[i].SlotID);
				if (lSlot != null)
				{
					if (lSlot.ItemID.Length == 0 && WeaponSets[rIndex].Items[i].ItemID.Length > 0)
					{
						lEquipItems = true;
					}
					else if (lSlot.ItemID != WeaponSets[rIndex].Items[i].ItemID)
					{
						lEquipItems = true;
						yield return StartCoroutine(Internal_StoreItem(lSlot.ID, rClearStates: true));
						lSlot.ItemID = "";
					}
				}
			}
			if (lEquipItems)
			{
				yield return StartCoroutine(Internal_EquipWeaponsSet(rIndex));
			}
			else
			{
				yield return StartCoroutine(Internal_StoreWeaponsSet(rIndex));
			}
			mIsEquippingItem = false;
			_ActiveWeaponSet = rIndex;
		}

		protected virtual IEnumerator Internal_StoreItem(string rSlotID, bool rClearStates)
		{
			bool lStanceSet = false;
			BasicInventorySlot lSlot = GetInventorySlot(rSlotID);
			if (lSlot == null)
			{
				yield break;
			}
			BasicInventoryItem lItem = GetInventoryItem(lSlot.ItemID);
			if (lItem != null)
			{
				if (lItem.StoreMotion.Length > 0)
				{
					MotionControllerMotion lMotion = mMotionController.GetMotion(lItem.StoreMotion);
					if (lMotion != null)
					{
						while (lMotion.MotionLayer._AnimatorTransitionID != 0)
						{
							yield return null;
						}
						if (lMotion is IEquipStoreMotion equipStoreMotion)
						{
							equipStoreMotion.OverrideItemID = lItem.ID;
							equipStoreMotion.OverrideSlotID = lSlot.ID;
						}
						lMotion.Form = lItem.StoreStyle;
						mMotionController.ActivateMotion(lMotion);
						while (lMotion.IsActive || lMotion.QueueActivation)
						{
							yield return null;
							if (!lStanceSet && rClearStates && lMotion.IsActive && lMotion.Age > 0.3f)
							{
								lStanceSet = true;
								mMotionController.Stance = 0;
								mMotionController.CurrentForm = mMotionController.DefaultForm;
							}
						}
					}
				}
				else
				{
					StoreItem(lSlot.ID);
				}
			}
			lSlot.ItemID = "";
		}

		protected virtual IEnumerator Internal_EquipWeaponsSet(int rIndex)
		{
			mIsEquippingItem = true;
			bool lStanceSet = false;
			for (int i = 0; i < WeaponSets[rIndex].Items.Count; i++)
			{
				BasicInventoryItem inventoryItem = GetInventoryItem(WeaponSets[rIndex].Items[i].ItemID);
				if (inventoryItem == null || inventoryItem.EquipMotion.Length != 0)
				{
					continue;
				}
				BasicInventorySlot inventorySlot = GetInventorySlot(WeaponSets[rIndex].Items[i].SlotID);
				if (inventorySlot == null)
				{
					continue;
				}
				if (WeaponSets[rIndex].Items[i].Instantiate)
				{
					if (EquipItem(inventoryItem.ID, inventorySlot.ID) != null)
					{
						inventorySlot.ItemID = inventoryItem.ID;
					}
				}
				else
				{
					inventorySlot.ItemID = inventoryItem.ID;
				}
			}
			for (int j = 0; j < WeaponSets[rIndex].Items.Count; j++)
			{
				BasicInventoryItem lItem = GetInventoryItem(WeaponSets[rIndex].Items[j].ItemID);
				if (lItem == null || lItem.EquipMotion.Length <= 0)
				{
					continue;
				}
				BasicInventorySlot lSlot = GetInventorySlot(WeaponSets[rIndex].Items[j].SlotID);
				if (lSlot == null || lSlot.ItemID.Length != 0)
				{
					continue;
				}
				MotionControllerMotion lMotion = mMotionController.GetMotion(lItem.EquipMotion);
				if (lMotion == null)
				{
					continue;
				}
				if (lMotion is IEquipStoreMotion equipStoreMotion)
				{
					equipStoreMotion.OverrideItemID = lItem.ID;
					equipStoreMotion.OverrideSlotID = lSlot.ID;
				}
				lMotion.Form = lItem.EquipStyle;
				mMotionController.ActivateMotion(lMotion);
				while (lMotion.IsActive || lMotion.QueueActivation)
				{
					yield return null;
					if (!lStanceSet && lMotion.IsActive && lMotion.Age > 0.3f)
					{
						lStanceSet = true;
						if (WeaponSets[rIndex].Stance > 0)
						{
							mMotionController.Stance = WeaponSets[rIndex].Stance;
						}
						if (WeaponSets[rIndex].DefaultForm > 0)
						{
							mMotionController.CurrentForm = WeaponSets[rIndex].DefaultForm;
						}
					}
				}
				lSlot.ItemID = lItem.ID;
			}
			if (!lStanceSet)
			{
				if (WeaponSets[rIndex].Stance > 0)
				{
					mMotionController.Stance = WeaponSets[rIndex].Stance;
				}
				if (WeaponSets[rIndex].DefaultForm > 0)
				{
					mMotionController.CurrentForm = WeaponSets[rIndex].DefaultForm;
				}
			}
			_ActiveWeaponSet = rIndex;
			InventoryMessage inventoryMessage = InventoryMessage.Allocate();
			inventoryMessage.ID = EnumMessageID.MSG_INVENTORY_WEAPON_SET_EQUIPPED;
			inventoryMessage.InventorySource = this;
			inventoryMessage.ItemID = null;
			inventoryMessage.SlotID = null;
			inventoryMessage.WeaponSetID = WeaponSets[_ActiveWeaponSet].ID;
			inventoryMessage.Form = WeaponSets[_ActiveWeaponSet].DefaultForm;
			if (WeaponSetEquippedEvent != null)
			{
				WeaponSetEquippedEvent.Invoke(inventoryMessage);
			}
			if (mActorCore != null)
			{
				mActorCore.SendMessage(inventoryMessage);
			}
			InventoryMessage.Release(inventoryMessage);
			mIsEquippingItem = false;
		}

		protected virtual IEnumerator Internal_StoreWeaponsSet(int rIndex)
		{
			mIsEquippingItem = true;
			bool lStanceSet = false;
			for (int i = 0; i < WeaponSets[rIndex].Items.Count; i++)
			{
				BasicInventorySlot lSlot = GetInventorySlot(WeaponSets[rIndex].Items[i].SlotID);
				if (lSlot == null || lSlot.ItemID.Length <= 0)
				{
					continue;
				}
				BasicInventoryItem lItem = GetInventoryItem(lSlot.ItemID);
				if (lItem == null || lItem.StoreMotion.Length <= 0)
				{
					continue;
				}
				MotionControllerMotion lMotion = mMotionController.GetMotion(lItem.StoreMotion);
				if (lMotion == null)
				{
					continue;
				}
				while (lMotion.MotionLayer._AnimatorTransitionID != 0)
				{
					yield return null;
				}
				if (lMotion is IEquipStoreMotion equipStoreMotion)
				{
					equipStoreMotion.OverrideItemID = lItem.ID;
					equipStoreMotion.OverrideSlotID = lSlot.ID;
				}
				lMotion.Form = lItem.StoreStyle;
				mMotionController.ActivateMotion(lMotion);
				while (lMotion.IsActive || lMotion.QueueActivation)
				{
					yield return null;
					if (!lStanceSet && lMotion.IsActive && lMotion.Age > 0.3f)
					{
						lStanceSet = true;
						if (WeaponSets[rIndex].Stance >= 0)
						{
							mMotionController.Stance = 0;
						}
						if (WeaponSets[rIndex].DefaultForm >= 0)
						{
							mMotionController.CurrentForm = mMotionController.DefaultForm;
						}
					}
				}
				lSlot.ItemID = "";
			}
			for (int j = 0; j < WeaponSets[rIndex].Items.Count; j++)
			{
				BasicInventorySlot inventorySlot = GetInventorySlot(WeaponSets[rIndex].Items[j].SlotID);
				if (inventorySlot != null && inventorySlot.ItemID.Length > 0)
				{
					StoreItem(inventorySlot.ID);
				}
			}
			if (!lStanceSet)
			{
				if (WeaponSets[rIndex].Stance >= 0)
				{
					mMotionController.Stance = 0;
				}
				if (WeaponSets[rIndex].DefaultForm >= 0)
				{
					mMotionController.CurrentForm = mMotionController.DefaultForm;
				}
			}
			InventoryMessage inventoryMessage = InventoryMessage.Allocate();
			inventoryMessage.ID = EnumMessageID.MSG_INVENTORY_WEAPON_SET_STORED;
			inventoryMessage.InventorySource = this;
			inventoryMessage.ItemID = null;
			inventoryMessage.SlotID = null;
			inventoryMessage.WeaponSetID = WeaponSets[rIndex].ID;
			inventoryMessage.Form = WeaponSets[rIndex].DefaultForm;
			if (WeaponSetStoredEvent != null)
			{
				WeaponSetStoredEvent.Invoke(inventoryMessage);
			}
			if (mActorCore != null)
			{
				mActorCore.SendMessage(inventoryMessage);
			}
			InventoryMessage.Release(inventoryMessage);
			mIsEquippingItem = false;
		}

		protected virtual GameObject CreateAndMountItem(GameObject rParent, string rResourcePath, Vector3 rLocalPosition, Quaternion rLocalRotation, string rParentMountPoint = "Left Hand", string rItemMountPoint = "Handle")
		{
			GameObject gameObject = null;
			if (rResourcePath.Length > 0)
			{
				if (gameObject == null)
				{
					if (rParent.GetComponentInChildren<Animator>() != null)
					{
						UnityEngine.Object obj = Resources.Load(rResourcePath);
						if (obj != null)
						{
							gameObject = UnityEngine.Object.Instantiate(obj) as GameObject;
							MountItem(rParent, gameObject, rLocalPosition, rLocalRotation, rParentMountPoint);
						}
						else
						{
							Debug.LogWarning("Resource not found. Resource Path: " + rResourcePath);
						}
					}
				}
				else
				{
					ICombatant component = base.gameObject.GetComponent<ICombatant>();
					if (component != null)
					{
						IWeaponCore component2 = gameObject.GetComponent<IWeaponCore>();
						if (component2 != null)
						{
							switch (StringHelper.CleanString(rParentMountPoint))
							{
							case "righthand":
								component.PrimaryWeapon = component2;
								break;
							case "lefthand":
							case "leftlowerarm":
								component.SecondaryWeapon = component2;
								break;
							}
						}
					}
				}
			}
			return gameObject;
		}

		protected virtual void MountItem(GameObject rParent, GameObject rItem, Vector3 rLocalPosition, Quaternion rLocalRotation, string rParentMountPoint, string rItemMountPoint = "Handle")
		{
			if (rParent == null || rItem == null)
			{
				return;
			}
			if (0 == 0)
			{
				Transform parent = FindTransform(rParent.transform, rParentMountPoint);
				rItem.transform.parent = parent;
				IItemCore component = rItem.GetComponent<IItemCore>();
				if (component != null)
				{
					component.Owner = base.gameObject;
					if (rLocalPosition.sqrMagnitude == 0f && rLocalRotation.IsIdentity())
					{
						rItem.transform.localPosition = component?.LocalPosition ?? Vector3.zero;
						rItem.transform.localRotation = component?.LocalRotation ?? Quaternion.identity;
					}
					else
					{
						rItem.transform.localPosition = rLocalPosition;
						rItem.transform.localRotation = rLocalRotation;
					}
				}
				else
				{
					rItem.transform.localPosition = rLocalPosition;
					rItem.transform.localRotation = rLocalRotation;
				}
			}
			if (!(rItem != null))
			{
				return;
			}
			rItem.SetActive(value: true);
			rItem.hideFlags = HideFlags.None;
			ICombatant component2 = base.gameObject.GetComponent<ICombatant>();
			if (component2 == null)
			{
				return;
			}
			IWeaponCore component3 = rItem.GetComponent<IWeaponCore>();
			if (component3 != null)
			{
				switch (StringHelper.CleanString(rParentMountPoint))
				{
				case "righthand":
					component2.PrimaryWeapon = component3;
					break;
				case "lefthand":
				case "leftlowerarm":
					component2.SecondaryWeapon = component3;
					break;
				}
			}
		}

		protected Transform FindTransform(Transform rParent, string rName)
		{
			Transform transform = null;
			if (transform == null)
			{
				Animator componentInChildren = rParent.GetComponentInChildren<Animator>();
				if (componentInChildren != null)
				{
					string text = StringHelper.CleanString(rName);
					for (int i = 0; i < UnityBones.Length; i++)
					{
						if (UnityBones[i] == text)
						{
							transform = componentInChildren.GetBoneTransform((HumanBodyBones)i);
							break;
						}
					}
				}
			}
			if (transform == null)
			{
				transform = rParent.transform.FindTransform(rName);
			}
			if (transform == null)
			{
				transform = rParent.transform;
			}
			return transform;
		}
	}
}
