namespace TValleCustomClases
{
	public delegate object Instantiator();
	public delegate object Instantiator<TParam>(TParam param);
	public delegate object Instantiator<TParam1, TParam2>(TParam1 param1, TParam2 param2);
	public delegate object Instantiator<TParam1, TParam2, TParam3>(TParam1 param1, TParam2 param2, TParam3 param3);
}
