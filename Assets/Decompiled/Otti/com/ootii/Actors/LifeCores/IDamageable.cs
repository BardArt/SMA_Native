using com.ootii.Actors.Combat;

namespace com.ootii.Actors.LifeCores
{
	public interface IDamageable
	{
		bool OnDamaged(DamageMessage rMessage);
	}
}
