using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeMaterialesDeFemaleQueSonPiel", menuName = "Objetos/Characters/Mapa De Materiales De Female Que Son Piel")]
	public class MapaDeMaterialesDeFemaleQueSonPiel : MapaSingleton<MapaDeMaterialesDeFemaleQueSonPiel>, IFemalePiel<MapaDeMaterialesDeFemaleQueSonPiel.Par>
	{
		[Serializable]
		[Obsolete("", true)]
		public class MaterialFieldsNames : MaterialFields<string>
		{
		}

		[Serializable]
		[Obsolete("", true)]
		public class MaterialFieldsIDs : MaterialFields<int>
		{
			public void Load(MaterialFields<string> names)
			{
				mainTexture = Shader.PropertyToID(names.mainTexture);
				mainTextureColor = Shader.PropertyToID(names.mainTextureColor);
				mainNormalTexture = Shader.PropertyToID(names.mainNormalTexture);
				mainNormalFuerza = Shader.PropertyToID(names.mainNormalFuerza);
				mainOclusionTexture = Shader.PropertyToID(names.mainOclusionTexture);
				mainOclusionFuerza = Shader.PropertyToID(names.mainOclusionFuerza);
				secondTexture = Shader.PropertyToID(names.secondTexture);
				secondTextureColor = Shader.PropertyToID(names.secondTextureColor);
				smoothMax = Shader.PropertyToID(names.smoothMax);
				secondaryNormalFuerza = Shader.PropertyToID(names.secondaryNormalFuerza);
				smoothParticleSize = Shader.PropertyToID(names.smoothParticleSize);
				smoothParticleColor = Shader.PropertyToID(names.smoothParticleColor);
				smoothParticleDensity = Shader.PropertyToID(names.smoothParticleDensity);
				secondaryBrilloLerp = Shader.PropertyToID(names.secondaryBrilloLerp);
			}
		}

		[Serializable]
		[Obsolete("", true)]
		public class MaterialFields<T>
		{
			public T mainTexture;

			public T mainTextureColor;

			public T mainNormalTexture;

			public T mainNormalFuerza;

			public T mainOclusionTexture;

			public T mainOclusionFuerza;

			public T secondTexture;

			public T secondTextureColor;

			public T smoothMax;

			public T secondaryNormalFuerza;

			public T smoothParticleSize;

			public T smoothParticleColor;

			public T smoothParticleDensity;

			public T secondaryBrilloLerp;
		}

		[Serializable]
		public class Par : IPielPar
		{
			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMainSkins), "fieldsEditor")]
			private string m_skin;

			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeFemaleMateriales), "fieldsEditor")]
			private string m_material;

			public string rendererName => MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(m_skin);

			public string materialName => MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.ObtenerValorDeField(m_material);

			public bool isValid
			{
				get
				{
					if (!string.IsNullOrEmpty(m_skin))
					{
						return !string.IsNullOrEmpty(m_material);
					}
					return false;
				}
			}
		}

		[Obsolete("", true)]
		public MaterialFields<string> materialFieldsNames = new MaterialFields<string>();

		[NonSerialized]
		private List<Par> m_items = new List<Par>();

		public Par head = new Par();

		public Par body = new Par();

		public Par labios = new Par();

		public Par pezones = new Par();

		public Par vag = new Par();

		public Par anus = new Par();

		public List<Par> materialesDeSkins => m_items;

		Par IFemalePiel<Par>.head
		{
			get
			{
				return head;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		Par IFemalePiel<Par>.labios
		{
			get
			{
				return labios;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		Par IFemalePiel<Par>.body
		{
			get
			{
				return body;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		Par IFemalePiel<Par>.pezones
		{
			get
			{
				return pezones;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		Par IFemalePiel<Par>.vag
		{
			get
			{
				return vag;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		Par IFemalePiel<Par>.anus
		{
			get
			{
				return anus;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		protected override void OnJuegoLanzado()
		{
			m_items.Clear();
			LoadLista(m_items);
		}

		protected void LoadLista(List<Par> lista)
		{
			AddPar(lista, head);
			AddPar(lista, body);
			AddPar(lista, labios);
			AddPar(lista, pezones);
			AddPar(lista, vag);
			AddPar(lista, anus);
		}

		private static void AddPar(List<Par> lista, Par par)
		{
			if (par != null && par.isValid)
			{
				lista.Add(par);
			}
		}
	}
}
