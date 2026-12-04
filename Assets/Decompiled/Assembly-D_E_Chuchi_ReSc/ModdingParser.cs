using System;
using Assets;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime;
using SmaLanguage = Assets.TValle.Tools.Runtime.Language;
using Assets.TValle.Tools.Runtime.Characters.Atts;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

public static class ModdingParser
{
	public static TipoDeEstimulo GetTipoDeEstimuloSimple(this InterationReceivedType inter, out DireccionDeEstimulo direccion)
	{
		direccion = DireccionDeEstimulo.recibida;
		switch (inter)
		{
		case InterationReceivedType.None:
			return TipoDeEstimulo.None;
		case InterationReceivedType.lookAt:
		case InterationReceivedType.photoshoot:
			return TipoDeEstimulo.visual;
		case InterationReceivedType.putInFront:
			direccion = DireccionDeEstimulo.dada;
			return TipoDeEstimulo.visual;
		case InterationReceivedType.caress:
		case InterationReceivedType.kiss:
		case InterationReceivedType.slap:
		case InterationReceivedType.hump:
		case InterationReceivedType.poke:
		case InterationReceivedType.dryhump:
		case InterationReceivedType.lick:
		case InterationReceivedType.pouringOn:
		case InterationReceivedType.pouringIn:
		case InterationReceivedType.punch:
			return TipoDeEstimulo.tactil;
		case InterationReceivedType.penetration:
		case InterationReceivedType.fingering:
		case InterationReceivedType.propped:
			return TipoDeEstimulo.coital;
		case InterationReceivedType.expose:
			return TipoDeEstimulo.desvestidura;
		case InterationReceivedType.askToExpose:
			return TipoDeEstimulo.peticionDesvestidura;
		case InterationReceivedType.forcePose:
			return TipoDeEstimulo.ejecucionDePose;
		case InterationReceivedType.askToPose:
			return TipoDeEstimulo.peticionEjecucionDePose;
		case InterationReceivedType.manipulateBody:
			return TipoDeEstimulo.manipulandoBone;
		case InterationReceivedType.guideBody:
			return TipoDeEstimulo.guiandoBone;
		case InterationReceivedType.handJob:
			return TipoDeEstimulo.tactil;
		default:
			throw new ArgumentOutOfRangeException(inter.ToString());
		}
	}

	public static InterationReceivedType GetInterationReceivedType_Recibida(TipoDeEstimuloCoital coital)
	{
		return coital switch
		{
			TipoDeEstimuloCoital.None => InterationReceivedType.None, 
			TipoDeEstimuloCoital.conPene => InterationReceivedType.penetration, 
			TipoDeEstimuloCoital.conDedo => InterationReceivedType.fingering, 
			TipoDeEstimuloCoital.otros => InterationReceivedType.propped, 
			_ => throw new ArgumentOutOfRangeException(coital.ToString()), 
		};
	}

	public static InterationReceivedType GetInterationReceivedType_Recibida(TipoDeEstimuloVisual visual)
	{
		return visual switch
		{
			TipoDeEstimuloVisual.None => InterationReceivedType.None, 
			TipoDeEstimuloVisual.normal => InterationReceivedType.lookAt, 
			TipoDeEstimuloVisual.fotografiada => InterationReceivedType.photoshoot, 
			_ => throw new ArgumentOutOfRangeException(visual.ToString()), 
		};
	}

	public static InterationReceivedType GetInterationReceivedType_Recibida(TipoDeEstimuloTactil tactil)
	{
		return tactil switch
		{
			TipoDeEstimuloTactil.None => InterationReceivedType.None, 
			TipoDeEstimuloTactil.caricia => InterationReceivedType.caress, 
			TipoDeEstimuloTactil.golpe => InterationReceivedType.punch, 
			TipoDeEstimuloTactil.beso => InterationReceivedType.kiss, 
			TipoDeEstimuloTactil.lambida => InterationReceivedType.lick, 
			TipoDeEstimuloTactil.derramamientoSobre => InterationReceivedType.pouringOn, 
			TipoDeEstimuloTactil.derramamientoDentro => InterationReceivedType.pouringIn, 
			TipoDeEstimuloTactil.poking => InterationReceivedType.poke, 
			TipoDeEstimuloTactil.dryHump => InterationReceivedType.dryhump, 
			TipoDeEstimuloTactil.slapping => InterationReceivedType.slap, 
			TipoDeEstimuloTactil.humping => InterationReceivedType.hump, 
			_ => throw new ArgumentOutOfRangeException(tactil.ToString()), 
		};
	}

