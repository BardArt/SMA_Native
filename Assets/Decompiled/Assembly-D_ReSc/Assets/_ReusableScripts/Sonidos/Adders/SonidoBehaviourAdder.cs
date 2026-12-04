namespace Assets._ReusableScripts.Sonidos.Adders
{
	public abstract class SonidoBehaviourAdder<TProductor> : BehaviourAdder where TProductor : SonidoProductor
	{
		public TexturaDeObjetoSonoro textura;

		public FormaDeObjetoSonoro forma;

		public float volumenMod = 1f;

		public float pitchMod = 1f;

		protected void SetConfig(TProductor added)
		{
			added.textura = textura;
			added.forma = forma;
			added.volumenMod = volumenMod;
			added.pitchMod = pitchMod;
		}
	}
}
