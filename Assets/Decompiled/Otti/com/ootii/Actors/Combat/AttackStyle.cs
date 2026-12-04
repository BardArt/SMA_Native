using System;
using UnityEngine;

namespace com.ootii.Actors.Combat
{
	[Serializable]
	public class AttackStyle : ICombatStyle
	{
		public string _Name = "";

		public string _ItemType = "";

		public int _Form = -1;

		public int _Parameter;

		public int _ParameterID;

		public int _Style;

		public string _InventorySlotID = "";

		public float _Delay;

		public bool _IsInterruptible = true;

		public int _Effects;

		public Vector3 _Forward = Vector3.forward;

		public float _HorizontalFOA = 120f;

		public float _VerticalFOA = 90f;

		public float _MinRange;

		public float _MaxRange;

		public float _DamageModifier = 1f;

		public int _NextAttackStyleIndex = -1;

		protected float mLastAttackTime;

		public string Name
		{
			get
			{
				return _Name;
			}
			set
			{
				_Name = value;
			}
		}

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

		public int Form
		{
			get
			{
				if (_Form > -1)
				{
					return _Form;
				}
				return _ParameterID;
			}
			set
			{
				_Form = value;
				_Style = value;
				_ParameterID = value;
			}
		}

		public int Parameter
		{
			get
			{
				return _Parameter;
			}
			set
			{
				_Parameter = value;
			}
		}

		public string InventorySlotID
		{
			get
			{
				return _InventorySlotID;
			}
			set
			{
				_InventorySlotID = value;
			}
		}

		public float Delay
		{
			get
			{
				return _Delay;
			}
			set
			{
				_Delay = value;
			}
		}

		public bool IsInterruptible
		{
			get
			{
				return _IsInterruptible;
			}
			set
			{
				_IsInterruptible = value;
			}
		}

		public int Effects
		{
			get
			{
				return _Effects;
			}
			set
			{
				_Effects = value;
			}
		}

		public Vector3 Forward
		{
			get
			{
				return _Forward;
			}
			set
			{
				_Forward = value;
			}
		}

		public float HorizontalFOA
		{
			get
			{
				return _HorizontalFOA;
			}
			set
			{
				_HorizontalFOA = value;
			}
		}

		public float VerticalFOA
		{
			get
			{
				return _VerticalFOA;
			}
			set
			{
				_VerticalFOA = value;
			}
		}

		public float MinRange
		{
			get
			{
				return _MinRange;
			}
			set
			{
				_MinRange = value;
			}
		}

		public float MaxRange
		{
			get
			{
				return _MaxRange;
			}
			set
			{
				_MaxRange = value;
			}
		}

		public float DamageModifier
		{
			get
			{
				return _DamageModifier;
			}
			set
			{
				_DamageModifier = value;
			}
		}

		public int NextAttackStyleIndex
		{
			get
			{
				return _NextAttackStyleIndex;
			}
			set
			{
				_NextAttackStyleIndex = value;
			}
		}

		public float LastAttackTime
		{
			get
			{
				return mLastAttackTime;
			}
			set
			{
				mLastAttackTime = value;
			}
		}

		public AttackStyle()
		{
		}

		public AttackStyle(AttackStyle rSource)
		{
			if (rSource != null)
			{
				_Name = rSource._Name;
				_ParameterID = rSource._ParameterID;
				_Style = rSource._Style;
				_IsInterruptible = rSource._IsInterruptible;
				_Forward = rSource._Forward;
				_HorizontalFOA = rSource._HorizontalFOA;
				_VerticalFOA = rSource._VerticalFOA;
				_MinRange = rSource._MinRange;
				_MaxRange = rSource._MaxRange;
				_DamageModifier = rSource._DamageModifier;
			}
		}
	}
}