	public static InterationReceivedType GetInterationReceivedType_Recibida(this TipoDeEstimulo estimulo)
	{
		return estimulo switch
		{
			TipoDeEstimulo.None => InterationReceivedType.None, 
			TipoDeEstimulo.tactil => InterationReceivedType.caress, 
			TipoDeEstimulo.visual => InterationReceivedType.lookAt, 
			TipoDeEstimulo.coital => InterationReceivedType.penetration, 
			TipoDeEstimulo.desvestidura => InterationReceivedType.expose, 
			TipoDeEstimulo.peticionDesvestidura => InterationReceivedType.askToExpose, 
			TipoDeEstimulo.ejecucionDePose => InterationReceivedType.forcePose, 
			TipoDeEstimulo.peticionEjecucionDePose => InterationReceivedType.askToPose, 
			TipoDeEstimulo.guiandoBone => InterationReceivedType.guideBody, 
			TipoDeEstimulo.manipulandoBone => InterationReceivedType.manipulateBody, 
			_ => throw new ArgumentOutOfRangeException(estimulo.ToString()), 
		};
	}

	public static InterationReceivedType GetInterationReceivedType(TipoDeEstimuloVisual visual, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante)
	{
		return visual switch
		{
			TipoDeEstimuloVisual.None => InterationReceivedType.None, 
			TipoDeEstimuloVisual.normal => direccion switch
			{
				DireccionDeEstimulo.recibida => InterationReceivedType.lookAt, 
				DireccionDeEstimulo.dada => InterationReceivedType.putInFront, 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			}, 
			TipoDeEstimuloVisual.fotografiada => InterationReceivedType.photoshoot, 
			_ => throw new ArgumentOutOfRangeException(visual.ToString()), 
		};
	}

	public static InterationReceivedType GetInterationReceivedType(TipoDeEstimuloCoital coital, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante)
	{
		return coital switch
		{
			TipoDeEstimuloCoital.None => InterationReceivedType.None, 
			TipoDeEstimuloCoital.conPene => InterationReceivedType.penetration, 
			TipoDeEstimuloCoital.conDedo => InterationReceivedType.fingering, 
			TipoDeEstimuloCoital.otros => InterationReceivedType.propped, 
			_ => throw new ArgumentOutOfRangeException(coital.ToString()), 
		};
	}

	public static InterationReceivedType GetInterationReceivedType(TipoDeEstimuloTactil tactil, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante)
	{
		return tactil switch
		{
			TipoDeEstimuloTactil.None => InterationReceivedType.None, 
			TipoDeEstimuloTactil.caricia => direccion switch
			{
				DireccionDeEstimulo.recibida => InterationReceivedType.caress, 
				DireccionDeEstimulo.dada => InterationReceivedType.caress, 
				_ => throw new ArgumentOutOfRangeException(direccion.ToString()), 
			}, 
			TipoDeEstimuloTactil.golpe => InterationReceivedType.punch, 
			TipoDeEstimuloTactil.beso => InterationReceivedType.kiss, 
			TipoDeEstimuloTactil.lambida => InterationReceivedType.lick, 
			TipoDeEstimuloTactil.derramamientoSobre => InterationReceivedType.pouringOn, 
			TipoDeEstimuloTactil.derramamientoDentro => InterationReceivedType.pouringIn, 
			TipoDeEstimuloTactil.poking => InterationReceivedType.poke, 
			TipoDeEstimuloTactil.dryHump => InterationReceivedType.dryhump, 
			TipoDeEstimuloTactil.slapping => InterationReceivedType.slap, 
			TipoDeEstimuloTactil.humping => InterationReceivedType.hump, 
			_ => throw new ArgumentOutOfRangeException(tactil.ToString()), 
		};
	}

	public static InterationReceivedType GetInterationReceivedType_Recibida(this TipoDeEstimulo tipoDeEstimulo, int subtipo)
	{
		return tipoDeEstimulo switch
		{
			TipoDeEstimulo.None => throw new NotSupportedException(), 
			TipoDeEstimulo.tactil => GetInterationReceivedType_Recibida((TipoDeEstimuloTactil)subtipo), 
			TipoDeEstimulo.visual => GetInterationReceivedType_Recibida((TipoDeEstimuloVisual)subtipo), 
			TipoDeEstimulo.coital => GetInterationReceivedType_Recibida((TipoDeEstimuloCoital)subtipo), 
			_ => tipoDeEstimulo.GetInterationReceivedType_Recibida(), 
		};
	}

