using System;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Modificadores;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos.Modificadores
{
	public class ModificadorDePenetrationSoundSegunTipoDeHole : ModificadorDeRegistroDeSonido
	{
		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Circular8BoneChain componentInParent = GetComponentInParent<Circular8BoneChain>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("hole", "hole null reference.");
			}
			if (componentInParent is AnusHole)
			{
				pitchModificadorGeneral = 0.75f;
				volomenModificadorGeneral = 0.95f;
				return;
			}
			if (componentInParent is VagHole)
			{
				pitchModificadorGeneral = 1f;
				volomenModificadorGeneral = 1f;
				return;
			}
			throw new NotSupportedException();
		}

		protected override void OnRegistrandoPedido(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender)
		{
		}
	}
}
