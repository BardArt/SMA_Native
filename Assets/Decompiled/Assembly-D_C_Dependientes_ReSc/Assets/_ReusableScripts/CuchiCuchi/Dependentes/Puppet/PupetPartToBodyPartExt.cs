using System;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Skins;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	public static class PupetPartToBodyPartExt
	{
		public static ParteDelCuerpoHumano ParseAParteHumana(this PuppetParte parte)
		{
			switch (parte)
			{
			case PuppetParte.cadera:
				return ParteDelCuerpoHumano.caderas;
			case PuppetParte.spine1:
				return ParteDelCuerpoHumano.cintura;
			case PuppetParte.spine2:
				return ParteDelCuerpoHumano.pecho;
			case PuppetParte.head:
				return ParteDelCuerpoHumano.cabeza;
			case PuppetParte.brazoL:
				return ParteDelCuerpoHumano.brazos;
			case PuppetParte.brazoR:
				return ParteDelCuerpoHumano.brazos;
			case PuppetParte.anteBrazoL:
				return ParteDelCuerpoHumano.anteBrazos;
			case PuppetParte.anteBrazoR:
				return ParteDelCuerpoHumano.anteBrazos;
			case PuppetParte.manoL:
				return ParteDelCuerpoHumano.manos;
			case PuppetParte.manoR:
				return ParteDelCuerpoHumano.manos;
			case PuppetParte.piernaL:
				return ParteDelCuerpoHumano.piernas;
			case PuppetParte.piernaR:
				return ParteDelCuerpoHumano.piernas;
			case PuppetParte.canillaL:
				return ParteDelCuerpoHumano.canillas;
			case PuppetParte.canillaR:
				return ParteDelCuerpoHumano.canillas;
			case PuppetParte.pieL:
				return ParteDelCuerpoHumano.pies;
			case PuppetParte.pieR:
				return ParteDelCuerpoHumano.pies;
			case PuppetParte.neck:
				return ParteDelCuerpoHumano.cuello;
			case PuppetParte.hombroL:
			case PuppetParte.hombroR:
				return ParteDelCuerpoHumano.hombros;
			default:
				throw new ArgumentOutOfRangeException(parte.ToString());
			}
		}

		public static BodyPartEnum ParseABodyPart(this PuppetParte parte)
		{
			return parte switch
			{
				PuppetParte.cadera => BodyPartEnum.cintura, 
				PuppetParte.spine1 => BodyPartEnum.cintura, 
				PuppetParte.spine2 => BodyPartEnum.pecho, 
				PuppetParte.head => BodyPartEnum.cabeza, 
				PuppetParte.brazoL => BodyPartEnum.brazo_L, 
				PuppetParte.brazoR => BodyPartEnum.brazo_R, 
				PuppetParte.anteBrazoL => BodyPartEnum.anteBrazo_R, 
				PuppetParte.anteBrazoR => BodyPartEnum.anteBrazo_L, 
				PuppetParte.manoL => BodyPartEnum.mano_L, 
				PuppetParte.manoR => BodyPartEnum.mano_R, 
				PuppetParte.piernaL => BodyPartEnum.pierna_L, 
				PuppetParte.piernaR => BodyPartEnum.pierna_R, 
				PuppetParte.canillaL => BodyPartEnum.canilla_L, 
				PuppetParte.canillaR => BodyPartEnum.canilla_R, 
				PuppetParte.pieL => BodyPartEnum.pie_L, 
				PuppetParte.pieR => BodyPartEnum.pie_R, 
				PuppetParte.neck => BodyPartEnum.cuello, 
				PuppetParte.hombroL => BodyPartEnum.hombro_L, 
				PuppetParte.hombroR => BodyPartEnum.hombro_R, 
				_ => throw new ArgumentOutOfRangeException(parte.ToString()), 
			};
		}
	}
}
