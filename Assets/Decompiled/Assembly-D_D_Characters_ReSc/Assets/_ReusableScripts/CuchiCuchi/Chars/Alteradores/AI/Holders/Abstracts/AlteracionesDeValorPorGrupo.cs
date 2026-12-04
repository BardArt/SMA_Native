using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.Globales.Updater;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Abstracts
{
	public abstract class AlteracionesDeValorPorGrupo : HolderHexaDeAlteradores<AlteradorGenericoConInicial, AlteradorGenericoConInicial, AlteradorGenericoConInicial, AlteradorGenericoConInicial, AlteradorGenericoConInicial, AlteradorGenericoConInicial>
	{
		protected Personalidad m_Personalidad;

		protected virtual bool alteradoresSonSensibles => false;

		protected abstract float minValor { get; }

		protected abstract float maxValor { get; }

		protected abstract bool minValoresSonModDeInicial { get; }

		protected abstract bool maxValoresSonModDeInicial { get; }

		protected abstract IReadOnlyDictionary<(string, GrupoQueCompartenValores), string> namesDictionary { get; }

		public abstract string nombrePrefijoDeAlteraciones { get; }

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected override GlobalUpdater.UpdateType? updateTypeD => null;

		protected override GlobalUpdater.UpdateType? updateTypeF => null;

		protected override GlobalUpdater.UpdateType? updateTypeE => null;

		protected abstract string nombreA { get; }

		protected abstract Func<FloatPorGrupoDicc> mapaGetterA { get; }

		protected abstract string nombreB { get; }

		protected abstract Func<FloatPorGrupoDicc> mapaGetterB { get; }

		protected abstract string nombreC { get; }

		protected abstract Func<FloatPorGrupoDicc> mapaGetterC { get; }

		protected abstract string nombreD { get; }

		protected abstract Func<FloatPorGrupoDicc> mapaGetterD { get; }

		protected abstract string nombreE { get; }

		protected abstract Func<FloatPorGrupoDicc> mapaGetterE { get; }

		protected abstract string nombreF { get; }

		protected abstract Func<FloatPorGrupoDicc> mapaGetterF { get; }

		protected unsafe static void ADDToDic(Dictionary<(string, GrupoQueCompartenValores), string> nombresDeAlteradores, string nombrePrefijo, string nombre)
		{
			foreach (int item in typeof(GrupoQueCompartenValores).GetEnumValoresInt())
			{
				if (item != 0)
				{
					nombresDeAlteradores.Add((nombre, (GrupoQueCompartenValores)item), nombrePrefijo + nombre + "_" + *(GrupoQueCompartenValores*)(&item));
				}
			}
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

		protected override void InstanciarAlteradores(List<AlteradorGenericoConInicial> resultado)
		{
			ADD(this, namesDictionary, nombreA, mapaGetterA, resultado);
			if (alteradoresSonSensibles)
			{
				resultado.ForEach(delegate(AlteradorGenericoConInicial a)
				{
					a.esSensible = true;
				});
			}
		}

		protected override void InstanciarAlteradoresB(List<AlteradorGenericoConInicial> resultado)
		{
			ADD(this, namesDictionary, nombreB, mapaGetterB, resultado);
			if (alteradoresSonSensibles)
			{
				resultado.ForEach(delegate(AlteradorGenericoConInicial a)
				{
					a.esSensible = true;
				});
			}
		}

		protected override void InstanciarAlteradoresC(List<AlteradorGenericoConInicial> resultado)
		{
			ADD(this, namesDictionary, nombreC, mapaGetterC, resultado);
			if (alteradoresSonSensibles)
			{
				resultado.ForEach(delegate(AlteradorGenericoConInicial a)
				{
					a.esSensible = true;
				});
			}
		}

		protected override void InstanciarAlteradoresD(List<AlteradorGenericoConInicial> resultado)
		{
			ADD(this, namesDictionary, nombreD, mapaGetterD, resultado);
			if (alteradoresSonSensibles)
			{
				resultado.ForEach(delegate(AlteradorGenericoConInicial a)
				{
					a.esSensible = true;
				});
			}
		}

		protected override void InstanciarAlteradoresE(List<AlteradorGenericoConInicial> resultado)
		{
			ADD(this, namesDictionary, nombreE, mapaGetterE, resultado);
			if (alteradoresSonSensibles)
			{
				resultado.ForEach(delegate(AlteradorGenericoConInicial a)
				{
					a.esSensible = true;
				});
			}
		}

		protected override void InstanciarAlteradoresF(List<AlteradorGenericoConInicial> resultado)
		{
			ADD(this, namesDictionary, nombreF, mapaGetterF, resultado);
			if (alteradoresSonSensibles)
			{
				resultado.ForEach(delegate(AlteradorGenericoConInicial a)
				{
					a.esSensible = true;
				});
			}
		}

		private void ADD(HolderDeAlteradores owner, IReadOnlyDictionary<(string, GrupoQueCompartenValores), string> dicc, string nombre, Func<FloatPorGrupoDicc> mapaGetter, List<AlteradorGenericoConInicial> resultado)
		{
			if (mapaGetter == null || dicc == null || nombre == null)
			{
				return;
			}
			foreach (int item in typeof(GrupoQueCompartenValores).GetEnumValoresInt())
			{
				GrupoQueCompartenValores grupo = (GrupoQueCompartenValores)item;
				if (grupo != GrupoQueCompartenValores.None)
				{
					AlteradorGenericoConInicial.Setter setter = delegate(float v)
					{
						((Setter<float>)mapaGetter()[grupo]).Set(v);
					};
					AlteradorGenericoConInicial.Getter inicialGetter = () => mapaGetter()[grupo].valor;
					string text;
					try
					{
						text = dicc[(nombre, grupo)];
					}
					catch (Exception ex)
					{
						throw ex;
					}
					AlteradorGenericoConInicial alteradorGenericoConInicial = new AlteradorGenericoConInicial(text, owner, setter, inicialGetter, minValor, maxValor);
					alteradorGenericoConInicial.minValoresSonModDeInicial = minValoresSonModDeInicial;
					alteradorGenericoConInicial.maxValoresSonModDeInicial = maxValoresSonModDeInicial;
					resultado.Add(alteradorGenericoConInicial);
				}
			}
		}

		private void ADD(HolderDeAlteradores owner, string prefijo, string nombre, Func<FloatPorGrupoDicc> mapaGetter, List<AlteradorGenericoConInicial> resultado)
		{
			if (mapaGetter == null || nombre == null)
			{
				return;
			}
			string text = prefijo + nombre + "_";
			foreach (int item in typeof(GrupoQueCompartenValores).GetEnumValoresInt())
			{
				GrupoQueCompartenValores grupo = (GrupoQueCompartenValores)item;
				if (grupo != GrupoQueCompartenValores.None)
				{
					AlteradorGenericoConInicial.Setter setter = delegate(float v)
					{
						((Setter<float>)mapaGetter()[grupo]).Set(v);
					};
					AlteradorGenericoConInicial.Getter inicialGetter = () => mapaGetter()[grupo].valor;
					AlteradorGenericoConInicial alteradorGenericoConInicial = new AlteradorGenericoConInicial(text + grupo, owner, setter, inicialGetter, minValor, maxValor);
					alteradorGenericoConInicial.minValoresSonModDeInicial = minValoresSonModDeInicial;
					alteradorGenericoConInicial.maxValoresSonModDeInicial = maxValoresSonModDeInicial;
					resultado.Add(alteradorGenericoConInicial);
				}
			}
		}
	}
}