	public static InterationReceivedType GetInterationReceivedType(this TipoDeEstimulo tipoDeEstimulo, int subtipo, DireccionDeEstimulo direccion, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante)
	{
		return tipoDeEstimulo switch
		{
			TipoDeEstimulo.None => throw new NotSupportedException(), 
			TipoDeEstimulo.tactil => GetInterationReceivedType((TipoDeEstimuloTactil)subtipo, direccion, estimulada, estimulante), 
			TipoDeEstimulo.visual => GetInterationReceivedType((TipoDeEstimuloVisual)subtipo, direccion, estimulada, estimulante), 
			TipoDeEstimulo.coital => GetInterationReceivedType((TipoDeEstimuloCoital)subtipo, direccion, estimulada, estimulante), 
			_ => tipoDeEstimulo.GetInterationReceivedType_Recibida(), 
		};
	}

	public static ParteQuePuedeEstimular GetPartSimple(this TriggeringBodyPart parte)
	{
		switch (parte)
		{
		case TriggeringBodyPart.All:
			return (ParteQuePuedeEstimular)(-1);
		case TriggeringBodyPart.None:
			return ParteQuePuedeEstimular.None;
		case TriggeringBodyPart.notSpecified:
			return ParteQuePuedeEstimular.noEspecificada;
		case TriggeringBodyPart.eyes:
			return ParteQuePuedeEstimular.ojos;
		case TriggeringBodyPart.mouth:
			return ParteQuePuedeEstimular.boca;
		case TriggeringBodyPart.torso:
			return ParteQuePuedeEstimular.torzo;
		case TriggeringBodyPart.hand:
			return ParteQuePuedeEstimular.manos;
		case TriggeringBodyPart.finger:
			return ParteQuePuedeEstimular.dedo;
		case TriggeringBodyPart.leg:
			return ParteQuePuedeEstimular.piernas;
		case TriggeringBodyPart.tongue:
			return ParteQuePuedeEstimular.lengua;
		case TriggeringBodyPart.penis:
			return ParteQuePuedeEstimular.pene;
		case TriggeringBodyPart.toy:
		case TriggeringBodyPart.toyApplicator:
		case TriggeringBodyPart.tool:
			return ParteQuePuedeEstimular.propSexToy;
		case TriggeringBodyPart.semen:
		case TriggeringBodyPart.water:
		case TriggeringBodyPart.lubricant:
		case TriggeringBodyPart.orine:
			return ParteQuePuedeEstimular.semen;
		case TriggeringBodyPart.vagina:
			return ParteQuePuedeEstimular.propSexToy;
		case TriggeringBodyPart.anus:
			return ParteQuePuedeEstimular.noEspecificada;
		default:
			throw new ArgumentOutOfRangeException(parte.ToString());
		}
	}

	public static TriggeringBodyPart GetPartSimple(this ParteQuePuedeEstimular estimulanteParte)
	{
		return estimulanteParte switch
		{
			ParteQuePuedeEstimular.None => TriggeringBodyPart.None, 
			ParteQuePuedeEstimular.noEspecificada => TriggeringBodyPart.notSpecified, 
			ParteQuePuedeEstimular.piernas => TriggeringBodyPart.leg, 
			ParteQuePuedeEstimular.manos => TriggeringBodyPart.hand, 
			ParteQuePuedeEstimular.pene => TriggeringBodyPart.penis, 
			ParteQuePuedeEstimular.propSexToy => TriggeringBodyPart.tool, 
			ParteQuePuedeEstimular.torzo => TriggeringBodyPart.torso, 
			ParteQuePuedeEstimular.lengua => TriggeringBodyPart.tongue, 
			ParteQuePuedeEstimular.boca => TriggeringBodyPart.mouth, 
			ParteQuePuedeEstimular.ojos => TriggeringBodyPart.eyes, 
			ParteQuePuedeEstimular.semen => TriggeringBodyPart.semen, 
			ParteQuePuedeEstimular.dedo => TriggeringBodyPart.finger, 
			_ => throw new ArgumentOutOfRangeException(estimulanteParte.ToString()), 
		};
	}

