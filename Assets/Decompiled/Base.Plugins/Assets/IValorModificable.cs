namespace Assets
{
	public interface IValorModificable<T_Val>
	{
		void Modificar(ref T_Val other);

		void Adicionar(ref T_Val other);

		void DividorPor(ref T_Val dividendo);

		void DividorPor(float dividendo);

		void Max(ref T_Val other);

		void Min(ref T_Val other);

		void MaxAbs(ref T_Val other);
	}
}
