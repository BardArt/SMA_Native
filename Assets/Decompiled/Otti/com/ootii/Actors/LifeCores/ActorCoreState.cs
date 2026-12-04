using System;
using com.ootii.Data.Serializers;

namespace com.ootii.Actors.LifeCores
{
	[Serializable]
	public class ActorCoreState
	{
		public string _Name = "";

		public int _Value;

		public virtual string Name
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

		public int Value
		{
			get
			{
				return _Value;
			}
			set
			{
				_Value = value;
			}
		}

		public virtual string Serialize()
		{
			return JSONSerializer.Serialize(this, rIncludeProperties: false);
		}

		public virtual void Deserialize(string rDefinition)
		{
			object rObject = this;
			JSONSerializer.DeserializeInto(rDefinition, ref rObject);
		}
	}
}
