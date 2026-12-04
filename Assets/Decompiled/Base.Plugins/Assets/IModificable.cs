using UnityEngine;

namespace Assets
{
	public interface IModificable
	{
		bool TryLoadModificador(object mod);

		bool TryRemoverModificador(object mod);

		bool Contiene(object mod);
	}
	public interface IModificable<T_Mod, T_Val> : IModificable where T_Mod : IValuable<T_Val> where T_Val : struct, IValorModificable<T_Val>
	{
		bool TryAddModificador(T_Mod mod);

		T_Mod AddModificador(string id);

		T_Mod AddModificador(int id);

		T_Mod ObtenerModificadorNotNull(string id);

		T_Mod ObtenerModificadorNotNull(Object ObjID);

		void LoadModificador(ref T_Mod mod, Object ObjID);

		void RemoverModificador(string id);

		void RemoverModificador(Object ObjID);

		bool TryRemoverModificador(T_Mod mod);

		bool TryRemoverModificadorAndSetNull(ref T_Mod mod);

		void ModificarValor(ref T_Val valor);

		bool Contiene(T_Mod mod);

		T_Val? TryObtenerMaximoValor();

		T_Val? TryObtenerMinimoValor();

		T_Val? TryObtenerMaximoValorAbsoluto();

		T_Val? TryObtenerModificador();

		T_Val? TryObtenerPromedio();

		void MaximoValorIncluyendo(ref T_Val valor);

		void PromediarConValor(ref T_Val valor);

		void MinimoValorIncluyendo(ref T_Val valor);

		void MaximoValorAbsolutoIncluyendo(ref T_Val valor);
	}
}
