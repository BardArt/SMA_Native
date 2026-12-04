using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Controlladores
{
	public class ControlladorDeShapeDeAnusInternals : ControlladorDeShapeDeInternals
	{
		public const string AnusInternalShape1In = "AnusInternal.Shape1.In";

		public const string AnusInternalShape2In = "AnusInternal.Shape2.In";

		public const string AnusInternalShape3In = "AnusInternal.Shape3.In";

		public const string Hemo1 = "Hemo1";

		public const string Hemo2 = "Hemo2";

		public const string Hemo3 = "Hemo3";

		public const string Irregular1 = "Irregular1";

		public const string Irregular2 = "Irregular2";

		public const string Irregular3 = "Irregular3";

		public const string Irregular4 = "Irregular4";

		public const string Irregular5 = "Irregular5";

		public const string Irregular6 = "Irregular6";

		protected override void InstantiateShapeKeys(List<IShapeKey> resultado)
		{
			resultado.Add(new ShapeKey("AnusInternal.Shape1.In"));
			resultado.Add(new ShapeKey("AnusInternal.Shape2.In"));
			resultado.Add(new ShapeKey("AnusInternal.Shape3.In"));
			resultado.Add(new ShapeKey("Hemo1"));
			resultado.Add(new ShapeKey("Hemo2"));
			resultado.Add(new ShapeKey("Hemo3"));
			resultado.Add(new ShapeKey("Irregular1"));
			resultado.Add(new ShapeKey("Irregular2"));
			resultado.Add(new ShapeKey("Irregular3"));
			resultado.Add(new ShapeKey("Irregular4"));
			resultado.Add(new ShapeKey("Irregular5"));
			resultado.Add(new ShapeKey("Irregular6"));
		}

		protected override void ProducirGrupos()
		{
			base.ProducirGrupos();
			AgruparNormalizando("AnusInternal.Shape1.In", "AnusInternal.Shape2.In", "AnusInternal.Shape3.In");
			AgruparNormalizandoExagerado(1.25f, "Hemo1", "Hemo2", "Hemo3");
			AgruparNormalizandoExagerado(3f, "Irregular1", "Irregular2", "Irregular3", "Irregular4", "Irregular5", "Irregular6");
		}
	}
}
