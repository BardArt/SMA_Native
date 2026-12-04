using UnityEngine;
using com.ootii.Actors.Attributes;
using com.ootii.Messages;

namespace com.ootii.Actors.LifeCores
{
	public interface IActorCore : ILifeCore, IActorStateSource, IDamageable
	{
		Transform Transform { get; }

		IAttributeSource AttributeSource { get; }

		bool IsAlive { get; set; }

		bool TestAffected(IMessage rMessage);

		void SendMessage(IMessage rMessage);
	}
}
