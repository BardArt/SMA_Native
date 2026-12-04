namespace Assets
{
	public interface ISingleOwnerValuable<T_Val> : IValuable<T_Val> where T_Val : struct
	{
		IModificable owner { get; }

		bool TryRemoverDeOwner(bool limpiarOwner);

		bool Removido();
	}
}
