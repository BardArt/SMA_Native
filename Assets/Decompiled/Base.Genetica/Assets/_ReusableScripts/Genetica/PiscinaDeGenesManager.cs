using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Genetica.Mapas;
using Assets._ReusableScripts.Genetica.Mapas.Abstracts;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.Genetica
{
	public class PiscinaDeGenesManager : CustomMonobehaviour, IPiscinaManagerDeSujetos<ISujetoIdentificable>, IPiscinaManager, IPiscinaManagerBase
	{
		public bool flagDestruirSujetosOnDestroy;

		private static readonly Func<UnityEngine.Object, UnityEngine.Object, bool> isCollisionDelegate = delegate(UnityEngine.Object a, UnityEngine.Object b)
		{
			if (a == b)
			{
				return true;
			}
			return a is ISujetoIdentificable && b is ISujetoIdentificable && ((ISujetoIdentificable)a).sujetoID == ((ISujetoIdentificable)b).sujetoID;
		};

		private static readonly ListColisionesEXT.OnListCollisionHandler<UnityEngine.Object, bool> onCollisionDelegate = delegate(UnityEngine.Object a, UnityEngine.Object b, ref bool r)
		{
			r = true;
		};

		[ReadOnlyUI]
		[SerializeField]
		private string m_id;

		[SerializeField]
		private PiscinaDeGenesDeSujetosIdentificables m_piscina;

		[SerializeField]
		[ConstraintType(typeof(ISujetoProductor<ISujetoIdentificable>), true)]
		private UnityEngine.Object m_productor;

		[SerializeField]
		[ConstraintType(typeof(ISujetosMemoria<ISujetoIdentificable>), true)]
		private UnityEngine.Object m_memoriaDeSujetos;

		[SerializeField]
		[ConstraintType(typeof(ISujetosMemoriaDePiscina<ISujetoIdentificable>), true)]
		private UnityEngine.Object m_memoriaDePiscina;

		private List<ISujetoIdentificable> m_tempAleatorioIgnorando = new List<ISujetoIdentificable>();

		private static List<ISujetoIdentificable> m_Temp = new List<ISujetoIdentificable>();

		public PiscinaDeGenesDeSujetosIdentificables piscina
		{
			get
			{
				return m_piscina;
			}
			set
			{
				m_piscina = value;
			}
		}

		public ISujetoProductor<ISujetoIdentificable> productor => (ISujetoProductor<ISujetoIdentificable>)m_productor;

		public int count => sujetos.Count;

		public string ID => m_id;

		public int gruposCount => piscina.CountGrupos;

		public ISujetosMemoria<ISujetoIdentificable> memoriaDeSujetos => (ISujetosMemoria<ISujetoIdentificable>)m_memoriaDeSujetos;

		public ISujetosMemoriaDePiscina<ISujetoIdentificable> memoriaDePiscina => (ISujetosMemoriaDePiscina<ISujetoIdentificable>)m_memoriaDePiscina;

		public IReadOnlyList<UnityEngine.Object> sujetos => piscina?.sujetos;

		public bool Diferentes()
		{
			if (count == 0)
			{
				throw new NotSupportedException();
			}
			bool argument = false;
			piscina.sujetos.CheckColisionASC(isCollisionDelegate, onCollisionDelegate, ref argument);
			return !argument;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_productor == null)
			{
				m_productor = GetComponent<ISujetoProductor<ISujetoIdentificable>>() as UnityEngine.Object;
				if (m_productor == null)
				{
					throw new ArgumentNullException("m_productor", "m_productor null reference.");
				}
			}
			if (m_memoriaDeSujetos == null)
			{
				m_memoriaDeSujetos = GetComponent<ISujetosMemoria<ISujetoIdentificable>>() as UnityEngine.Object;
				if (m_memoriaDeSujetos == null)
				{
					throw new ArgumentNullException("m_memoriaDeSujetos", "m_memoriaDeSujetos null reference.");
				}
			}
			if (m_memoriaDePiscina == null)
			{
				m_memoriaDePiscina = GetComponent<ISujetosMemoriaDePiscina<ISujetoIdentificable>>() as UnityEngine.Object;
				if (m_memoriaDePiscina == null)
				{
					throw new ArgumentNullException("m_memoriaDePiscina", "m_memoriaDePiscina null reference.");
				}
			}
			SetManualStart();
			SetInicializable();
		}

		public ISujetoIdentificable Obtener(int index)
		{
			return (ISujetoIdentificable)sujetos[index];
		}

		public ISujetoIdentificable ObtenerAleatorioIgnorando(HashSet<Guid> ignorando)
		{
			try
			{
				foreach (ISujetoIdentificable sujeto in sujetos)
				{
					if (!ignorando.Contains(sujeto.sujetoID))
					{
						m_tempAleatorioIgnorando.Add(sujeto);
					}
				}
				if (m_tempAleatorioIgnorando.Count == 0)
				{
					return null;
				}
				return m_tempAleatorioIgnorando[UnityEngine.Random.Range(0, m_tempAleatorioIgnorando.Count)];
			}
			finally
			{
				m_tempAleatorioIgnorando.Clear();
			}
		}

		public ISujetoIdentificable ObtenerAleatorio()
		{
			if (sujetos.Count == 0)
			{
				return null;
			}
			return (ISujetoIdentificable)sujetos[UnityEngine.Random.Range(0, sujetos.Count)];
		}

		public void Init(int cantidadDeSujetos, string idDeEstaPisina, bool loadSujetosDesdeMemoria)
		{
			if (piscina == null)
			{
				throw new ArgumentNullException("piscina", "piscina null reference.");
			}
			productor.Init();
			memoriaDeSujetos.Init();
			memoriaDePiscina.Init();
			if (string.IsNullOrWhiteSpace(idDeEstaPisina))
			{
				throw new InvalidOperationException();
			}
			if (!base.isAwaken)
			{
				ManualAwake();
			}
			m_id = idDeEstaPisina;
			if (loadSujetosDesdeMemoria)
			{
				List<ISujetoIdentificable> list = memoriaDePiscina.LeerSujetosEnMemoria();
				foreach (UnityEngine.Object sujeto in piscina.sujetos)
				{
					if (sujeto != null && sujeto is ISujetoIdentificable)
					{
						list.Add(productor.DeepInstantiate(sujeto as ISujetoIdentificable));
					}
				}
				piscina.Clear();
				if (list.Count > cantidadDeSujetos)
				{
					int num = cantidadDeSujetos - 1;
					int num2 = list.Count - num;
					list.RemoveRange(num, num2);
				}
				if (list.Count < cantidadDeSujetos)
				{
					int num3 = cantidadDeSujetos - list.Count;
					for (int i = 0; i < num3; i++)
					{
						list.Add(productor.ProducirSujeto(dummy: false));
					}
				}
				if (list.Count != cantidadDeSujetos)
				{
					throw new InvalidOperationException();
				}
				foreach (ISujetoIdentificable item in list)
				{
					if (item != null)
					{
						piscina.AddSujeto(item);
					}
				}
				Initialize();
				ManualStart();
			}
			else
			{
				Initialize();
				ManualStart();
			}
		}

		public void LoadSujetosPrincipalesDeGrupos(IList<ISujetoIdentificable> resultado)
		{
			foreach (KeyValuePair<ISujetoIdentificable, ResultadoDeGrupos<ISujetoIdentificable>.Grupo> grupo in piscina.gruposV2.grupos)
			{
				ISujetoIdentificable main = grupo.Value.main;
				if (piscina.IndexOf(main) >= 0)
				{
					resultado.Add(main);
				}
				else
				{
					Debug.LogWarning("Discrepancia entre grupos de npc y sujetos npc. mapa: " + main.name, main as UnityEngine.Object);
				}
			}
		}

		[Obsolete("", true)]
		public void UpdateSujetos()
		{
			throw new NotSupportedException();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (flagDestruirSujetosOnDestroy)
			{
				if (sujetos == null)
				{
					Debug.LogError("No se pudo destroir suejors de " + base.name + ". por q la piscina ya estaba destruida", this);
				}
				foreach (UnityEngine.Object sujeto in sujetos)
				{
					(sujeto as ISujetoIdentificable)?.Destruir();
				}
			}
			if (piscina != null)
			{
				UnityEngine.Object.Destroy(piscina);
			}
		}

		public object ObtenerSujetoAleatorio()
		{
			return ObtenerAleatorio();
		}

		public object ObtenerSujeto(int index)
		{
			return Obtener(index);
		}

		public void Reproducir()
		{
			throw new NotImplementedException();
		}

		[Obsolete("", true)]
		public void Destruir()
		{
			throw new NotSupportedException();
		}

		public void DestruirPiscina(bool destroirTambienSuejtos)
		{
			piscina?.Destruir(destroirTambienSuejtos);
			if (!TValleEditorTools.IsPersistent(base.gameObject))
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		public void BorrarPiscinaDeMemoria(bool borrarTambienSuejtos)
		{
			throw new NotImplementedException("el systema actual no usa memoria de psicina de sujetos, solo de npcs");
		}
	}
}
