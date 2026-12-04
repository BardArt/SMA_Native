namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Estimulos
{
	public abstract class SiendoMovidoEnBoneGuiablePorCharacter : SiendoMovidoEnBonesPorCharacter<BoneGuiable>
	{
		protected SiendoMovidoEnBoneGuiablePorCharacter(BoneGuiable estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado)
			: base(estimulado, PrioridadesDeObjetoEstimulado)
		{
		}

		protected override float CalculeVelocidadRelativaEmulada()
		{
			return base.estimulado.CalculeVelocidadRelativaEmulada();
		}
	}
}