	public static TriggeringBodyPart GetPartComplete(this ParteQuePuedeEstimular estimulanteParte, DireccionDeEstimulo direccion, TipoDeEstimulo tipoDeEstimulo, int subTipoDeEstimulo, Component estimulanteReal, bool puedeSErParticulaDeSemen = false)
	{
		if (tipoDeEstimulo == TipoDeEstimulo.coital)
		{
			if (direccion == DireccionDeEstimulo.dada)
			{
				return estimulanteParte switch
				{
					ParteQuePuedeEstimular.noEspecificada => TriggeringBodyPart.anus, 
					ParteQuePuedeEstimular.propSexToy => TriggeringBodyPart.vagina, 
					ParteQuePuedeEstimular.boca => TriggeringBodyPart.mouth, 
					_ => throw new ArgumentOutOfRangeException(estimulanteParte.ToString()), 
				};
			}
			if (estimulanteParte == ParteQuePuedeEstimular.propSexToy && estimulanteReal != null)
			{
				IDefinedProp definedProp = estimulanteReal.GetComponentInParent<IPertenecibleDeCharacter>()?.inmediateOwner?.GetComponent<IDefinedProp>();
				if (definedProp != null)
				{
					switch (definedProp.tipo)
					{
					case TipoDeProp.bulbEnema:
					case TipoDeProp.jeringa:
					case TipoDeProp.lubeTube:
						return TriggeringBodyPart.toyApplicator;
					default:
						return TriggeringBodyPart.toy;
					}
				}
			}
		}
		switch (estimulanteParte)
		{
		case ParteQuePuedeEstimular.None:
			return TriggeringBodyPart.None;
		case ParteQuePuedeEstimular.noEspecificada:
			return TriggeringBodyPart.notSpecified;
		case ParteQuePuedeEstimular.piernas:
			return TriggeringBodyPart.leg;
		case ParteQuePuedeEstimular.manos:
			return TriggeringBodyPart.hand;
		case ParteQuePuedeEstimular.pene:
			return TriggeringBodyPart.penis;
		case ParteQuePuedeEstimular.propSexToy:
			return TriggeringBodyPart.tool;
		case ParteQuePuedeEstimular.torzo:
			return TriggeringBodyPart.torso;
		case ParteQuePuedeEstimular.lengua:
			return TriggeringBodyPart.tongue;
		case ParteQuePuedeEstimular.boca:
			return TriggeringBodyPart.mouth;
		case ParteQuePuedeEstimular.ojos:
			return TriggeringBodyPart.eyes;
		case ParteQuePuedeEstimular.semen:
			if (!puedeSErParticulaDeSemen)
			{
				return TriggeringBodyPart.semen;
			}
			switch ((TipoDeSemen)subTipoDeEstimulo)
			{
			case TipoDeSemen.semen:
				return TriggeringBodyPart.semen;
			case TipoDeSemen.water:
				return TriggeringBodyPart.water;
			case TipoDeSemen.orine:
				return TriggeringBodyPart.orine;
			case TipoDeSemen.lubricante:
				return TriggeringBodyPart.lubricant;
			default:
			{
				TipoDeSemen tipoDeSemen = (TipoDeSemen)subTipoDeEstimulo;
				throw new ArgumentOutOfRangeException(tipoDeSemen.ToString());
			}
			}
		case ParteQuePuedeEstimular.dedo:
			return TriggeringBodyPart.finger;
		default:
			throw new ArgumentOutOfRangeException(estimulanteParte.ToString());
		}
	}

