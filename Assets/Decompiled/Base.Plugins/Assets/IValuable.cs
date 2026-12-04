namespace Assets
{
	public interface IValuable<T_Val> where T_Val : struct
	{
		int id { get; }

		T_Val valor { get; set; }

		void EditorOverrideKey(int overridingKey);
	}
}
