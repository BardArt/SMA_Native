using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts
{
	public abstract class AlteracionesDeDatosDeUmbral : HolderTrialDeAlteradores<AlteradorGenericoDualConInicial, AlteradorGenericoConInicial, AlteradorGenericoTripleConInicial>
	{
		public const string prefijo = "Personalidad_DatosDeUmbral_";

		public const string sufijoIntervalo = "_IntervaloDeGeneracion";

		public const string sufijoGeneracion = "_EstimulacionGenerada";

		public const string sufijoSpot = "_SpotBonuses";

		protected Personalidad m_Personalidad;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		public abstract string nombreDeUmbral { get; }

		protected virtual float minIntervaloDeGeneracionMod => 1f / 3f;

		protected virtual float maxIntervaloDeGeneracionMod => 3f;

		protected virtual float minEstimulacionGeneradaMod => 0.2f;

		protected virtual float maxEstimulacionGeneradaMod => 5f;

		public static string ObtenerNombreIntervalo(string holderNombre)
		{
			return "Personalidad_DatosDeUmbral_" + holderNombre + "_IntervaloDeGeneracion";
		}

		public static string ObtenerNombreGeneracion(string holderNombre)
		{
			return "Personalidad_DatosDeUmbral_" + holderNombre + "_EstimulacionGenerada";
		}

		public static string ObtenerNombreSpot(string holderNombre)
		{
			return "Personalidad_DatosDeUmbral_" + holderNombre + "_SpotBonuses";
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorGenericoDualConInicial> resultado)
		{
			if (minIntervaloDeGeneracionMod >= maxIntervaloDeGeneracionMod)
			{
				throw new NotSupportedException();
			}
			AlteradorGenericoDualConInicial alteradorGenericoDualConInicial = new AlteradorGenericoDualConInicial(ObtenerNombreIntervalo(nombreDeUmbral), this, IntervaloDeGeneracionSetter, IntervaloDeGeneracionGetter, minIntervaloDeGeneracionMod, maxIntervaloDeGeneracionMod, minIntervaloDeGeneracionMod + 0.0001f, maxIntervaloDeGeneracionMod);
			alteradorGenericoDualConInicial.minValoresSonModDeInicial = true;
			alteradorGenericoDualConInicial.maxValoresSonModDeInicial = true;
			resultado.Add(alteradorGenericoDualConInicial);
		}

		protected abstract void IntervaloDeGeneracionSetter(float min, float max);

		protected abstract void IntervaloDeGeneracionGetter(out float min, out float max);

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoConInicial> resultado)
		{
			if (minEstimulacionGeneradaMod >= maxEstimulacionGeneradaMod)
			{
				throw new NotSupportedException();
			}
			AlteradorGenericoConInicial alteradorGenericoConInicial = new AlteradorGenericoConInicial(ObtenerNombreGeneracion(nombreDeUmbral), this, EstimulacionGeneradaSetter, EstimulacionGeneradaGetter, minEstimulacionGeneradaMod, maxEstimulacionGeneradaMod);
			alteradorGenericoConInicial.minValoresSonModDeInicial = true;
			alteradorGenericoConInicial.maxValoresSonModDeInicial = true;
			resultado.Add(alteradorGenericoConInicial);
		}

		protected abstract void EstimulacionGeneradaSetter(float generada);

		protected abstract float EstimulacionGeneradaGetter();

		protected override void InstanciarAlteradoresC(List<AlteradorGenericoTripleConInicial> resultado)
		{
			AlteradorGenericoTripleConInicial alteradorGenericoTripleConInicial = new AlteradorGenericoTripleConInicial(ObtenerNombreSpot(nombreDeUmbral), this, SpotBonusesSetter, SpotBonusesGetter, 1f, 3f, SpotBonuses.@default.cercano, 3f, SpotBonuses.@default.casiEnSpot, 3f);
			alteradorGenericoTripleConInicial.maxValoresSonModDeInicial = true;
			resultado.Add(alteradorGenericoTripleConInicial);
		}

		protected abstract void SpotBonusesSetter(float cercano, float casi, float enSpot);

		protected abstract void SpotBonusesGetter(out float cercano, out float casi, out float enSpot);
	}
}
