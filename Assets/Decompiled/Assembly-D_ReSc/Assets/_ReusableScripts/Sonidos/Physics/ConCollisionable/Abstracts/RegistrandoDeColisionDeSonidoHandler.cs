using Assets._ReusableScripts.PhysicsScripts;

namespace Assets._ReusableScripts.Sonidos.Physics.ConCollisionable.Abstracts
{
	public delegate void RegistrandoDeColisionDeSonidoHandler(ColisionBasicaV2 colision, ref SonidoProductor other, ref SonidoMods mods, ref ReproductorDeSonidos.AbortarArg abortarArg, object sender);
}
