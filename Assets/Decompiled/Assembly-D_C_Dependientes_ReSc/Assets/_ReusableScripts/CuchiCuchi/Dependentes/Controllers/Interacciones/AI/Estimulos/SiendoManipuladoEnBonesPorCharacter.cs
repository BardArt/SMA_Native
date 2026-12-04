using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Estimulos
{
	public sealed class SiendoManipuladoEnBonesPorCharacter : SiendoMovidoEnBoneGuiablePorCharacter
	{
		protected override IReadOnlyList<ManipulacionDeBoneData> enFrameData => base.estimulado.manipuladosEnFrame;

		public SiendoManipuladoEnBonesPorCharacter(BoneGuiable estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado)
			: base(estimulado, PrioridadesDeObjetoEstimulado)
		{
		}

		protected override TipoDeEstimulo ObtenerEstimulo(Character estimulante)
		{
			return TipoDeEstimulo.manipulandoBone;
		}

		protected override Transform ObtenerTransformEstimulante(Character estimulante)
		{
			return estimulante.trasnformParaManipular;
		}
	}
}
