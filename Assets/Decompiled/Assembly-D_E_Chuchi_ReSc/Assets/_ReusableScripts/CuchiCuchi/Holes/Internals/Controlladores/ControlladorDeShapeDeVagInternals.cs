using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Internals.Controlladores
{
	public class ControlladorDeShapeDeVagInternals : ControlladorDeShapeDeInternals
	{
		public const string PlieguesHorizontales1 = "PlieguesHorizontales1";

		public const string PlieguesHorizontales2 = "PlieguesHorizontales2";

		public const string PlieguesVerticales1 = "PlieguesVerticales1";

		public const string PlieguesVerticales2 = "PlieguesVerticales2";

		public const string CervixSize_P = "CervixSize_P";

		public const string CervixSize_N = "CervixSize_N";

		public const string CervixProyeccion_P = "CervixProyeccion_P";

		public const string CervixProyeccion_N = "CervixProyeccion_N";

		public const string CervixCapsulePliegues1 = "CervixCapsulePliegues1";

		public const string CervixCapsulePliegues2 = "CervixCapsulePliegues2";

		public const string CervixCapsulePliegues3 = "CervixCapsulePliegues3";

		public const string CervixCapsulePliegues4 = "CervixCapsulePliegues4";

		public const string CervixCapsulePliegues5 = "CervixCapsulePliegues5";

		public const string CervixCapsuleVariacion1 = "CervixCapsuleVariacion1";

		public const string CervixCapsuleVariacion2 = "CervixCapsuleVariacion2";

		public const string CervixCapsuleVariacion3 = "CervixCapsuleVariacion3";

		public const string CervixCapsuleApertura = "CervixCapsuleApertura";

		public const string CervixVariacion1 = "CervixVariacion1";

		public const string CervixVariacion2 = "CervixVariacion2";

		public const string CervixVariacion3 = "CervixVariacion3";

		public const string CervixVariacion4 = "CervixVariacion4";

		public const string CanalCama = "CanalCama";

		public const string BeforePenSurfDefCanal000 = "BeforePenSurfDefCanal000";

		public const string BeforePenSurfDefCanal001 = "BeforePenSurfDefCanal001";

		public const string BeforePenSurfDefCanal002 = "BeforePenSurfDefCanal002";

		public const string BeforePenSurfDefCanal003 = "BeforePenSurfDefCanal003";

		public const string BeforePenSurfDefCanal004 = "BeforePenSurfDefCanal004";

		public const string BeforePenSurfDefCanal005 = "BeforePenSurfDefCanal005";

		public const string BeforePenSurfDef2Canal000 = "BeforePenSurfDef2Canal000";

		public const string BeforePenSurfDef2Canal001 = "BeforePenSurfDef2Canal001";

		public const string BeforePenSurfDef2Canal002 = "BeforePenSurfDef2Canal002";

		public const string BeforePenSurfDef2Canal003 = "BeforePenSurfDef2Canal003";

		public const string BeforePenSurfDef2Canal004 = "BeforePenSurfDef2Canal004";

		public const string BeforePenSurfDef2Canal005 = "BeforePenSurfDef2Canal005";

		public const string UterusSize_P = "UterusSize_P";

		public const string UterusSize_N = "UterusSize_N";

		public const string Rugae1 = "Rugae1";

		public const string Rugae2 = "Rugae2";

		public const string Swelling1 = "Swelling1";

		public const string Swelling2 = "Swelling2";

		public const string Swelling3 = "Swelling3";

		public const string Swelling4 = "Swelling4";

		public const string Swelling5 = "Swelling5";

		public const string Nabothian1 = "Nabothian1";

		public const string Nabothian2 = "Nabothian2";

		public const string Nabothian3 = "Nabothian3";

		public const string Nabothian4 = "Nabothian4";

		public const string Nabothian5 = "Nabothian5";

		public const string FornixSwelling1 = "FornixSwelling1";

		public const string FornixSwelling2 = "FornixSwelling2";

		public const string FornixSwelling3 = "FornixSwelling3";

		public const string FornixSwelling4 = "FornixSwelling4";

		protected override void InstantiateShapeKeys(List<IShapeKey> resultado)
		{
			resultado.Add(new ShapeKey("PlieguesHorizontales1"));
			resultado.Add(new ShapeKey("PlieguesHorizontales2"));
			resultado.Add(new ShapeKey("PlieguesVerticales1"));
			resultado.Add(new ShapeKey("PlieguesVerticales2"));
			resultado.Add(new ShapeKeyPolarizada("CervixSize_P", "CervixSize_N"));
			resultado.Add(new ShapeKeyPolarizada("CervixProyeccion_P", "CervixProyeccion_N"));
			resultado.Add(new ShapeKey("CervixCapsulePliegues1"));
			resultado.Add(new ShapeKey("CervixCapsulePliegues2"));
			resultado.Add(new ShapeKey("CervixCapsulePliegues3"));
			resultado.Add(new ShapeKey("CervixCapsulePliegues4"));
			resultado.Add(new ShapeKey("CervixCapsulePliegues5"));
			resultado.Add(new ShapeKey("CervixCapsuleVariacion1"));
			resultado.Add(new ShapeKey("CervixCapsuleVariacion2"));
			resultado.Add(new ShapeKey("CervixCapsuleVariacion3"));
			resultado.Add(new ShapeKey("CervixCapsuleApertura"));
			resultado.Add(new ShapeKey("CervixVariacion1"));
			resultado.Add(new ShapeKey("CervixVariacion2"));
			resultado.Add(new ShapeKey("CervixVariacion3"));
			resultado.Add(new ShapeKey("CervixVariacion4"));
			resultado.Add(new ShapeKey("CanalCama"));
			resultado.Add(new ShapeKey("BeforePenSurfDefCanal000"));
			resultado.Add(new ShapeKey("BeforePenSurfDefCanal001"));
			resultado.Add(new ShapeKey("BeforePenSurfDefCanal002"));
			resultado.Add(new ShapeKey("BeforePenSurfDefCanal003"));
			resultado.Add(new ShapeKey("BeforePenSurfDefCanal004"));
			resultado.Add(new ShapeKey("BeforePenSurfDefCanal005"));
			resultado.Add(new ShapeKey("BeforePenSurfDef2Canal000"));
			resultado.Add(new ShapeKey("BeforePenSurfDef2Canal001"));
			resultado.Add(new ShapeKey("BeforePenSurfDef2Canal002"));
			resultado.Add(new ShapeKey("BeforePenSurfDef2Canal003"));
			resultado.Add(new ShapeKey("BeforePenSurfDef2Canal004"));
			resultado.Add(new ShapeKey("BeforePenSurfDef2Canal005"));
			resultado.Add(new ShapeKeyPolarizada("UterusSize_P", "UterusSize_N"));
			resultado.Add(new ShapeKey("Rugae1"));
			resultado.Add(new ShapeKey("Rugae2"));
			resultado.Add(new ShapeKey("Swelling1", 0f, 75f));
			resultado.Add(new ShapeKey("Swelling2", 0f, 75f));
			resultado.Add(new ShapeKey("Swelling3", 0f, 75f));
			resultado.Add(new ShapeKey("Swelling4", 0f, 75f));
			resultado.Add(new ShapeKey("Swelling5", 0f, 75f));
			resultado.Add(new ShapeKey("Nabothian1"));
			resultado.Add(new ShapeKey("Nabothian2"));
			resultado.Add(new ShapeKey("Nabothian3"));
			resultado.Add(new ShapeKey("Nabothian4"));
			resultado.Add(new ShapeKey("Nabothian5"));
			resultado.Add(new ShapeKey("FornixSwelling1"));
			resultado.Add(new ShapeKey("FornixSwelling2"));
			resultado.Add(new ShapeKey("FornixSwelling3"));
			resultado.Add(new ShapeKey("FornixSwelling4"));
		}

		protected override void ProducirGrupos()
		{
			base.ProducirGrupos();
			string[] limites = new string[5] { "Swelling1", "Swelling2", "Swelling3", "Swelling4", "Swelling5" };
			string[] limites2 = new string[4] { "FornixSwelling1", "FornixSwelling2", "FornixSwelling3", "FornixSwelling4" };
			AgruparNormalizando(limites, "CanalCama");
			AgruparNormalizando(limites, "PlieguesHorizontales1", "PlieguesHorizontales2", "PlieguesVerticales1", "PlieguesVerticales2");
			AgruparNormalizando(limites2, "CervixCapsulePliegues1", "CervixCapsulePliegues2", "CervixCapsulePliegues3", "CervixCapsulePliegues4", "CervixCapsulePliegues5");
			AgruparNormalizando(limites2, "CervixCapsuleVariacion1", "CervixCapsuleVariacion2", "CervixCapsuleVariacion3");
			AgruparNormalizando("CervixVariacion1", "CervixVariacion2", "CervixVariacion3", "CervixVariacion4");
			AgruparNormalizando(limites, "BeforePenSurfDefCanal000", "BeforePenSurfDef2Canal000");
			AgruparNormalizando(limites, "BeforePenSurfDefCanal001", "BeforePenSurfDef2Canal001");
			AgruparNormalizando(limites, "BeforePenSurfDefCanal002", "BeforePenSurfDef2Canal002");
			AgruparNormalizando(limites, "BeforePenSurfDefCanal003", "BeforePenSurfDef2Canal003");
			AgruparNormalizando(limites, "BeforePenSurfDefCanal004", "BeforePenSurfDef2Canal004");
			AgruparNormalizando(limites, "BeforePenSurfDefCanal005", "BeforePenSurfDef2Canal005");
			AgruparNormalizandoExagerado(limites, 6f, "Rugae1", "Rugae2");
			AgruparNormalizandoExagerado(3f, "Swelling1", "Swelling2", "Swelling3", "Swelling4", "Swelling5");
			AgruparNormalizandoExagerado(3f, "Nabothian1", "Nabothian2", "Nabothian3", "Nabothian4", "Nabothian5");
			AgruparNormalizandoExagerado(6f, "FornixSwelling1", "FornixSwelling2", "FornixSwelling3", "FornixSwelling4");
		}
	}
}
