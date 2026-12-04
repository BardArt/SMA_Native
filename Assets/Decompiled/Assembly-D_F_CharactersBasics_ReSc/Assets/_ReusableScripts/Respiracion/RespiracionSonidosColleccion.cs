using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Consolidaciones;
using UnityEngine;

namespace Assets._ReusableScripts.Respiracion
{
	public class RespiracionSonidosColleccion : Singleton<RespiracionSonidosColleccion>, IConsolidable
	{
		[Serializable]
		public class Sources : IConsolidable, IItemConsolidable
		{
			public Source inhalacion;

			public Source exhalacion;

			[ReadOnlyUI]
			[SerializeField]
			private ConsolidacionDeItemsDeLista m_consolidaciones = new ConsolidacionDeItemsDeLista();

			public string consolidableID => ((IItemConsolidable)inhalacion).consolidableID;

			public void Destruir()
			{
				m_consolidaciones.Destruir();
			}

			public void Consolidar(UnityEngine.Object contexto)
			{
				m_consolidaciones.Consolidar(contexto, inhalacion, exhalacion);
			}

			public bool VerificarOnEDITOR(UnityEngine.Object contexto)
			{
				return m_consolidaciones.Verificar(contexto, inhalacion, exhalacion);
			}
		}

		[Serializable]
		public class Source : IItemConsolidable
		{
			public float volumenMod = 1f;

			public float pitchMod = 1f;

			public AudioSource source;

			public string consolidableID => source?.Ruta();

			public Source InstanciarCopia(Transform parent)
			{
				if (source == null)
				{
					throw new ArgumentNullException("source", "source null reference.");
				}
				Source obj = (Source)MemberwiseClone();
				obj.source = UnityEngine.Object.Instantiate(source, parent, worldPositionStays: false);
				return obj;
			}

			public void Destruir()
			{
				if (source != null)
				{
					if (TValleEditorTools.IsPersistent(source.gameObject))
					{
						Debug.LogError("no se puede destruir", source);
					}
					UnityEngine.Object.Destroy(source.gameObject);
				}
			}
		}

		[SerializeField]
		[CoolArrayItem(reorderable = false)]
		private List<Sources> m_nariz = new List<Sources>();

		[SerializeField]
		[CoolArrayItem(reorderable = false)]
		private List<Sources> m_boca = new List<Sources>();

		[ReadOnlyUI]
		[SerializeField]
		private ConsolidacionDeItemsDeLista m_consolidacionesNariz = new ConsolidacionDeItemsDeLista();

		[ReadOnlyUI]
		[SerializeField]
		private ConsolidacionDeItemsDeLista m_consolidacionesBoca = new ConsolidacionDeItemsDeLista();

		public Source ObtenerInstanciaDeSource(ModoDeRespiracion modo, TipoDeRespiracion tipo, int index, Transform parent)
		{
			Sources sources = modo switch
			{
				ModoDeRespiracion.nasal => m_nariz.ContieneIndex(index) ? m_nariz[index] : m_nariz.First(), 
				ModoDeRespiracion.boca => m_boca.ContieneIndex(index) ? m_boca[index] : m_boca.First(), 
				_ => throw new ArgumentOutOfRangeException(modo.ToString()), 
			};
			return tipo switch
			{
				TipoDeRespiracion.inhalacion => sources.inhalacion.InstanciarCopia(parent), 
				TipoDeRespiracion.exhalacion => sources.exhalacion.InstanciarCopia(parent), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		protected override void InitData(bool esEditorTime)
		{
		}

		public override SingletonEditorBotones Boton2()
		{
			return new SingletonEditorBotones
			{
				text = "Consolidar",
				confirmar = true,
				playTimeVisible = false
			};
		}

		public override void Aplicar2()
		{
			base.Aplicar2();
			((IConsolidable)this).Consolidar((UnityEngine.Object)this);
		}

		public override SingletonEditorBotones Boton3()
		{
			return new SingletonEditorBotones
			{
				text = "Verificar Consolidacion"
			};
		}

		public override void Aplicar3()
		{
			base.Aplicar3();
			if (Application.isEditor && ((IConsolidable)this).VerificarOnEDITOR((UnityEngine.Object)this))
			{
				Debug.Log("Verificacion exitosa");
			}
		}

		public override SingletonEditorBotones Boton4()
		{
			return new SingletonEditorBotones
			{
				text = "Destruir Consolidacion",
				confirmar = true,
				playTimeVisible = false
			};
		}

		public override void Aplicar4()
		{
			base.Aplicar4();
			((IConsolidable)this).Destruir();
		}

		void IConsolidable.Destruir()
		{
			if (!Application.isEditor)
			{
				return;
			}
			TValleEditorTools.SaveUndo(this);
			m_consolidacionesNariz.Destruir();
			m_consolidacionesBoca.Destruir();
			foreach (Sources item in Singleton<RespiracionSonidosColleccion>.instance.m_nariz)
			{
				((IConsolidable)item)?.Destruir();
			}
			foreach (Sources item2 in Singleton<RespiracionSonidosColleccion>.instance.m_boca)
			{
				((IConsolidable)item2)?.Destruir();
			}
			TValleEditorTools.PrefabSetDirtyV2(this);
		}

		void IConsolidable.Consolidar(UnityEngine.Object contexto)
		{
			if (!Application.isEditor)
			{
				return;
			}
			TValleEditorTools.SaveUndo(this);
			m_consolidacionesNariz.Consolidar(Singleton<RespiracionSonidosColleccion>.instance.m_nariz, this);
			m_consolidacionesBoca.Consolidar(Singleton<RespiracionSonidosColleccion>.instance.m_boca, this);
			foreach (Sources item in Singleton<RespiracionSonidosColleccion>.instance.m_nariz)
			{
				((IConsolidable)item)?.Consolidar((UnityEngine.Object)this);
			}
			foreach (Sources item2 in Singleton<RespiracionSonidosColleccion>.instance.m_boca)
			{
				((IConsolidable)item2)?.Consolidar((UnityEngine.Object)this);
			}
			TValleEditorTools.PrefabSetDirtyV2(this);
		}

		bool IConsolidable.VerificarOnEDITOR(UnityEngine.Object contexto)
		{
			if (!Application.isEditor)
			{
				return true;
			}
			bool flag = true;
			foreach (Sources item in Singleton<RespiracionSonidosColleccion>.instance.m_nariz)
			{
				flag = (((IConsolidable)item)?.VerificarOnEDITOR((UnityEngine.Object)this) ?? true) && flag;
			}
			foreach (Sources item2 in Singleton<RespiracionSonidosColleccion>.instance.m_boca)
			{
				flag = (((IConsolidable)item2)?.VerificarOnEDITOR((UnityEngine.Object)this) ?? true) && flag;
			}
			return m_consolidacionesNariz.Verificar(Singleton<RespiracionSonidosColleccion>.instance.m_nariz, this) && m_consolidacionesBoca.Verificar(Singleton<RespiracionSonidosColleccion>.instance.m_boca, this) && flag;
		}
	}
}
