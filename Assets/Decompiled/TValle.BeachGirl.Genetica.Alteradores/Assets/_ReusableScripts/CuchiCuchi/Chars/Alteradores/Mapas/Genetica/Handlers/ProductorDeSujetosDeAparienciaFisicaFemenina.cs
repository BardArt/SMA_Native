using System;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Base.Genetica.Runtime;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.Handlers
{
	public sealed class ProductorDeSujetosDeAparienciaFisicaFemenina : CustomMonobehaviour, ISujetoProductor<ISujetoIdentificable>
	{
		public static bool printProduccion = true;

		public MapaDeAlteracionesAparienciaFemeninaBase @default;

		private ISujetoProductorDefaultOverrider m_DefaultOverrider;

		[NonSerialized]
		private List<ModificadoresDeAlterador> m_modificadoresDefault;

		[Obsolete("", true)]
		private List<ModificadoresDeAlterador> modificadoresDefault
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public static ISujetoIdentificable DeepInstantiate(ISujetoIdentificable original)
		{
			SujetoIdentificableAlteradoresAparienciaFemeninos sujetoIdentificableAlteradoresAparienciaFemeninos = original as SujetoIdentificableAlteradoresAparienciaFemeninos;
			if (sujetoIdentificableAlteradoresAparienciaFemeninos == null)
			{
				throw new ArgumentNullException("sujetoOriginal", "sujetoOriginal null reference.");
			}
			MapaDeAlteracionesAparienciaFemeninaBase mapaDeAlteracionesAparienciaFemeninaBase = UnityEngine.Object.Instantiate(sujetoIdentificableAlteradoresAparienciaFemeninos.@base);
			SujetoIdentificableAlteradoresAparienciaFemeninos sujetoIdentificableAlteradoresAparienciaFemeninos2 = UnityEngine.Object.Instantiate(sujetoIdentificableAlteradoresAparienciaFemeninos);
			mapaDeAlteracionesAparienciaFemeninaBase.name = sujetoIdentificableAlteradoresAparienciaFemeninos.@base.name;
			sujetoIdentificableAlteradoresAparienciaFemeninos2.name = sujetoIdentificableAlteradoresAparienciaFemeninos.name;
			sujetoIdentificableAlteradoresAparienciaFemeninos2.@base = mapaDeAlteracionesAparienciaFemeninaBase;
			return sujetoIdentificableAlteradoresAparienciaFemeninos2;
		}

		public static ISujetoIdentificable ProducirSujeto(MapaDeAlteracionesAparienciaFemeninaBase @default, int nivelDeDefault, bool dummy, TipoDeRandomizadoParaSujeto tipoDeRandom)
		{
			if (@default == null)
			{
				throw new ArgumentNullException("@default", "@default null reference.");
			}
			SujetoIdentificableAlteradoresAparienciaFemeninos sujetoIdentificableAlteradoresAparienciaFemeninos = ScriptableObject.CreateInstance<SujetoIdentificableAlteradoresAparienciaFemeninos>();
			sujetoIdentificableAlteradoresAparienciaFemeninos.@base = @default;
			try
			{
				return ProducirSujeto(sujetoIdentificableAlteradoresAparienciaFemeninos, nivelDeDefault, dummy, tipoDeRandom);
			}
			finally
			{
				sujetoIdentificableAlteradoresAparienciaFemeninos.@base = null;
				UnityEngine.Object.Destroy(sujetoIdentificableAlteradoresAparienciaFemeninos);
			}
		}

		public static ISujetoIdentificable ProducirSujeto(ISujeto defaultSujeto, int nivelDeDefault, bool dummy, TipoDeRandomizadoParaSujeto tipoDeRandom)
		{
			SujetoIdentificableAlteradoresAparienciaFemeninos sujetoIdentificableAlteradoresAparienciaFemeninos = defaultSujeto as SujetoIdentificableAlteradoresAparienciaFemeninos;
			if (sujetoIdentificableAlteradoresAparienciaFemeninos == null)
			{
				throw new ArgumentNullException("@default", "@default null reference.");
			}
			MapaDeAlteracionesAparienciaFemeninaBase mapaDeAlteracionesAparienciaFemeninaBase = sujetoIdentificableAlteradoresAparienciaFemeninos.@base;
			MapaDeAlteracionesAparienciaFemeninaIndependiente mapaDeAlteracionesAparienciaFemeninaIndependiente = ScriptableObject.CreateInstance<MapaDeAlteracionesAparienciaFemeninaIndependiente>();
			mapaDeAlteracionesAparienciaFemeninaIndependiente.ReemplazarAlteradorModificadores(mapaDeAlteracionesAparienciaFemeninaBase.ObtenerClonesDeAlteradorModificadores());
			SujetoIdentificableAlteradoresAparienciaFemeninos sujetoIdentificableAlteradoresAparienciaFemeninos2 = ScriptableObject.CreateInstance<SujetoIdentificableAlteradoresAparienciaFemeninos>();
			sujetoIdentificableAlteradoresAparienciaFemeninos2.@base = mapaDeAlteracionesAparienciaFemeninaIndependiente;
			sujetoIdentificableAlteradoresAparienciaFemeninos2.sujetoID = Guid.NewGuid();
			string text = (sujetoIdentificableAlteradoresAparienciaFemeninos2.name = sujetoIdentificableAlteradoresAparienciaFemeninos2.sujetoID.ToString());
			mapaDeAlteracionesAparienciaFemeninaIndependiente.name = text;
			if (!dummy)
			{
				Stopwatch stopwatch = null;
				if (printProduccion)
				{
					stopwatch = new Stopwatch();
					stopwatch.Start();
				}
				try
				{
					sujetoIdentificableAlteradoresAparienciaFemeninos2.@base.PrepareAlteradoresDicc();
					sujetoIdentificableAlteradoresAparienciaFemeninos2.Randomizar(sujetoIdentificableAlteradoresAparienciaFemeninos, nivelDeDefault, tipoDeRandom);
					if (nivelDeDefault <= 0)
					{
						Randomizado.ModificarRandomizadoDeAparienciaV2(sujetoIdentificableAlteradoresAparienciaFemeninos2.@base.preparedAlteradoresDicc, mapaDeAlteracionesAparienciaFemeninaBase);
					}
					sujetoIdentificableAlteradoresAparienciaFemeninos2.FixSymetria();
				}
				finally
				{
					if (printProduccion)
					{
						stopwatch.Stop();
						MonoBehaviour.print(mapaDeAlteracionesAparienciaFemeninaIndependiente.name + ": " + stopwatch.Elapsed.TotalMilliseconds);
					}
				}
			}
			return sujetoIdentificableAlteradoresAparienciaFemeninos2;
		}

		public static void DestriurSujeto(UnityEngine.Object posibleSujeto)
		{
			if (!(posibleSujeto == null) && !TValleEditorTools.IsPersistent(posibleSujeto) && posibleSujeto is ISujetoIdentificable sujetoIdentificable)
			{
				sujetoIdentificable.Destruir();
			}
		}

		public void Init()
		{
			if (!base.isAwaken)
			{
				ManualAwake();
			}
			if (@default == null)
			{
				throw new ArgumentNullException("@default", "@default null reference.");
			}
			m_DefaultOverrider = GetComponent<ISujetoProductorDefaultOverrider>();
		}

		void ISujetoProductor<ISujetoIdentificable>.DestriurSujeto(UnityEngine.Object posibleSujeto)
		{
			DestriurSujeto(posibleSujeto);
		}

		public ISujetoIdentificable ProducirSujeto(bool dummy)
		{
			IPiscinaDeSujetosNPCs<ISujetoIdentificableNpc, ISujetoIdentificable> component = GetComponent<IPiscinaDeSujetosNPCs<ISujetoIdentificableNpc, ISujetoIdentificable>>();
			if (m_DefaultOverrider == null || component == null || dummy)
			{
				int valueOrDefault = ((@default as ISujetoNivel)?.nivel).GetValueOrDefault();
				return ProducirSujeto((valueOrDefault > 0) ? TipoDeRandomizadoParaSujeto.nerfed : TipoDeRandomizadoParaSujeto.guiada, dummy);
			}
			int valueOrDefault2 = (((ISujetoNivel)m_DefaultOverrider.GetDefault<SujetoIdentificableAlteradoresAparienciaFemeninos>(component.ID))?.nivel).GetValueOrDefault();
			return ProducirSujeto((valueOrDefault2 > 0) ? TipoDeRandomizadoParaSujeto.nerfed : TipoDeRandomizadoParaSujeto.guiada, dummy);
		}

		public ISujetoIdentificable ProducirSujeto(TipoDeRandomizadoParaSujeto tipoDeRandomizado, bool dummy)
		{
			IPiscinaDeSujetosNPCs<ISujetoIdentificableNpc, ISujetoIdentificable> component = GetComponent<IPiscinaDeSujetosNPCs<ISujetoIdentificableNpc, ISujetoIdentificable>>();
			if (m_DefaultOverrider == null || component == null || dummy)
			{
				UnityEngine.Debug.Log("usando @default mapa en lugar de overrider", this);
				int valueOrDefault = ((@default as ISujetoNivel)?.nivel).GetValueOrDefault();
				return ProducirSujeto(@default, valueOrDefault, dummy, tipoDeRandomizado);
			}
			SujetoIdentificableAlteradoresAparienciaFemeninos sujetoIdentificableAlteradoresAparienciaFemeninos = m_DefaultOverrider.GetDefault<SujetoIdentificableAlteradoresAparienciaFemeninos>(component.ID);
			int valueOrDefault2 = (((ISujetoNivel)sujetoIdentificableAlteradoresAparienciaFemeninos)?.nivel).GetValueOrDefault();
			return ProducirSujeto(sujetoIdentificableAlteradoresAparienciaFemeninos, valueOrDefault2, dummy, tipoDeRandomizado);
		}

		ISujetoIdentificable ISujetoProductor<ISujetoIdentificable>.DeepInstantiate(ISujetoIdentificable original)
		{
			return DeepInstantiate(original);
		}

		[Obsolete("", true)]
		public void ProducirGenes(Dictionary<object, GeneItem> resultado)
		{
			throw new NotImplementedException();
		}
	}
}
