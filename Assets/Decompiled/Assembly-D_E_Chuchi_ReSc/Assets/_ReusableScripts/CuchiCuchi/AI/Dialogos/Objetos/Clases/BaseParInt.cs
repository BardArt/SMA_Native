namespace Assets._ReusableScripts.CuchiCuchi.AI.Dialogos.Objetos.Clases
{
	public abstract class BaseParInt<T_flag> : BasePar
	{
		public T_flag flag;

		public abstract int GetInt();
	}
}
