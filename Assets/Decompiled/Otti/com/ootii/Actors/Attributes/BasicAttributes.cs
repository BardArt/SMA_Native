using System;
using System.Collections.Generic;
using UnityEngine;
using com.ootii.Data.Serializers;
using com.ootii.Helpers;
using com.ootii.Messages;
using com.ootii.Utilities;

namespace com.ootii.Actors.Attributes
{
	public class BasicAttributes : MonoBehaviour, IAttributeSource
	{
		protected List<BasicAttribute> mItems = new List<BasicAttribute>();

		public MessageEvent AttributeValueChangedEvent;

		[NonSerialized]
		public BasicAttributeValueChangedDelegate OnAttributeValueChangedEvent;

		protected Dictionary<string, BasicAttribute> mItemCache = new Dictionary<string, BasicAttribute>(StringComparer.OrdinalIgnoreCase);

		[SerializeField]
		protected List<string> mItemDefinitions = new List<string>();

		public List<BasicAttribute> Items => mItems;

		public void Awake()
		{
			OnAfterDeserialize();
			if (mItemCache == null)
			{
				mItemCache = new Dictionary<string, BasicAttribute>(StringComparer.OrdinalIgnoreCase);
			}
			mItemCache.Clear();
			for (int i = 0; i < mItems.Count; i++)
			{
				mItems[i].Attributes = this;
				mItemCache.Add(mItems[i].ID, mItems[i]);
			}
		}

		public virtual bool AttributeExists(string rID)
		{
			return mItemCache.ContainsKey(rID);
		}

		public virtual bool AttributesExist(string rIDs, bool rRequireAll = true)
		{
			if (rIDs == null || rIDs.Length == 0)
			{
				return false;
			}
			for (int num = StringHelper.Split(rIDs, ',') - 1; num >= 0; num--)
			{
				StringHelper.SharedStrings[num] = StringHelper.SharedStrings[num].Trim();
				if (mItemCache.ContainsKey(StringHelper.SharedStrings[num]))
				{
					if (!rRequireAll)
					{
						return true;
					}
				}
				else if (rRequireAll)
				{
					return false;
				}
			}
			return true;
		}

		public virtual BasicAttribute AddAttribute(string rID, Type rType = null)
		{
			if (rID.Length == 0)
			{
				rID = "Attribute";
			}
			string text = rID;
			int num = 0;
			while (mItemCache.ContainsKey(text))
			{
				num++;
				text = rID + " (" + num + ")";
			}
			BasicAttribute basicAttribute = null;
			Type type = null;
			int num2 = EnumAttributeTypes.GetEnum(rType);
			if (num2 == 0)
			{
				type = typeof(BasicAttributeTag);
			}
			if (num2 == 1)
			{
				type = typeof(BasicAttributeString);
			}
			if (num2 == 2)
			{
				type = typeof(BasicAttributeFloat);
			}
			if (num2 == 3)
			{
				type = typeof(BasicAttributeInt);
			}
			if (num2 == 4)
			{
				type = typeof(BasicAttributeBool);
			}
			if (num2 == 5)
			{
				type = typeof(BasicAttributeVector2);
			}
			if (num2 == 6)
			{
				type = typeof(BasicAttributeVector3);
			}
			if (num2 == 7)
			{
				type = typeof(BasicAttributeVector4);
			}
			if (num2 == 8)
			{
				type = typeof(BasicAttributeQuaternion);
			}
			if (num2 == 9)
			{
				type = typeof(BasicAttributeTransform);
			}
			if (num2 == 10)
			{
				type = typeof(BasicAttributeGameObject);
			}
			if (type != null)
			{
				basicAttribute = Activator.CreateInstance(type) as BasicAttribute;
				basicAttribute.Attributes = this;
				basicAttribute._ID = text;
				mItems.Add(basicAttribute);
				mItemCache.Add(text, basicAttribute);
			}
			return basicAttribute;
		}

