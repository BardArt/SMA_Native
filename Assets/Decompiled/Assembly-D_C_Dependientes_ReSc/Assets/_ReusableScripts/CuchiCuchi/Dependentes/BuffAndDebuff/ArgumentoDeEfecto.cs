namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff
{
	public abstract class ArgumentoDeEfecto
	{
		public abstract string id { get; }
	}
	public abstract class ArgumentoDeEfecto<T> : ArgumentoDeEfecto where T : ArgumentoDeEfecto<T>
	{
		public static readonly string ID;

		public sealed override string id => ID;

		static ArgumentoDeEfecto()
		{
			ID = typeof(T).Name;
		}

		public ArgumentoDeEfecto()
		{
		}
	}
}
