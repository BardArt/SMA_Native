using System;
using Assets._ReusableScripts.CuchiCuchi.Skins;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public static class PartesHumanasParaAiExt
	{
		public static PartesHumanasParaAi Parse(this BodyPartEnum parte)
		{
			return parte switch
			{
				BodyPartEnum.cabeza => PartesHumanasParaAi.cabeza, 
				BodyPartEnum.cuello => PartesHumanasParaAi.cuello, 
				BodyPartEnum.mandibula => PartesHumanasParaAi.mandibula, 
				BodyPartEnum.boca => PartesHumanasParaAi.labiosDeBoca, 
				BodyPartEnum.bocaInterno => PartesHumanasParaAi.boca, 
				BodyPartEnum.nariz => PartesHumanasParaAi.nariz, 
				BodyPartEnum.mejilla_L => PartesHumanasParaAi.mejilla_l, 
				BodyPartEnum.mejilla_R => PartesHumanasParaAi.mejilla_r, 
				BodyPartEnum.ojo_L => PartesHumanasParaAi.ojo_l, 
				BodyPartEnum.ojo_R => PartesHumanasParaAi.ojo_r, 
				BodyPartEnum.ojoInterno_L => PartesHumanasParaAi.ojo_l, 
				BodyPartEnum.ojoInterno_R => PartesHumanasParaAi.ojo_r, 
				BodyPartEnum.ceja_L => PartesHumanasParaAi.ojo_l, 
				BodyPartEnum.ceja_R => PartesHumanasParaAi.ojo_r, 
				BodyPartEnum.ciene_L => PartesHumanasParaAi.cabeza_l, 
				BodyPartEnum.ciene_R => PartesHumanasParaAi.cabeza_r, 
				BodyPartEnum.frente => PartesHumanasParaAi.cara, 
				BodyPartEnum.pecho => PartesHumanasParaAi.pecho, 
				BodyPartEnum.espalda => PartesHumanasParaAi.espalda_alta, 
				BodyPartEnum.hombro_L => PartesHumanasParaAi.hombro_l, 
				BodyPartEnum.hombro_R => PartesHumanasParaAi.hombro_r, 
				BodyPartEnum.axila_L => PartesHumanasParaAi.axila_l, 
				BodyPartEnum.axila_R => PartesHumanasParaAi.axila_r, 
				BodyPartEnum.brazo_L => PartesHumanasParaAi.brazo_l, 
				BodyPartEnum.brazo_R => PartesHumanasParaAi.brazo_r, 
				BodyPartEnum.anteBrazo_L => PartesHumanasParaAi.antebrazo_l, 
				BodyPartEnum.anteBrazo_R => PartesHumanasParaAi.antebrazo_r, 
				BodyPartEnum.mano_L => PartesHumanasParaAi.mano_l, 
				BodyPartEnum.mano_R => PartesHumanasParaAi.mano_r, 
				BodyPartEnum.seno_L => PartesHumanasParaAi.seno_l, 
				BodyPartEnum.seno_R => PartesHumanasParaAi.seno_r, 
				BodyPartEnum.pezon_L => PartesHumanasParaAi.pezon_l, 
				BodyPartEnum.pezon_R => PartesHumanasParaAi.pezon_r, 
				BodyPartEnum.abdomen => PartesHumanasParaAi.estomago, 
				BodyPartEnum.cintura => PartesHumanasParaAi.cintura, 
				BodyPartEnum.cadera_L => PartesHumanasParaAi.cintura_l, 
				BodyPartEnum.cadera_R => PartesHumanasParaAi.cintura_r, 
				BodyPartEnum.coxis => PartesHumanasParaAi.espalda_baja, 
				BodyPartEnum.vientre => PartesHumanasParaAi.vientre, 
				BodyPartEnum.nalga_L => PartesHumanasParaAi.gluteo_l, 
				BodyPartEnum.nalga_R => PartesHumanasParaAi.gluteo_r, 
				BodyPartEnum.vagina => PartesHumanasParaAi.vagina_cerca_clitoris, 
				BodyPartEnum.perineo => PartesHumanasParaAi.ano, 
				BodyPartEnum.anoHole => PartesHumanasParaAi.ano_hole, 
				BodyPartEnum.vagHole => PartesHumanasParaAi.vag_hole, 
				BodyPartEnum.hombligo => PartesHumanasParaAi.hombligo, 
				BodyPartEnum.pierna_L => PartesHumanasParaAi.pierna_externa_l, 
				BodyPartEnum.pierna_R => PartesHumanasParaAi.pierna_externa_r, 
				BodyPartEnum.rodilla_L => PartesHumanasParaAi.rodilla_l, 
				BodyPartEnum.rodilla_R => PartesHumanasParaAi.rodilla_r, 
				BodyPartEnum.canilla_L => PartesHumanasParaAi.canilla_l, 
				BodyPartEnum.canilla_R => PartesHumanasParaAi.canilla_r, 
				BodyPartEnum.pie_L => PartesHumanasParaAi.pie_l, 
				BodyPartEnum.pie_R => PartesHumanasParaAi.pie_r, 
				BodyPartEnum.lengua => PartesHumanasParaAi.lengua, 
				_ => throw new ArgumentOutOfRangeException(parte.ToString()), 
			};
		}

		[Obsolete]
		public static PartesHumanasParaAi Parse(this CharTouchEnum parte, EstimuloTactilData data)
		{
			switch (data.side)
			{
			case Side.L:
				return parte.ParseToL();
			case Side.R:
				return parte.ParseToR();
			case Side.none:
			case Side.F:
			case Side.B:
				return parte.Parse();
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		[Obsolete]
		public static PartesHumanasParaAi ParseToL(this CharTouchEnum parte)
		{
			return parte switch
			{
				CharTouchEnum.anus => PartesHumanasParaAi.ano, 
				CharTouchEnum.vag => PartesHumanasParaAi.vag_entrada, 
				CharTouchEnum.facial => PartesHumanasParaAi.cara_l, 
				CharTouchEnum.boob => PartesHumanasParaAi.seno_l, 
				CharTouchEnum.ass => PartesHumanasParaAi.gluteo_l, 
				CharTouchEnum.hand => PartesHumanasParaAi.mano_l, 
				CharTouchEnum.head => PartesHumanasParaAi.cabeza_l, 
				CharTouchEnum.chest => PartesHumanasParaAi.pecho_r, 
				CharTouchEnum.waist => PartesHumanasParaAi.cintura_l, 
				CharTouchEnum.hips => PartesHumanasParaAi.cadera_l, 
				CharTouchEnum.upperLegs => PartesHumanasParaAi.pierna_externa_l, 
				CharTouchEnum.others => PartesHumanasParaAi.extremidades_l, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		[Obsolete]
		public static PartesHumanasParaAi ParseToR(this CharTouchEnum parte)
		{
			return parte switch
			{
				CharTouchEnum.anus => PartesHumanasParaAi.ano, 
				CharTouchEnum.vag => PartesHumanasParaAi.vag_entrada, 
				CharTouchEnum.facial => PartesHumanasParaAi.cara_r, 
				CharTouchEnum.boob => PartesHumanasParaAi.seno_r, 
				CharTouchEnum.ass => PartesHumanasParaAi.gluteo_r, 
				CharTouchEnum.hand => PartesHumanasParaAi.mano_r, 
				CharTouchEnum.head => PartesHumanasParaAi.cabeza_r, 
				CharTouchEnum.chest => PartesHumanasParaAi.pecho_r, 
				CharTouchEnum.waist => PartesHumanasParaAi.cintura_r, 
				CharTouchEnum.hips => PartesHumanasParaAi.cadera_r, 
				CharTouchEnum.upperLegs => PartesHumanasParaAi.pierna_externa_r, 
				CharTouchEnum.others => PartesHumanasParaAi.extremidades_r, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		[Obsolete]
		public static PartesHumanasParaAi Parse(this CharTouchEnum parte)
		{
			return parte switch
			{
				CharTouchEnum.anus => PartesHumanasParaAi.ano, 
				CharTouchEnum.vag => PartesHumanasParaAi.vag_entrada, 
				CharTouchEnum.facial => PartesHumanasParaAi.cara, 
				CharTouchEnum.boob => PartesHumanasParaAi.senos, 
				CharTouchEnum.ass => PartesHumanasParaAi.gluteos, 
				CharTouchEnum.hand => PartesHumanasParaAi.manos, 
				CharTouchEnum.head => PartesHumanasParaAi.cabeza, 
				CharTouchEnum.chest => PartesHumanasParaAi.pecho, 
				CharTouchEnum.waist => PartesHumanasParaAi.cintura, 
				CharTouchEnum.hips => PartesHumanasParaAi.cadera, 
				CharTouchEnum.upperLegs => PartesHumanasParaAi.piernas, 
				CharTouchEnum.others => PartesHumanasParaAi.extremidades, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		public static PartesHumanasParaAi Parse(this FemalePenetracionTipo parte)
		{
			return parte switch
			{
				FemalePenetracionTipo.anus => PartesHumanasParaAi.ano_hole, 
				FemalePenetracionTipo.vag => PartesHumanasParaAi.vag_hole, 
				FemalePenetracionTipo.facial => PartesHumanasParaAi.boca, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		[Obsolete]
		public static PartesHumanasParaAi Parse(this EstimuloTipo estimulo)
		{
			switch (estimulo)
			{
			case EstimuloTipo.None:
			case EstimuloTipo.noDefinido:
				return PartesHumanasParaAi.cuerpo;
			case EstimuloTipo.cariciaManos:
				return PartesHumanasParaAi.manos;
			case EstimuloTipo.cariciaPiernas:
				return PartesHumanasParaAi.piernas;
			case EstimuloTipo.cariciaTorzo:
				return PartesHumanasParaAi.cuerpo;
			case EstimuloTipo.cariciaNoDefinido:
				return PartesHumanasParaAi.cuerpo;
			case EstimuloTipo.clutch:
				return PartesHumanasParaAi.cuerpo;
			case EstimuloTipo.penetracionNoDefinida:
				return PartesHumanasParaAi.cuerpo;
			case EstimuloTipo.penetracionVag:
				return PartesHumanasParaAi.vag_hole;
			case EstimuloTipo.penetracionAnus:
				return PartesHumanasParaAi.ano_hole;
			case EstimuloTipo.penetracionFacial:
				return PartesHumanasParaAi.boca;
			case EstimuloTipo.beso:
				return PartesHumanasParaAi.labiosDeBoca;
			case EstimuloTipo.golpeNoDefinido:
				return PartesHumanasParaAi.cuerpo;
			case EstimuloTipo.golpeManos:
				return PartesHumanasParaAi.cuerpo;
			case EstimuloTipo.golpePiernas:
				return PartesHumanasParaAi.cuerpo;
			case EstimuloTipo.golpeTorzo:
				return PartesHumanasParaAi.cuerpo;
			default:
				throw new ArgumentOutOfRangeException(estimulo.ToString());
			}
		}

		public static PartesHumanasParaAi Parse(this ZonaErogenaUbicacion parte)
		{
			return parte switch
			{
				ZonaErogenaUbicacion.cabeza => PartesHumanasParaAi.cabeza, 
				ZonaErogenaUbicacion.pecho => PartesHumanasParaAi.pecho, 
				ZonaErogenaUbicacion.cintura => PartesHumanasParaAi.cintura, 
				ZonaErogenaUbicacion.cadera => PartesHumanasParaAi.cadera, 
				ZonaErogenaUbicacion.entrepierna => PartesHumanasParaAi.entrepierna, 
				ZonaErogenaUbicacion.brazos => PartesHumanasParaAi.brazos, 
				ZonaErogenaUbicacion.piernas => PartesHumanasParaAi.piernas, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}
	}
}
