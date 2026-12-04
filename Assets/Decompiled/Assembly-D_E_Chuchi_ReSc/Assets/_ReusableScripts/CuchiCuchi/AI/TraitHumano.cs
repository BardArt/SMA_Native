using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public enum TraitHumano
	{
		none = 0,
		[Obsolete]
		bodyEndurance = 2,
		vagTightness = 3,
		anusTightness = 4,
		bocaTightness = 93,
		[Obsolete("reemplazado por personalidad.timides", true)]
		verguenza = 5,
		curiosidad = 6,
		fijacion = 7,
		abstraccion = 8,
		responcibidad = 9,
		responcibidadPublica = 10,
		responcibidadPrivada = 11,
		responcibidadNatural = 12,
		responcibidadNoNatural = 13,
		[Obsolete("reemplazado por personalidad.extroversion", true)]
		verbosidad = 14,
		[Obsolete("reemplazado por personalidad.extroversion", true)]
		verbosidadPublica = 15,
		[Obsolete("reemplazado por personalidad.extroversion vs exibicionismo", true)]
		verbosidadPrivada = 16,
		[Obsolete("reemplazado por personalidad.extroversion vs pervercidad low", true)]
		verbosidadNatural = 17,
		[Obsolete("reemplazado por personalidad.extroversion vs pervercidad hi", true)]
		verbosidadNoNatural = 18,
		expresividad = 20,
		muecas = 19,
		mimicas = 97,
		gustoPorNormales = 21,
		gustoPorPervertidos = 26,
		gustoPorTimidos = 22,
		gustoPorPatanes = 24,
		gustoPorIntelectuales = 23,
		gustoPorConfiados = 25,
		gustoPorAutistas = 27,
		gustoPorDinero = 28,
		gustoPorHumildad = 29,
		[Obsolete("reemplazado por personalidad.timidez", true)]
		pudor = 30,
		humedadFacial = 31,
		humedadCorporal = 32,
		humedadVaginal = 33,
		humedadAnal = 34,
		humedadVelocidad = 35,
		humedadPower = 36,
		[Obsolete("reemplazado por personalidad.extroversion vs amabilidad", true)]
		verbosidadPositiva = 37,
		[Obsolete("reemplazado por personalidad.extroversion vs irespeto", true)]
		verbosidadNegativa = 38,
		sudorGrasoso = 39,
		mocosidad = 40,
		[Obsolete("reemplazado por personalidad traits1", true)]
		facilidadParaDesHielar = 41,
		gustoPorGordos = 42,
		gustoPorViejos = 43,
		gustoPorDelgados = 44,
		gustoPorMusculosos = 45,
		gustoPorJovenes = 46,
		gustoPorAltos = 104,
		gustoPorBuenaPresencia = 105,
		gustoPorMujeres = 106,
		vagTightnessEndurance = 47,
		anusTightnessEndurance = 48,
		bocaTightnessEndurance = 94,
		vagEndurance = 49,
		anusEndurance = 50,
		bocaEndurance = 95,
		bodyHolesVirtualEndurance = 96,
		estadoFisico = 51,
		estadoFisicoEmociones = 52,
		[Obsolete("reemplazado por personalidad traits1", true)]
		erogenidad = 1,
		[Obsolete("reemplazado por personalidad traits1", true)]
		rabiosa = 54,
		[Obsolete("reemplazado por personalidad traits1", true)]
		sensibilidadV2 = 55,
		[Obsolete("reemplazado por personalidad traits1", true)]
		estandaresAltos = 56,
		eyesResequedad = 57,
		patience = 58,
		ragePatience = 59,
		painPatience = 60,
		deceptionPatience = 61,
		fearPatience = 110,
		maxEmocionValueEndurance = 62,
		maxRageValueEndurance = 63,
		maxPainValueEndurance = 64,
		maxDeceptionValueEndurance = 65,
		maxPlacerValueEndurance = 66,
		maxFearValueEndurance = 109,
		[Obsolete("reemplazado por personalidad.sumision", true)]
		sumisionVerval = 67,
		orgasmoDuracion = 68,
		orgasmoContraciones = 69,
		orgasmoReaccionDeAno = 70,
		orgasmoReaccionDeVagina = 71,
		orgasmoReaccionDeHips = 72,
		[Obsolete("los orgasmos siempre usaran boca")]
		orgasmoReaccionDeGestoBoca = 73,
		orgasmoReaccionDeGestoOjos = 74,
		orgasmoReaccionDeGestoRostro = 75,
		orgasmoReaccionDeGestoHombros = 78,
		orgasmoReaccionDeGestoCabeza = 79,
		reaccionDeArousal = 77,
		[Obsolete("reemplazado por personalidad traits1", true)]
		orgasmoReaccionDeArousal = 76,
		orgasmoAumentoTempDeArousal = 80,
		orgasmoRecuperacionDeArousal = 81,
		[LabelLocalizado("modeling", "US")]
		gustoPorModelaje = 82,
		[LabelLocalizado("bikini Modeling", "US")]
		gustoPorModelajeUnderwear = 108,
		[LabelLocalizado("erotic Modeling", "US")]
		gustoPorModelajeHerotico = 83,
		[LabelLocalizado("companion Services (Non-Sexual)", "US")]
		gustoPorTratoDeClientes = 84,
		[LabelLocalizado("girlfriend Services (Softcore)", "US")]
		gustoPorTratoEspecialDeClientes = 85,
		[LabelLocalizado("escort Services (Explicit)", "US")]
		gustoPorTratoExplicitoDeClientes = 86,
		deseoGananciaPrimario = 87,
		deseoGananciaSegundario = 88,
		deseoGananciaTerciario = 89,
		deseoGananciaPorEstimulosPositivos = 90,
		deseoGananciaPorEstimulosNegativos = 91,
		deseosResiliance = 103,
		leGustaChupar = 92,
		leGustaHacerEjercicio = 101,
		leGustaHacerEjercicioNoNatural = 102,
		aguanteAlDolorPorPenetracion = 98,
		chuparIntencidad = 99,
		gaggingIntencidad = 100,
		pobreza = 107,
		inteligencia = 111
	}
}
