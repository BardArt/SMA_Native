using System.Collections.Generic;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IState<TColision, TData, Titem> : IState<TColision, TData> where TColision : class, IClearable, new()
	{
		bool Contains(Titem item);

		TColision GetCollision(Titem item);
	}
	public interface IState<TColision, TData> where TColision : class, IClearable, new()
	{
		int count { get; }

		void LoadNuevos(IState<TColision, TData> last, List<TColision> result);

		void LoadRecurrentes(IState<TColision, TData> last, List<TColision> result);

		void LoadIdos(IState<TColision, TData> last, List<TColision> result);

		void Copy(IState<TColision, TData> other);

		bool Add(TColision collision);

		void RetornarAPool(SimplePoolDeClearables<TColision> pool);

		bool Contains(TData data);

		TColision GetFromData(TData data);

		void GetByEnColliders<T>(IList<T> result, bool buscarEnPadres = true, bool buscarEnRigids = false, IList<TColision> resultCollision = null);

		void Clear();
	}
}
