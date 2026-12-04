using System;
using System.Collections.Generic;
using RootMotion.FinalIK;

namespace Assets.Base.RootMotion.BeachGirl.Runtime
{
	public interface IFemaleFullBodyBipedIKs
	{
		[Obsolete("", true)]
		List<FullBodyBipedIK> fullBodyBipedIKs { get; }

		IReadOnlyList<FullBodyBipedIK> allFullBodyBipedIKs { get; }

		IReadOnlyList<FullBodyBipedIK> primarios { get; }

		IReadOnlyList<FullBodyBipedIK> segundarios { get; }

		FullBodyBipedIK user { get; }

		int cantidadDeIKs { get; }

		int cantidadDeLayers { get; }

		[Obsolete("", true)]
		FullBodyBipedIK ObtenerFullBodyBipedIKDePasada(int index);

		FullBodyBipedIK ObtenerCurrentFullBodyBipedIKDeLayer(int layer);

		FullBodyBipedIK ObtenerCurrentFullBodyBipedIKDeID(int id);

		IReadOnlyList<FullBodyBipedIK> ObtenerFullBodyBipedIKsDeLayer(int layer);

		int GetId(FullBodyBipedIK IK);

		int GetLayerDeIK(FullBodyBipedIK IK);

		int GetIndexInLayerDeIK(FullBodyBipedIK IK, out bool ultimoDeLayer);

		int CantidadDePasadasDeIK(FullBodyBipedIK IK);

		void SwitchPrimarios();

		void SwitchSegundarios();
	}
}
