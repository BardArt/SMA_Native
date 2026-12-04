using System;
using Assets._ReusableScripts;

namespace Assets
{
	public interface IControlladorDeBark
	{
		bool PuedeMostrarBark(int prioridad, ControllerPrioridadConfig priConfig, ref bool puedePonerEnCola);

		bool ClearBark();

		bool Bark(string dialogoVocalizable, bool vocalizar, string dialogoLocalizado, int prioridad, ControllerPrioridadConfig priConfig, float duracionModPorLetra = 1f, float duracionMod = 1f);

		bool DelayedBark<TData>(float delay, TData extradata, Action<TData, bool> callBack, string dialogoVocalizable, int prioridad, ControllerPrioridadConfig priConfig, bool vocalizar, string dialogoLocalizado, float duracionModPorLetra = 1f, float duracionMod = 1f);

		bool MuteClearing(float duracion);

		void FlagMinPrioridad(int MinPrioridad, float duracion);
	}
}