	public static SensitiveBodyPart GetHolePart(ParteDelCuerpoHumano estimuladaParte, SensitiveFemaleHoleType type)
	{
		return estimuladaParte switch
		{
			ParteDelCuerpoHumano.bocaInterno => type switch
			{
				SensitiveFemaleHoleType.hole => SensitiveBodyPart.throat, 
				SensitiveFemaleHoleType.walls => SensitiveBodyPart.throatWalls, 
				SensitiveFemaleHoleType.bottom => SensitiveBodyPart.throatBottom, 
				_ => throw new ArgumentOutOfRangeException(type.ToString()), 
			}, 
			ParteDelCuerpoHumano.vag => type switch
			{
				SensitiveFemaleHoleType.hole => SensitiveBodyPart.vag, 
				SensitiveFemaleHoleType.walls => SensitiveBodyPart.vagWalls, 
				SensitiveFemaleHoleType.bottom => SensitiveBodyPart.vagBottom, 
				_ => throw new ArgumentOutOfRangeException(type.ToString()), 
			}, 
			ParteDelCuerpoHumano.ano => type switch
			{
				SensitiveFemaleHoleType.hole => SensitiveBodyPart.anus, 
				SensitiveFemaleHoleType.walls => SensitiveBodyPart.anusWalls, 
				SensitiveFemaleHoleType.bottom => SensitiveBodyPart.anusBottom, 
				_ => throw new ArgumentOutOfRangeException(type.ToString()), 
			}, 
			_ => throw new ArgumentOutOfRangeException(estimuladaParte.ToString()), 
		};
	}

	public static ParteDelCuerpoHumano GetPart(this SensitiveBodyPart part)
	{
		int count;
		return part.GetPart(out count);
	}

	public static ParteDelCuerpoHumano GetPart(this SensitiveBodyPart part, out int count)
	{
		count = 1;
		switch (part)
		{
		case SensitiveBodyPart.head:
			return ParteDelCuerpoHumano.cabeza;
		case SensitiveBodyPart.temples:
			return ParteDelCuerpoHumano.cienes;
		case SensitiveBodyPart.forehead:
			return ParteDelCuerpoHumano.frente;
		case SensitiveBodyPart.nose:
			return ParteDelCuerpoHumano.nariz;
		case SensitiveBodyPart.cheeks:
			return ParteDelCuerpoHumano.mejillas;
		case SensitiveBodyPart.eyes:
			return ParteDelCuerpoHumano.ojos;
		case SensitiveBodyPart.eyeballs:
			return ParteDelCuerpoHumano.globosOculares;
		case SensitiveBodyPart.eyebrows:
			return ParteDelCuerpoHumano.cejas;
		case SensitiveBodyPart.jaw:
			return ParteDelCuerpoHumano.mandibula;
		case SensitiveBodyPart.lips:
			return ParteDelCuerpoHumano.labios;
		case SensitiveBodyPart.tongue:
			return ParteDelCuerpoHumano.lengua;
		case SensitiveBodyPart.ears:
			return ParteDelCuerpoHumano.orejas;
		case SensitiveBodyPart.neck:
			return ParteDelCuerpoHumano.cuello;
		case SensitiveBodyPart.shoulders:
			return ParteDelCuerpoHumano.hombros;
		case SensitiveBodyPart.armpits:
			return ParteDelCuerpoHumano.axilas;
		case SensitiveBodyPart.arms:
			return ParteDelCuerpoHumano.brazos;
		case SensitiveBodyPart.forearms:
			return ParteDelCuerpoHumano.anteBrazos;
		case SensitiveBodyPart.hands:
			return ParteDelCuerpoHumano.manos;
		case SensitiveBodyPart.chest:
			return ParteDelCuerpoHumano.pecho;
		case SensitiveBodyPart.breasts:
			return ParteDelCuerpoHumano.senos;
		case SensitiveBodyPart.nipples:
			return ParteDelCuerpoHumano.pezones;
		case SensitiveBodyPart.back:
			return ParteDelCuerpoHumano.espalda;
		case SensitiveBodyPart.abdomen:
			return ParteDelCuerpoHumano.abdomen;
		case SensitiveBodyPart.waist:
			return ParteDelCuerpoHumano.cintura;
		case SensitiveBodyPart.hips:
			return ParteDelCuerpoHumano.caderas;
		case SensitiveBodyPart.belly:
			return ParteDelCuerpoHumano.vientre;
		case SensitiveBodyPart.navel:
			return ParteDelCuerpoHumano.hombligo;
		case SensitiveBodyPart.coccyx:
			return ParteDelCuerpoHumano.coxis;
		case SensitiveBodyPart.buttocks:
			return ParteDelCuerpoHumano.nalgas;
		case SensitiveBodyPart.crotch:
			return ParteDelCuerpoHumano.vientreBajo;
		case SensitiveBodyPart.vaginalLipsOrBalls:
			return ParteDelCuerpoHumano.labiosVaginales;
		case SensitiveBodyPart.clitorisOrPenis:
			return ParteDelCuerpoHumano.clitoris;
		case SensitiveBodyPart.perineum:
			return ParteDelCuerpoHumano.perineo;
		case SensitiveBodyPart.legs:
			return ParteDelCuerpoHumano.piernas;
		case SensitiveBodyPart.knees:
			return ParteDelCuerpoHumano.rodillas;
		case SensitiveBodyPart.calf:
			return ParteDelCuerpoHumano.canillas;
		case SensitiveBodyPart.feet:
			return ParteDelCuerpoHumano.pies;
		case SensitiveBodyPart.throat:
		case SensitiveBodyPart.throatBottom:
		case SensitiveBodyPart.throatWalls:
			count = 3;
			return ParteDelCuerpoHumano.bocaInterno;
		case SensitiveBodyPart.vag:
		case SensitiveBodyPart.vagBottom:
		case SensitiveBodyPart.vagWalls:
			count = 3;
			return ParteDelCuerpoHumano.vag;
		case SensitiveBodyPart.anus:
		case SensitiveBodyPart.anusBottom:
		case SensitiveBodyPart.anusWalls:
			count = 3;
			return ParteDelCuerpoHumano.ano;
		default:
			throw new ArgumentOutOfRangeException(part.ToString());
		}
	}

