namespace Assets._ReusableScripts.Tiempo
{
	internal interface IAddRemoveEventosInternal<T> where T : Evento
	{
		bool AddInternal(T evento, bool sortAfter);

		bool RemoverInternal(T evento);
	}
}
