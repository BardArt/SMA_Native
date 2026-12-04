using Assets.TValle.BeachGirl;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Semen
{
	public interface ISemenAcumulable
	{
		void Acumular(IPene from, TipoDeSemen tipo, int cantidad, float particleVolumeInMililiters, Vector3 velocity);

		void AcumularParticleToDestroy(GameObject go, Transform bone1, Transform bone2);

		float? GetParticleVolumenAproxMililiters(TipoDeSemen tipo);

		float MililitrosAcumulados(TipoDeSemen tipo, out float maxMililitros, out float weight);

		float MililitrosAcumuladosTotal(out float maxMililitros, out float weight);
	}
}