	public static SensitiveBodyPart GetPart(this ParteDelCuerpoHumano estimuladaParte)
	{
		return estimuladaParte switch
		{
			ParteDelCuerpoHumano.pecho => SensitiveBodyPart.chest, 
			ParteDelCuerpoHumano.espalda => SensitiveBodyPart.back, 
			ParteDelCuerpoHumano.abdomen => SensitiveBodyPart.abdomen, 
			ParteDelCuerpoHumano.cintura => SensitiveBodyPart.waist, 
			ParteDelCuerpoHumano.caderas => SensitiveBodyPart.hips, 
			ParteDelCuerpoHumano.cabeza => SensitiveBodyPart.head, 
			ParteDelCuerpoHumano.cuello => SensitiveBodyPart.neck, 
			ParteDelCuerpoHumano.mandibula => SensitiveBodyPart.jaw, 
			ParteDelCuerpoHumano.labios => SensitiveBodyPart.lips, 
			ParteDelCuerpoHumano.bocaInterno => SensitiveBodyPart.throat, 
			ParteDelCuerpoHumano.nariz => SensitiveBodyPart.nose, 
			ParteDelCuerpoHumano.mejillas => SensitiveBodyPart.cheeks, 
			ParteDelCuerpoHumano.ojos => SensitiveBodyPart.eyes, 
			ParteDelCuerpoHumano.globosOculares => SensitiveBodyPart.eyeballs, 
			ParteDelCuerpoHumano.cejas => SensitiveBodyPart.eyebrows, 
			ParteDelCuerpoHumano.cienes => SensitiveBodyPart.temples, 
			ParteDelCuerpoHumano.frente => SensitiveBodyPart.forehead, 
			ParteDelCuerpoHumano.hombros => SensitiveBodyPart.shoulders, 
			ParteDelCuerpoHumano.axilas => SensitiveBodyPart.armpits, 
			ParteDelCuerpoHumano.brazos => SensitiveBodyPart.arms, 
			ParteDelCuerpoHumano.anteBrazos => SensitiveBodyPart.forearms, 
			ParteDelCuerpoHumano.manos => SensitiveBodyPart.hands, 
			ParteDelCuerpoHumano.senos => SensitiveBodyPart.breasts, 
			ParteDelCuerpoHumano.pezones => SensitiveBodyPart.nipples, 
			ParteDelCuerpoHumano.coxis => SensitiveBodyPart.coccyx, 
			ParteDelCuerpoHumano.vientre => SensitiveBodyPart.belly, 
			ParteDelCuerpoHumano.nalgas => SensitiveBodyPart.buttocks, 
			ParteDelCuerpoHumano.vientreBajo => SensitiveBodyPart.crotch, 
			ParteDelCuerpoHumano.labiosVaginales => SensitiveBodyPart.vaginalLipsOrBalls, 
			ParteDelCuerpoHumano.clitoris => SensitiveBodyPart.clitorisOrPenis, 
			ParteDelCuerpoHumano.perineo => SensitiveBodyPart.perineum, 
			ParteDelCuerpoHumano.ano => SensitiveBodyPart.anus, 
			ParteDelCuerpoHumano.vag => SensitiveBodyPart.vag, 
			ParteDelCuerpoHumano.hombligo => SensitiveBodyPart.navel, 
			ParteDelCuerpoHumano.piernas => SensitiveBodyPart.legs, 
			ParteDelCuerpoHumano.rodillas => SensitiveBodyPart.knees, 
			ParteDelCuerpoHumano.canillas => SensitiveBodyPart.calf, 
			ParteDelCuerpoHumano.pies => SensitiveBodyPart.feet, 
			ParteDelCuerpoHumano.lengua => SensitiveBodyPart.tongue, 
			ParteDelCuerpoHumano.orejas => SensitiveBodyPart.ears, 
			ParteDelCuerpoHumano.pene => SensitiveBodyPart.clitorisOrPenis, 
			ParteDelCuerpoHumano.testiculos => SensitiveBodyPart.vaginalLipsOrBalls, 
			_ => throw new ArgumentOutOfRangeException(estimuladaParte.ToString()), 
		};
	}

