using Assets._ReusableScripts.CuchiCuchi.Controllers;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public interface IInteraccionesDeCharacterFemenino : IInteraccionesDeCharacter<InteraccionDeCharacterFemenino>, IInteraccionesDeCharacter, IComponentAwakeable
	{
		bool TryAddInteraction(int id, Interaccion interaccion, TipoDePose invalidas);
	}
}
