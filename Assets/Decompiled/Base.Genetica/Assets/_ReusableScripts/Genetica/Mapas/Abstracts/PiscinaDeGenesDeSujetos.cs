using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica.Mapas.Abstracts
{
	public abstract class PiscinaDeGenesDeSujetos : PiscinaDeGenesBase
	{
		public abstract void LoadSujetosALista(IList<ISujeto> result);

		[Obsolete("TODO", true)]
		public void SortFitnesDESC()
		{
			throw new NotSupportedException();
		}

		public abstract void ClearSujetos();

		public abstract void ClearGrupos();

		public abstract void AddSujetos(IList<ISujeto> sus);

		public abstract void GenerarGrupos(bool detectarGemelos);

		public abstract IGruposDeSujetos ObtenerGruposDeSujetos();

		public abstract void AddGrupos(IGruposDeSujetos grupos);

		protected abstract void DestruirSujetos();

		public void Destruir(bool destroirTambienSuejtos)
		{
			if (destroirTambienSuejtos)
			{
				DestruirSujetos();
			}
			if (!TValleEditorTools.IsPersistent(this))
			{
				UnityEngine.Object.Destroy(this);
			}
		}
	}
	public abstract class PiscinaDeGenesDeSujetos<TSujeto> : PiscinaDeGenesDeSujetos where TSujeto : class, ISujeto
	{
		public abstract void LoadSujetosAListaT_Instantiated(IList<TSujeto> result);

		public abstract void LoadSujetosAListaT(IList<TSujeto> result);

		public abstract void AddSujetosT(IList<TSujeto> sus);

		public abstract void RemoverSujeto(TSujeto sub);

		public abstract void AddSujeto(TSujeto sub);

		public void AvanzarUnaGeneracionDesdeOtherInPlace(Func<ISujeto> randomProducerDelegate, PiscinaDeGenesDeSujetos<TSujeto> other, bool detectarGemelos)
		{
			PiscinaDeGenesAvanzarGeneracionHelper.AvanzarUnaGeneracionDesdeOtherInPlace(randomProducerDelegate, this, other, detectarGemelos);
		}

		public void AvanzarUnaGeneracionDesdeOtherInPlace(Func<ISujeto> randomProducerDelegate, PiscinaDeGenesDeSujetos<TSujeto> other, IReadOnlyDictionary<string, IReadOnlyCollection<object>> conjuntos, bool detectarGemelos)
		{
			if (conjuntos == null)
			{
				PiscinaDeGenesAvanzarGeneracionHelper.AvanzarUnaGeneracionDesdeOtherInPlace(randomProducerDelegate, this, other, detectarGemelos);
			}
			else
			{
				PiscinaDeGenesAvanzarGeneracionHelper.AvanzarUnaGeneracionDesdeOtherInPlace(randomProducerDelegate, this, other, conjuntos, detectarGemelos);
			}
		}

		public sealed override void GenerarGrupos(bool detectarGemelos)
		{
			PiscinaDeGenesGruposHelperV2.GenerarGrupos(detectarGemelos, this, config.deteccionDeGemelosConfig);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Cargar Todos los Sujetos de esta carpeta"
			};
		}

		protected sealed override void OnAplicar1()
		{
			base.OnAplicar1();
		}
	}
}