	public static PersonalidadRasgoCompleto Parse(this PersonalityTraits trait)
	{
		return trait switch
		{
			PersonalityTraits.None => PersonalidadRasgoCompleto.None, 
			PersonalityTraits.pragmatism => PersonalidadRasgoCompleto.pragmatismo, 
			PersonalityTraits.Imagination => PersonalidadRasgoCompleto.Imaginacion, 
			PersonalityTraits.secure => PersonalidadRasgoCompleto.seguro, 
			PersonalityTraits.Concerned => PersonalidadRasgoCompleto.Preocupacion, 
			PersonalityTraits.submissive => PersonalidadRasgoCompleto.sumiso, 
			PersonalityTraits.Dominant => PersonalidadRasgoCompleto.Dominante, 
			PersonalityTraits.unstable => PersonalidadRasgoCompleto.inestable, 
			PersonalityTraits.Calm => PersonalidadRasgoCompleto.Calmado, 
			PersonalityTraits.content => PersonalidadRasgoCompleto.contenido, 
			PersonalityTraits.Spontaneous => PersonalidadRasgoCompleto.Espontaneo, 
			PersonalityTraits.attachedToTheFamiliar => PersonalidadRasgoCompleto.apegadoALoFamiliar, 
			PersonalityTraits.Flexible => PersonalidadRasgoCompleto.Flexible, 
			PersonalityTraits.undisciplined => PersonalidadRasgoCompleto.indisciplinado, 
			PersonalityTraits.Controlled => PersonalidadRasgoCompleto.Controlado, 
			PersonalityTraits.open => PersonalidadRasgoCompleto.abierto, 
			PersonalityTraits.Discreet => PersonalidadRasgoCompleto.Discreto, 
			PersonalityTraits.concrete => PersonalidadRasgoCompleto.concreto, 
			PersonalityTraits.Abstract => PersonalidadRasgoCompleto.Abstracto, 
			PersonalityTraits.nonConforming => PersonalidadRasgoCompleto.noConforme, 
			PersonalityTraits.ConformingToStandards => PersonalidadRasgoCompleto.ConformeALasNormas, 
			PersonalityTraits.dependency => PersonalidadRasgoCompleto.dependencia, 
			PersonalityTraits.SelfSufficiency => PersonalidadRasgoCompleto.Autosuficiencia, 
			PersonalityTraits.toughness => PersonalidadRasgoCompleto.dureza, 
			PersonalityTraits.Sweetness => PersonalidadRasgoCompleto.Calidez, 
			PersonalityTraits.shy => PersonalidadRasgoCompleto.timido, 
			PersonalityTraits.Uninhibited => PersonalidadRasgoCompleto.Desinhibido, 
			PersonalityTraits.relaxed => PersonalidadRasgoCompleto.relajado, 
			PersonalityTraits.Impatient => PersonalidadRasgoCompleto.Impaciente, 
			PersonalityTraits.confident => PersonalidadRasgoCompleto.confiado, 
			PersonalityTraits.Distrustful => PersonalidadRasgoCompleto.Desconfiado, 
			PersonalityTraits.reserved => PersonalidadRasgoCompleto.reservado, 
			PersonalityTraits.Outgoing => PersonalidadRasgoCompleto.Extrovertido, 
			PersonalityTraits.sensitive => PersonalidadRasgoCompleto.sensible, 
			PersonalityTraits.Resilient => PersonalidadRasgoCompleto.Resistente, 
			_ => throw new ArgumentOutOfRangeException(trait.ToString()), 
		};
	}

