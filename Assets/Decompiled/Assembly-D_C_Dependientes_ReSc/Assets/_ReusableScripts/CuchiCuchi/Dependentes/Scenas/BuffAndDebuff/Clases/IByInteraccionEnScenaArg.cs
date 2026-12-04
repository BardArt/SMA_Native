using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public interface IByInteraccionEnScenaArg : IDisplayableArgumentoDeEfecto
	{
		IIdentifiableBuff buffOnCopy { get; }

		bool buffIsOutOfContext { get; }

		bool byInteraccionEnScenaBuffIsValid { get; }

		bool TrySetyInteraccionEnScenaBuffValue(IIdentifiableBuff interaccionEnScenaBuff);
	}
}
