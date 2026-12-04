using System;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi.AI;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers
{
	[Serializable]
	public class PersonalidadData : IPersonalidadInterpretadorHelper, ITraitsInterpretadorHelper
	{
		public float perverted;

		public float honest;

		public float exhibitionist;

		public float extroverted;

		public float optimistic;

		public float respectful;

		public float shy;

		public float dominant;

		public float masoquista;

		public float submissive;

		public float hybristophilia;

		public int deseoGainIndirectoValorPolarizado;

		public int corruptionByDesiresValorPolarizado;

		public int deseosResilianceValorPolarizado;

		public int dispuestaAChuparValorPolarizado;

		public int dispuestaARidingValorPolarizado;

		public int dispuestaARidingAnalValorPolarizado;

		public int gustoPorPervertidosValorPolarizado;

		public int gustoPorTimidosValorPolarizado;

		public int gustoPorPatanesValorPolarizado;

		public int gustoPorIntelectualesValorPolarizado;

		public int gustoPorConfiadosValorPolarizado;

		public int gustoPorAutistasValorPolarizado;

		public int gustoPorDineroValorPolarizado;

		public int gustoPorHumildadValorPolarizado;

		public int gustoPorGordosValorPolarizado;

		public int gustoPorViejosValorPolarizado;

		public int gustoPorDelgadosValorPolarizado;

		public int gustoPorMusculososValorPolarizado;

		public int gustoPorJovenesValorPolarizado;

		public int gustoPorAltosValorPolarizado;

		public int gustoPorBuenaPresenciaValorPolarizado;

		public int patienceValorPolarizado;

		public int estandaresAltosValorPolarizado;

		public int responsivenessValorPolarizado;

		public int expressivenessValorPolarizado;

		float IPersonalidadInterpretadorHelper.dominant => dominant;

		float IPersonalidadInterpretadorHelper.masoquista => masoquista;

		float IPersonalidadInterpretadorHelper.submissive => submissive;

		float IPersonalidadInterpretadorHelper.hybristophilia => hybristophilia;

		float IPersonalidadInterpretadorHelper.perverted => perverted;

		float IPersonalidadInterpretadorHelper.honest => honest;

		float IPersonalidadInterpretadorHelper.exhibitionist => exhibitionist;

		float IPersonalidadInterpretadorHelper.extroverted => extroverted;

		float IPersonalidadInterpretadorHelper.optimistic => optimistic;

		float IPersonalidadInterpretadorHelper.respectful => respectful;

		float IPersonalidadInterpretadorHelper.shy => shy;

		int ITraitsInterpretadorHelper.deseoGainIndirectoValorPolarizado => deseoGainIndirectoValorPolarizado;

		int ITraitsInterpretadorHelper.corruptionByDesiresValorPolarizado => corruptionByDesiresValorPolarizado;

		int ITraitsInterpretadorHelper.deseosResilianceValorPolarizado => deseosResilianceValorPolarizado;

		int ITraitsInterpretadorHelper.dispuestaAChuparValorPolarizado => dispuestaAChuparValorPolarizado;

		int ITraitsInterpretadorHelper.dispuestaARidingValorPolarizado => dispuestaARidingValorPolarizado;

		int ITraitsInterpretadorHelper.dispuestaARidingAnalValorPolarizado => dispuestaARidingAnalValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorPervertidosValorPolarizado => gustoPorPervertidosValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorTimidosValorPolarizado => gustoPorTimidosValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorPatanesValorPolarizado => gustoPorPatanesValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorIntelectualesValorPolarizado => gustoPorIntelectualesValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorConfiadosValorPolarizado => gustoPorConfiadosValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorAutistasValorPolarizado => gustoPorAutistasValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorDineroValorPolarizado => gustoPorDineroValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorHumildadValorPolarizado => gustoPorHumildadValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorGordosValorPolarizado => gustoPorGordosValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorViejosValorPolarizado => gustoPorViejosValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorDelgadosValorPolarizado => gustoPorDelgadosValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorMusculososValorPolarizado => gustoPorMusculososValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorJovenesValorPolarizado => gustoPorJovenesValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorAltosValorPolarizado => gustoPorAltosValorPolarizado;

		int ITraitsInterpretadorHelper.gustoPorBuenaPresenciaValorPolarizado => gustoPorBuenaPresenciaValorPolarizado;

		int ITraitsInterpretadorHelper.patienceValorPolarizado => patienceValorPolarizado;

		int ITraitsInterpretadorHelper.estandaresAltosValorPolarizado => estandaresAltosValorPolarizado;

		int ITraitsInterpretadorHelper.responsivenessValorPolarizado => responsivenessValorPolarizado;

		int ITraitsInterpretadorHelper.expressivenessValorPolarizado => expressivenessValorPolarizado;

		float IPersonalidadInterpretadorHelper.middle => 0.3333333f;

		public void Generate(HelperDeInterpretadorBase helper)
		{
			Personalidad personalidad = helper.personalidad;
			perverted = personalidad.perverticidadPorPersonalidad;
			honest = personalidad.honestidadPorPersonalidad;
			exhibitionist = personalidad.exhibicionismoPorPersonalidad;
			extroverted = personalidad.extroversionPorPersonalidad;
			optimistic = personalidad.optimismoPorPersonalidad;
			respectful = personalidad.respetoPorPersonalidad;
			shy = personalidad.timidezPorPersonalidad;
			dominant = personalidad.dominanciaPorPersonalidad;
			masoquista = personalidad.masoquismoPorPersonalidad;
			submissive = personalidad.sumicionPorPersonalidad;
			hybristophilia = personalidad.hibristofiliaPorPersonalidad;
			deseoGainIndirectoValorPolarizado = personalidad.GetTraitScore(TraitHumano.deseoGananciaPrimario).GetValorPolarizadoDeScore(personalidad.GetTraitScore(TraitHumano.deseoGananciaSegundario), personalidad.GetTraitScore(TraitHumano.deseoGananciaTerciario));
			corruptionByDesiresValorPolarizado = personalidad.GetTraitScore(TraitHumano.deseoGananciaPorEstimulosNegativos).GetValorPolarizadoDeScore();
			deseosResilianceValorPolarizado = personalidad.GetTraitScore(TraitHumano.deseosResiliance).GetValorPolarizadoDeScore();
			dispuestaAChuparValorPolarizado = personalidad.GetTraitScore(TraitHumano.leGustaChupar).GetValorPolarizadoDeScore();
			dispuestaARidingValorPolarizado = personalidad.GetTraitScore(TraitHumano.leGustaHacerEjercicio).GetValorPolarizadoDeScore();
			dispuestaARidingAnalValorPolarizado = personalidad.GetTraitScore(TraitHumano.leGustaHacerEjercicioNoNatural).GetValorPolarizadoDeScore();
			gustoPorPervertidosValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorPervertidos).GetValorPolarizadoDeScore();
			gustoPorTimidosValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorTimidos).GetValorPolarizadoDeScore();
			gustoPorPatanesValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorPatanes).GetValorPolarizadoDeScore();
			gustoPorIntelectualesValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorIntelectuales).GetValorPolarizadoDeScore();
			gustoPorConfiadosValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorConfiados).GetValorPolarizadoDeScore();
			gustoPorAutistasValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorAutistas).GetValorPolarizadoDeScore();
			gustoPorDineroValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorDinero).GetValorPolarizadoDeScore();
			gustoPorHumildadValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorHumildad).GetValorPolarizadoDeScore();
			gustoPorGordosValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorGordos).GetValorPolarizadoDeScore();
			gustoPorViejosValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorViejos).GetValorPolarizadoDeScore();
			gustoPorDelgadosValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorDelgados).GetValorPolarizadoDeScore();
			gustoPorMusculososValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorMusculosos).GetValorPolarizadoDeScore();
			gustoPorJovenesValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorJovenes).GetValorPolarizadoDeScore();
			gustoPorAltosValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorAltos).GetValorPolarizadoDeScore();
			gustoPorBuenaPresenciaValorPolarizado = personalidad.GetTraitScore(TraitHumano.gustoPorBuenaPresencia).GetValorPolarizadoDeScore();
			patienceValorPolarizado = personalidad.GetTraitScore(TraitHumano.patience).GetValorPolarizadoDeScore(personalidad.GetTraitScore(TraitHumano.deceptionPatience), personalidad.GetTraitScore(TraitHumano.painPatience), personalidad.GetTraitScore(TraitHumano.ragePatience), personalidad.GetTraitScore(TraitHumano.fearPatience));
			estandaresAltosValorPolarizado = 0;
			responsivenessValorPolarizado = personalidad.GetTraitScore(TraitHumano.responcibidad).GetValorPolarizadoDeScore(personalidad.GetTraitScore(TraitHumano.responcibidadNatural), personalidad.GetTraitScore(TraitHumano.responcibidadNoNatural), personalidad.GetTraitScore(TraitHumano.responcibidadPrivada), personalidad.GetTraitScore(TraitHumano.responcibidadPublica));
			expressivenessValorPolarizado = personalidad.GetTraitScore(TraitHumano.expresividad).GetValorPolarizadoDeScore(personalidad.GetTraitScore(TraitHumano.muecas), personalidad.GetTraitScore(TraitHumano.mimicas));
		}
	}
}
