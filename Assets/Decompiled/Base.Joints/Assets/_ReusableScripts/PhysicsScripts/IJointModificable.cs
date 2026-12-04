namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IJointModificable<T_Modder, T_Val> : IModificable<T_Modder, T_Val>, IModificable where T_Modder : IValuable<T_Val> where T_Val : struct, IValorModificable<T_Val>
	{
	}
}