		public virtual BasicAttribute AddAttribute<T>(string rID, T rValue = default(T))
		{
			BasicAttribute basicAttribute = AddAttribute(rID, typeof(T));
			basicAttribute.SetValue(rValue);
			return basicAttribute;
		}

		public virtual void RenameAttribute(string rOldName, string rNewName)
		{
			if (mItemCache.ContainsKey(rOldName))
			{
				BasicAttribute basicAttribute = mItemCache[rOldName];
				basicAttribute._ID = rNewName;
				mItemCache.Remove(rOldName);
				mItemCache.Add(rNewName, basicAttribute);
			}
		}

		public virtual BasicAttribute GetAttribute(string rID)
		{
			if (!mItemCache.ContainsKey(rID))
			{
				return null;
			}
			return mItemCache[rID];
		}

		public virtual T GetAttribute<T>(string rID) where T : BasicAttribute
		{
			if (!mItemCache.ContainsKey(rID))
			{
				return null;
			}
			return mItemCache[rID] as T;
		}

		public virtual void RemoveAttribute(BasicAttribute rItem)
		{
			if (mItemCache.ContainsKey(rItem.ID))
			{
				rItem.Attributes = null;
				rItem.IsValid = false;
				mItems.Remove(rItem);
				mItemCache.Remove(rItem.ID);
			}
		}

		public virtual void RemoveAttribute(string rID)
		{
			if (mItemCache.ContainsKey(rID))
			{
				BasicAttribute basicAttribute = mItemCache[rID];
				basicAttribute.Attributes = null;
				basicAttribute.IsValid = false;
				mItems.Remove(basicAttribute);
				mItemCache.Remove(rID);
			}
		}

		public virtual Type GetAttributeType(string rID)
		{
			if (!mItemCache.ContainsKey(rID))
			{
				return null;
			}
			return mItemCache[rID].ValueType;
		}

		public virtual T GetAttributeValue<T>(string rID, T rDefault = default(T))
		{
			if (!mItemCache.ContainsKey(rID))
			{
				return rDefault;
			}
			return mItemCache[rID].GetValue<T>();
		}

		public virtual void SetAttributeValue<T>(string rID, T rValue)
		{
			if (!mItemCache.ContainsKey(rID))
			{
				AddAttribute(rID, typeof(T));
			}
			mItemCache[rID].SetValue(rValue);
		}

		public void OnBeforeSerialize()
		{
			JSONSerializer.RootObject = base.gameObject;
			for (int i = 0; i < mItems.Count; i++)
			{
				string text = JSONSerializer.Serialize(mItems[i], rIncludeProperties: false);
				if (mItemDefinitions.Count > i)
				{
					mItemDefinitions[i] = text;
				}
				else
				{
					mItemDefinitions.Add(text);
				}
			}
			for (int num = mItemDefinitions.Count - 1; num >= mItems.Count; num--)
			{
				mItemDefinitions.RemoveAt(num);
			}
			JSONSerializer.RootObject = null;
		}

		public void OnAfterDeserialize()
		{
			JSONSerializer.RootObject = base.gameObject;
			for (int i = 0; i < mItemDefinitions.Count; i++)
			{
				Type type = null;
				JSONNode jSONNode = JSONNode.Parse(mItemDefinitions[i]);
				if (jSONNode != null)
				{
					string value = jSONNode["__Type"].Value;
					if (value != null && value.Length > 0)
					{
						type = Type.GetType(value);
					}
				}
				if (type != null && mItems.Count > i && mItems[i].GetType() == type)
				{
					object rObject = mItems[i];
					JSONSerializer.DeserializeInto(mItemDefinitions[i], ref rObject);
				}
				else if (JSONSerializer.Deserialize(mItemDefinitions[i]) is BasicAttribute basicAttribute)
				{
					if (mItems.Count <= i)
					{
						mItems.Add(basicAttribute);
					}
					else
					{
						mItems[i] = basicAttribute;
					}
				}
			}
			for (int num = mItems.Count - 1; num > mItemDefinitions.Count - 1; num--)
			{
				mItems.RemoveAt(num);
			}
			JSONSerializer.RootObject = null;
		}
	}
}
