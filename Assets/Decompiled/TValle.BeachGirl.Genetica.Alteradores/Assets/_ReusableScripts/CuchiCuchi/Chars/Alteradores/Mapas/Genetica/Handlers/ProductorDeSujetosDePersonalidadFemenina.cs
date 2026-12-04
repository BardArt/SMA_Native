using System;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Base.Genetica.Runtime;
using Assets.Base.Plugins.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.Handlers
{
	public sealed class ProductorDeSujetosDePersonalidadFemenina : CustomMonobehaviour, ISujetoProductor<ISujetoIdentificable>
	{
		public static bool printProduccion = true;

		public MapaDeAlteracionesPersonalidadFemeninaBase @default;

		private ISujetoProductorDefaultOverrider m_DefaultOverrider;

		public static ISujetoIdentificable DeepInstantiate(ISujetoIdentificable original)
		{
			SujetoIdentificableAlteradoresPersonalidadFemeninos sujetoIdentificableAlteradoresPersonalidadFemeninos = original as SujetoIdentificableAlteradoresPersonalidadFemeninos;
			if (sujetoIdentificableAlteradoresPersonalidadFemeninos == null)
			{
				throw new ArgumentNullException("sujetoOriginal", "sujetoOriginal null reference.");
			}
			MapaDeAlteracionesPersonalidadFemeninaBase mapaDeAlteracionesPersonalidadFemeninaBase = UnityEngine.Object.Instantiate(sujetoIdentificableAlteradoresPersonalidadFemeninos.@base);
			SujetoIdentificableAlteradoresPersonalidadFemeninos sujetoIdentificableAlteradoresPersonalidadFemeninos2 = UnityEngine.Object.Instantiate(sujetoIdentificableAlteradoresPersonalidadFemeninos);
			mapaDeAlteracionesPersonalidadFemeninaBase.name = sujetoIdentificableAlteradoresPersonalidadFemeninos.@base.name;
			sujetoIdentificableAlteradoresPersonalidadFemeninos2.name = sujetoIdentificableAlteradoresPersonalidadFemeninos.name;
			sujetoIdentificableAlteradoresPersonalidadFemeninos2.@base = mapaDeAlteracionesPersonalidadFemeninaBase;
			return sujetoIdentificableAlteradoresPersonalidadFemeninos2;
		}

		public static ISujetoIdentificable ProducirSujeto(MapaDeAlteracionesPersonalidadFemeninaBase @default, int nivelDeDefault, bool dummy, TipoDeRandomizadoParaSujeto tipoDeRandom)
		{
			if (@default == null)
			{
				throw new ArgumentNullException("@default", "@default null reference.");
			}
			SujetoIdentificableAlteradoresPersonalidadFemeninos sujetoIdentificableAlteradoresPersonalidadFemeninos = ScriptableObject.CreateInstance<SujetoIdentificableAlteradoresPersonalidadFemeninos>();
			sujetoIdentificableAlteradoresPersonalidadFemeninos.@base = @default;
			try
			{
				return ProducirSujeto(sujetoIdentificableAlteradoresPersonalidadFemeninos, nivelDeDefault, dummy, tipoDeRandom);
			}
			finally
			{
				sujetoIdentificableAlteradoresPersonalidadFemeninos.@base = null;
				UnityEngine.Object.Destroy(sujetoIdentificableAlteradoresPersonalidadFemeninos);
			}
		}

		public static ISujetoIdentificable ProducirSujeto(ISujeto defaultSujeto, int nivelDeDefault, bool dummy, TipoDeRandomizadoParaSujeto tipoDeRandom)
		{
			SujetoIdentificableAlteradoresPersonalidadFemeninos sujetoIdentificableAlteradoresPersonalidadFemeninos = defaultSujeto as SujetoIdentificableAlteradoresPersonalidadFemeninos;
			if (sujetoIdentificableAlteradoresPersonalidadFemeninos == null)
			{
				throw new ArgumentNullException("@default", "@default null reference.");
			}
			MapaDeAlteracionesPersonalidadFemeninaBase mapaDeAlteracionesPersonalidadFemeninaBase = sujetoIdentificableAlteradoresPersonalidadFemeninos.@base;
			MapaDeAlteracionesPersonalidadFemeninaIndependiente mapaDeAlteracionesPersonalidadFemeninaIndependiente = ScriptableObject.CreateInstance<MapaDeAlteracionesPersonalidadFemeninaIndependiente>();
			mapaDeAlteracionesPersonalidadFemeninaIndependiente.ReemplazarAlteradorModificadores(mapaDeAlteracionesPersonalidadFemeninaBase.ObtenerClonesDeAlteradorModificadores());
			SujetoIdentificableAlteradoresPersonalidadFemeninos sujetoIdentificableAlteradoresPersonalidadFemeninos2 = ScriptableObject.CreateInstance<SujetoIdentificableAlteradoresPersonalidadFemeninos>();
			sujetoIdentificableAlteradoresPersonalidadFemeninos2.@base = mapaDeAlteracionesPersonalidadFemeninaIndependiente;
			sujetoIdentificableAlteradoresPersonalidadFemeninos2.sujetoID = Guid.NewGuid();
			string text = (sujetoIdentificableAlteradoresPersonalidadFemeninos2.name = sujetoIdentificableAlteradoresPersonalidadFemeninos2.sujetoID.ToString());
			mapaDeAlteracionesPersonalidadFemeninaIndependiente.name = text;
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
					sujetoIdentificableAlteradoresPersonalidadFemeninos2.@base.PrepareAlteradoresDicc();
					sujetoIdentificableAlteradoresPersonalidadFemeninos2.Randomizar(sujetoIdentificableAlteradoresPersonalidadFemeninos, nivelDeDefault, tipoDeRandom);
					if (nivelDeDefault <= 0)
					{
						Randomizado.ModificarRandomizadoDePersonalidadV2(sujetoIdentificableAlteradoresPersonalidadFemeninos2.@base.preparedAlteradoresDicc, mapaDeAlteracionesPersonalidadFemeninaBase);
					}
					sujetoIdentificableAlteradoresPersonalidadFemeninos2.FixSymetria();
				}
				finally
				{
					if (printProduccion)
					{
						stopwatch.Stop();
						MonoBehaviour.print(mapaDeAlteracionesPersonalidadFemeninaIndependiente.name + ": " + stopwatch.Elapsed.TotalMilliseconds);
					}
				}
			}
			return sujetoIdentificableAlteradoresPersonalidadFemeninos2;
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
			int valueOrDefault2 = (((ISujetoNivel)m_DefaultOverrider.GetDefault<SujetoIdentificableAlteradoresPersonalidadFemeninos>(component.ID))?.nivel).GetValueOrDefault();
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
			SujetoIdentificableAlteradoresPersonalidadFemeninos sujetoIdentificableAlteradoresPersonalidadFemeninos = m_DefaultOverrider.GetDefault<SujetoIdentificableAlteradoresPersonalidadFemeninos>(component.ID);
			int valueOrDefault2 = (((ISujetoNivel)sujetoIdentificableAlteradoresPersonalidadFemeninos)?.nivel).GetValueOrDefault();
			return ProducirSujeto(sujetoIdentificableAlteradoresPersonalidadFemeninos, valueOrDefault2, dummy, tipoDeRandomizado);
		}

		[Obsolete("", true)]
		public void ProducirGenes(Dictionary<object, GeneItem> resultado)
		{
			throw new NotSupportedException();
		}

		ISujetoIdentificable ISujetoProductor<ISujetoIdentificable>.DeepInstantiate(ISujetoIdentificable original)
		{
			return DeepInstantiate(original);
		}
	}
}
