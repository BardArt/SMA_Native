using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public interface IRopaManager : IComponentStartable
	{
		bool isLoadingConjunto { get; }

		RopaCubre cubriendoFlags { get; }

		IConjuntoDeRopa conjuntoToLoad { get; set; }

		IConjuntoDeRopa loadedConjunto { get; }

		IReadOnlyList<PiezaDeRopaBase> piezasPuestas { get; }

		IReadOnlyDictionary<string, PiezaDeRopaBase> piezasPuestasPorId { get; }

		[Obsolete("Se unificaron los mapas", true)]
		RopaTipoDeSingleton ropaTipoDeSingleton { get; }

		event OnRopaManagerChangedHandler changed;

		event Action<IRopaManager> conjuntoLoaded;

		IEnumerator LoadConjunto(Action onEnd = null, bool showLoadingScreen = true);

		IEnumerator LoadConjuntoAsset(IConjuntoDeRopa conjuntoAsset, bool removerExistentes, Action onEnd = null, bool showLoadingScreen = true);

		RopaCubre CurrentPiezaCubreFlags(string PiezaID, bool ignorarOcultas);

		RopaCubre CurrentPiezaCubreFlags(string ignorandoPiezaID, RopaCubre mask, bool ignorarOcultas);

		RopaCubre PiezaCubreFlags(string piezaID, bool ignorarSiEstaOculta);

		[Obsolete("", true)]
		IRopaParaAvatar ObtenerMapa();

		IEnumerator UpdateMaterialAsync(string pendaID, string newMaterialID, int materialSlot, Color color, Action<bool> output);

		IEnumerator AddPiezaAsync<T_PiezaDeRopaAbstract>(Pieza piezaPrefab, Action<T_PiezaDeRopaAbstract> output, bool showLoadingScreen) where T_PiezaDeRopaAbstract : PiezaDeRopaBase;

		IEnumerator AddPiezaAsync<T_PiezaDeRopaAbstract>(string ropaId, IReadOnlyList<SlotDeMaterialDeRopa> materiales, Action<T_PiezaDeRopaAbstract> output, bool showLoadingScreen) where T_PiezaDeRopaAbstract : PiezaDeRopaBase;

		bool RemovePieza(string ropaId, bool destroy, UnityEngine.Object by);

		bool OcultarPieza(string ropaId, bool ocultar, UnityEngine.Object by);

		bool OcultarPiezasCubriendo(RopaCubre flags, bool ocultar, UnityEngine.Object by = null);

		int CantidadPiezasCubriendo(RopaCubre flags, bool ignorarOcultas, IList<string> IDsResultado = null);

		void ObtenerPiezasIDs(ICollection<string> resultado, bool ignorarOcultas);

		bool Usando(string PiezaID, bool ignorarOcultas);

		T GenerarConjuntoDePiezasConEstadoActual<T>() where T : IConjuntoDeRopaMutable, new();

		void RemoverTodo();

		void ToggleTodo(bool ocultar);
	}
}
