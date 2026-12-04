using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.AI.Holders.Emociones.ModIntervalos.SegunEmocion
{
	public abstract class AlteracionesDeModsDeIntervalosSegunEmocionPorEmocion : HolderDeAlteradores<AlteradorGenericoTripleConInicial>
	{
		public const string namePrejijo = "Personalidad_ModsDeInterSegunEmocion_";

		protected Personalidad m_Personalidad;

		public abstract ReaccionHumana emocion { get; }

		public abstract ReaccionHumana vsEmocion { get; }

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.update1;

		protected virtual bool EsMismaEmocionCompatible => false;

		protected virtual float min_minMod => 1f;

		protected virtual float min_maxMod => 1f;

		public static string GetAlteradorName(ReaccionHumana emocion, ReaccionHumana vsEmocion, string name)
		{
			return "Personalidad_ModsDeInterSegunEmocion_" + emocion.ToString() + "_Vs_" + vsEmocion.ToString() + "_" + name;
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

		protected override void InstanciarAlteradores(List<AlteradorGenericoTripleConInicial> resultado)
		{
			if (!EsMismaEmocionCompatible && emocion == vsEmocion)
			{
				throw new InvalidOperationException();
			}
			List<(string, Func<ModifcadorDeIntervalo>)> list = new List<(string, Func<ModifcadorDeIntervalo>)>();
			IReadOnlyDictionary<string, string> diccNames = null;
			try
			{
				GetMods(ref diccNames, list);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex, this);
				throw ex;
			}
			foreach (var item2 in list)
			{
				string item = item2.Item1;
				Func<ModifcadorDeIntervalo> mapaGetter = item2.Item2;
				AlteradorGenericoTripleConInicial.Getter inicialGetter = delegate(out float a, out float b, out float c)
				{
					ModifcadorDeIntervalo modifcadorDeIntervalo = mapaGetter();
					a = modifcadorDeIntervalo.min;
					b = modifcadorDeIntervalo.max;
					c = modifcadorDeIntervalo.power;
				};
				AlteradorGenericoTripleConInicial.Setter setter = delegate(float a, float b, float c)
				{
					ModifcadorDeIntervalo modifcadorDeIntervalo = mapaGetter();
					modifcadorDeIntervalo.min = Mathf.Max(0f, a);
					modifcadorDeIntervalo.max = Mathf.Max(0f, b);
					modifcadorDeIntervalo.power = Mathf.Max(1E-05f, c);
				};
				AlteradorGenericoTripleConInicial alteradorGenericoTripleConInicial = new AlteradorGenericoTripleConInicial(diccNames[item], this, setter, inicialGetter, min_minMod, min_maxMod, 1f, 0.666f, 1.5f, 1f, 0.666f, 1.5f, 1f);
				alteradorGenericoTripleConInicial.maxValoresSonModDeInicial = true;
				alteradorGenericoTripleConInicial.minValoresSonModDeInicial = true;
				alteradorGenericoTripleConInicial.middleValoresSonModDeInicial = true;
				resultado.Add(alteradorGenericoTripleConInicial);
			}
		}

		protected abstract void GetMods(ref IReadOnlyDictionary<string, string> diccNames, List<(string, Func<ModifcadorDeIntervalo>)> result);
	}
}
