using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public interface IInteraccionesDeCharacter : IComponentAwakeable
	{
		IReadOnlyList<InteraccionDeCharacter> interaccionesBases { get; }

		IReadOnlyList<InteraccionDeCharacter> interaccionesPrimariasBases { get; }

		IReadOnlyList<InteraccionDeCharacter> interaccionesSegundariasBases { get; }

		ICharacter character { get; }

		event Action<InteraccionDeCharacter> comenzada;

		event Action<InteraccionDeCharacter> terminada;

		[Obsolete("", true)]
		InteraccionDeCharacter ObtenerEjecutandosePrimaria();

		void ObtenerEjecutandosePrimaria(IList<InteraccionDeCharacter> result);

		InteraccionDeCharacter ObtenerFirstEjecutandosePrimaria();

		Transform GetRootDeLayer(int layer);

		bool EstaEjecutandose(int id);

		bool TryAddInteraction(int id, Interaccion interaccion);

		bool TryRemoveInteraction(int id);

		bool TryObtenerSiEsValida(int id, out Interaccion interaccion);

		bool ContieneAndIsValido(int id);

		bool Contiene(int id);

		InteraccionDeCharacter ObtenerBase(int id);

		bool EsValidaParaCurrentAnimControllerBase(InteraccionDeCharacter interaccionPar);

		void GetEjecutandose(int layer, IList<InteraccionDeCharacter> ejecutandose);
	}
	public interface IInteraccionesDeCharacter<T_InteraccionPar> : IInteraccionesDeCharacter, IComponentAwakeable where T_InteraccionPar : InteraccionDeCharacter
	{
		IReadOnlyList<T_InteraccionPar> interacciones { get; }

		IReadOnlyList<T_InteraccionPar> interaccionesPrimarias { get; }

		IReadOnlyList<T_InteraccionPar> interaccionesSegundarias { get; }

		bool EsValidaParaCurrentAnimController(T_InteraccionPar interaccionPar);

		bool TryObtenerSiEsValida(int id, out T_InteraccionPar interaccionDeCharacter);

		T_InteraccionPar Obtener(int id);
	}
}
