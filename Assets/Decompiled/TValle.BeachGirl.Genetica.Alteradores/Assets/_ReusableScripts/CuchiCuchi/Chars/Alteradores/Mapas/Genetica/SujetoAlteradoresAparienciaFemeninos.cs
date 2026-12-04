using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Conjuntos;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.Clases;
using Assets._ReusableScripts.Genetica;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica
{
	[CreateAssetMenu(fileName = "SujetoAlteradoresAparienciaFemeninos", menuName = "Objetos/Genetica/Sujeto Alteradores Apariencia Femeninos")]
	public class SujetoAlteradoresAparienciaFemeninos : AplicableScriptable, ISujeto, ISujetoConjuntoDeGenesInyectable
	{
		[SerializeField]
		[SerializeReference]
		private IConjuntoDeGenes[] m_Conjuntos = ConjuntosDeAparienciaFisica.conjuntosCopia;

		private Dictionary<string, IConjuntoDeGenes> m_conjuntoPorNombre;

		public MapaDeAlteracionesAparienciaFemeninaBase @base;

		[Obsolete("", true)]
		[SerializeField]
		[Range(0f, 1f)]
		private float m_fitnes;

		public IReadOnlyList<IConjuntoDeGenes> conjuntos => m_Conjuntos;

		public IReadOnlyDictionary<string, IConjuntoDeGenes> conjuntoPorNombre
		{
			get
			{
				if (m_conjuntoPorNombre == null)
				{
					m_conjuntoPorNombre = m_Conjuntos.ToDictionary((IConjuntoDeGenes c) => c.conjuntoName);
				}
				return m_conjuntoPorNombre;
			}
		}

		[Obsolete("", true)]
		public float fitnes
		{
			get
			{
				return m_fitnes;
			}
			set
			{
				m_fitnes = Mathf.Clamp01(value);
			}
		}

		void ISujetoConjuntoDeGenesInyectable.InyectarConjuntos(IConjuntoDeGenes[] inyeccion)
		{
			m_Conjuntos = inyeccion;
			m_conjuntoPorNombre = null;
		}

		[Obsolete("", true)]
		public void ResetFitnes()
		{
			m_fitnes = 0f;
		}

		public void FixSymetria(float mod = 1f)
		{
			IReadOnlyList<ModificadoresDeAlterador> readOnlyList = @base.ObtenerAlteradorModificadores();
			foreach (ModificadoresDeAlterador item in readOnlyList)
			{
				string alteradorNombre = item.alteradorName;
				string otroName = DiccionarioDeNombresDeAlteradores<DiccionarioDeNombresDeAlteradoresFemeninos>.ParDe(alteradorNombre);
				if (!string.IsNullOrEmpty(otroName))
				{
					ModificadoresDeAlterador modificadoresDeAlterador = readOnlyList.FirstOrDefault((ModificadoresDeAlterador m) => m.alteradorName == alteradorNombre);
					ModificadoresDeAlterador modificadoresDeAlterador2 = readOnlyList.FirstOrDefault((ModificadoresDeAlterador m) => m.alteradorName == otroName);
					if (modificadoresDeAlterador != null && modificadoresDeAlterador2 != null)
					{
						modificadoresDeAlterador.FixSymetria(modificadoresDeAlterador2, mod);
					}
				}
			}
		}

		public void Codificar(IReadOnlyDictionary<object, GeneItem> cadena)
		{
			@base.PrepareAlteradoresDicc();
			DecodificadorDeGenes.Codificar(@base.preparedAlteradoresDicc, cadena);
		}

		public void Decodificar(IDictionary<object, GeneItem> cadenaResultado)
		{
			DecodificadorDeGenes.Decodificar(@base.ObtenerAlteradorModificadores(), cadenaResultado);
		}

		public IReadOnlyDictionary<string, IReadOnlyDictionary<int, GeneItem>> Decodificar1()
		{
			return DecodificadorDeGenes.DecodificarV2(@base.ObtenerAlteradorModificadores());
		}

		public IReadOnlyDictionary<object, GeneItem> Decodificar2()
		{
			return DecodificadorDeGenes.Decodificar(@base.ObtenerAlteradorModificadores());
		}

		public virtual void Destruir()
		{
			if (@base != null && !TValleEditorTools.IsPersistent(@base))
			{
				UnityEngine.Object.Destroy(@base);
			}
			if (!TValleEditorTools.IsPersistent(this))
			{
				UnityEngine.Object.Destroy(this);
			}
		}

		public void Randomizar(ISujeto source, int nivelDeSource, TipoDeRandomizadoParaSujeto tipo)
		{
			SujetoAlteradoresAparienciaFemeninos sujetoAlteradoresAparienciaFemeninos = source as SujetoAlteradoresAparienciaFemeninos;
			if (sujetoAlteradoresAparienciaFemeninos == null)
			{
				Debug.LogError("source debe ser de tipo " + typeof(SujetoAlteradoresAparienciaFemeninos).Name, this);
				return;
			}
			sujetoAlteradoresAparienciaFemeninos.@base.PrepareAlteradoresDicc();
			@base.Randomizar(sujetoAlteradoresAparienciaFemeninos.@base.preparedAlteradoresDicc, tipo);
		}

		string ISujeto.name => base.name;
	}
}
