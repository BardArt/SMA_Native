using System;
using UnityEngine;

namespace com.ootii.Actors.Inventory
{
	[Serializable]
	public class BasicInventoryItem
	{
		public string ID = "";

		public int Quantity = 1;

		public string _ItemType = "";

		public string ResourcePath = "";

		public string EquipMotion = "";

		public int EquipStyle;

		public string StoreMotion = "";

		public int StoreStyle;

		public bool DestroyOnStore;

		public GameObject Instance;

		public Vector3 LocalPosition = Vector3.zero;

		public Quaternion LocalRotation = Quaternion.identity;

		public Vector3 _LocalRotationEuler = Vector3.zero;

		[NonSerialized]
		public Transform StoredParent;

		[NonSerialized]
		public Vector3 StoredPosition = Vector3.zero;

		[NonSerialized]
		public Quaternion StoredRotation = Quaternion.identity;

		public string ItemType
		{
			get
			{
				return _ItemType;
			}
			set
			{
				_ItemType = value;
			}
		}

		public virtual Vector3 LocalRotationEuler
		{
			get
			{
				return _LocalRotationEuler;
			}
			set
			{
				_LocalRotationEuler = value;
				LocalRotation = Quaternion.Euler(_LocalRotationEuler);
			}
		}
	}
}