	public static ReaccionHumana Parse(this Emotion emotion)
	{
		return emotion switch
		{
			Emotion.None => ReaccionHumana.None, 
			Emotion.enjoyment => ReaccionHumana.alegria, 
			Emotion.relief => ReaccionHumana.alivio, 
			Emotion.favorability => ReaccionHumana.concentToHero, 
			Emotion.pleasure => ReaccionHumana.placer, 
			Emotion.arousal => ReaccionHumana.arousal, 
			Emotion.disappointment => ReaccionHumana.decepcion, 
			Emotion.rage => ReaccionHumana.rabia, 
			Emotion.pain => ReaccionHumana.dolor, 
			Emotion.fear => ReaccionHumana.miedo, 
			Emotion.disgust => ReaccionHumana.asco, 
			_ => throw new ArgumentOutOfRangeException(emotion.ToString()), 
		};
	}

	[Obsolete("ahora no se cambia a Localizacion si no a DisplayLocalizacion", true)]
	public static SmaLanguage GetLanguageOLD()
	{
		Localizacion id = Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id;
		switch (id)
		{
		case Localizacion.None:
		case Localizacion.US:
			return SmaLanguage.en;
		default:
			throw new ArgumentOutOfRangeException(id.ToString());
		}
	}

	public static SmaLanguage GetLanguage()
	{
		DisplayLocalizacion displayId = Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId;
		switch (displayId)
		{
		case DisplayLocalizacion.None:
		case DisplayLocalizacion.US:
			return SmaLanguage.en;
		case DisplayLocalizacion.ES:
			return SmaLanguage.es;
		case DisplayLocalizacion.CH:
			return SmaLanguage.ch;
		case DisplayLocalizacion.TW:
			return SmaLanguage.tw;
		case DisplayLocalizacion.RU:
			return SmaLanguage.ru;
		case DisplayLocalizacion.PT:
			return SmaLanguage.pt;
		case DisplayLocalizacion.KO:
			return SmaLanguage.ko;
		default:
			throw new ArgumentOutOfRangeException(displayId.ToString());
		}
	}

	public static bool TryParse(this ReaccionHumana reaccion, out Emotion emo)
	{
		emo = Emotion.None;
		switch (reaccion)
		{
		case ReaccionHumana.None:
			emo = Emotion.None;
			break;
		case ReaccionHumana.concentToHero:
			emo = Emotion.favorability;
			break;
		case ReaccionHumana.dolor:
			emo = Emotion.pain;
			break;
		case ReaccionHumana.rabia:
			emo = Emotion.rage;
			break;
		case ReaccionHumana.placer:
			emo = Emotion.pleasure;
			break;
		case ReaccionHumana.arousal:
			emo = Emotion.arousal;
			break;
		case ReaccionHumana.miedo:
			emo = Emotion.fear;
			break;
		case ReaccionHumana.alegria:
			emo = Emotion.enjoyment;
			break;
		case ReaccionHumana.decepcion:
			emo = Emotion.disappointment;
			break;
		case ReaccionHumana.alivio:
			emo = Emotion.relief;
			break;
		case ReaccionHumana.asco:
			emo = Emotion.disgust;
			break;
		default:
			return false;
		}
		return true;
	}

	public static Emotion Parse(this ReaccionHumana reaccion)
	{
		return reaccion switch
		{
			ReaccionHumana.None => Emotion.None, 
			ReaccionHumana.concentToHero => Emotion.favorability, 
			ReaccionHumana.dolor => Emotion.pain, 
			ReaccionHumana.rabia => Emotion.rage, 
			ReaccionHumana.placer => Emotion.pleasure, 
			ReaccionHumana.arousal => Emotion.arousal, 
			ReaccionHumana.miedo => Emotion.fear, 
			ReaccionHumana.alegria => Emotion.enjoyment, 
			ReaccionHumana.decepcion => Emotion.disappointment, 
			ReaccionHumana.alivio => Emotion.relief, 
			ReaccionHumana.asco => Emotion.disgust, 
			_ => throw new ArgumentOutOfRangeException(reaccion.ToString()), 
		};
	}
}
