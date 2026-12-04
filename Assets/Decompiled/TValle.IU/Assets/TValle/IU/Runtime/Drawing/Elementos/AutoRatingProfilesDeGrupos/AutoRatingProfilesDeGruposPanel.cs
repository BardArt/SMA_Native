using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.TValle.IU.Runtime.Drawing.Elementos.AutoRatingProfilesDeGrupos
{
	public class AutoRatingProfilesDeGruposPanel : UIElemento, IUIPanel, IUIElemento, IUIPanelConControles, IUIPanelConTitulo
	{
		public delegate void GrupoChangedHandler(int grupoIndex, object grupo, object sender);

		[SerializeField]
		private Transform m_panelParaTitulo;

		[SerializeField]
		private Transform m_panelParaControles;

		[SerializeField]
		private Transform m_panelParaFields;

		[Tooltip("puede ser null")]
		[SerializeField]
		private Image m_panel;

		[SerializeField]
		private Button m_createBoton;

		public GrupoProfile grupoA;

		public GrupoProfile grupoB;

		public GrupoProfile grupoC;

		public GrupoProfile grupoD;

		public GrupoProfile grupoE;

		public GrupoProfile grupoF;

		public GrupoProfile grupoG;

		public GrupoProfile grupoH;

		public GrupoProfile grupoI;

		public GrupoProfile grupoJ;

		private Dictionary<string, IUIElemento> m_gruposBases = new Dictionary<string, IUIElemento>();

		public Scrollbar scrollbar => null;

		public IReadOnlyDictionary<string, IUIElemento> elementoPorModelo => m_gruposBases;

		public Image panel => m_panel;

		public Transform padreParaControles => m_panelParaControles;

		public Transform padreParaTitulos => m_panelParaTitulo;

		public int getParentCount => 1;

		public event Action<object> onCreate;

		public event GrupoChangedHandler onCambiar;

		public event GrupoChangedHandler onEditar;

		public event GrupoChangedHandler onRemover;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_panel == null)
			{
				m_panel = GetComponent<Image>();
			}
			if (m_panelParaTitulo == null)
			{
				throw new ArgumentNullException("m_panelParaTitulo", "m_panelParaTitulo null reference.");
			}
			if (m_panelParaControles == null)
			{
				throw new ArgumentNullException("m_panelParaControles", "m_panelParaControles null reference.");
			}
			if (m_panelParaFields == null)
			{
				throw new ArgumentNullException("m_panelParaFields", "m_panelParaFields null reference.");
			}
			if (grupoA == null)
			{
				throw new ArgumentNullException("grupoA", "grupoA null reference.");
			}
			if (grupoB == null)
			{
				throw new ArgumentNullException("grupoB", "grupoB null reference.");
			}
			if (grupoC == null)
			{
				throw new ArgumentNullException("grupoC", "grupoC null reference.");
			}
			if (grupoD == null)
			{
				throw new ArgumentNullException("grupoD", "grupoD null reference.");
			}
			if (grupoE == null)
			{
				throw new ArgumentNullException("grupoE", "grupoE null reference.");
			}
			if (grupoF == null)
			{
				throw new ArgumentNullException("grupoF", "grupoF null reference.");
			}
			if (grupoG == null)
			{
				throw new ArgumentNullException("grupoG", "grupoG null reference.");
			}
			if (grupoH == null)
			{
				throw new ArgumentNullException("grupoH", "grupoH null reference.");
			}
			if (grupoI == null)
			{
				throw new ArgumentNullException("grupoI", "grupoI null reference.");
			}
			if (grupoJ == null)
			{
				throw new ArgumentNullException("grupoJ", "grupoJ null reference.");
			}
			grupoA.Init(0);
			grupoB.Init(1);
			grupoC.Init(2);
			grupoD.Init(3);
			grupoE.Init(4);
			grupoF.Init(5);
			grupoG.Init(6);
			grupoH.Init(7);
			grupoI.Init(8);
			grupoJ.Init(9);
			m_gruposBases.Add("grupoA", grupoA);
			m_gruposBases.Add("grupoB", grupoB);
			m_gruposBases.Add("grupoC", grupoC);
			m_gruposBases.Add("grupoD", grupoD);
			m_gruposBases.Add("grupoE", grupoE);
			m_gruposBases.Add("grupoF", grupoF);
			m_gruposBases.Add("grupoG", grupoG);
			m_gruposBases.Add("grupoH", grupoH);
			m_gruposBases.Add("grupoI", grupoI);
			m_gruposBases.Add("grupoJ", grupoJ);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			SubscribeToGroups(grupoA);
			SubscribeToGroups(grupoB);
			SubscribeToGroups(grupoC);
			SubscribeToGroups(grupoD);
			SubscribeToGroups(grupoE);
			SubscribeToGroups(grupoF);
			SubscribeToGroups(grupoG);
			SubscribeToGroups(grupoH);
			SubscribeToGroups(grupoI);
			SubscribeToGroups(grupoJ);
			m_createBoton.onClick.AddListener(OnCrearClicked);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			UnSubscribeToGroups(grupoA);
			UnSubscribeToGroups(grupoB);
			UnSubscribeToGroups(grupoC);
			UnSubscribeToGroups(grupoD);
			UnSubscribeToGroups(grupoE);
			UnSubscribeToGroups(grupoF);
			UnSubscribeToGroups(grupoG);
			UnSubscribeToGroups(grupoH);
			UnSubscribeToGroups(grupoI);
			UnSubscribeToGroups(grupoJ);
			m_createBoton?.onClick.RemoveListener(OnCrearClicked);
		}

		private void SubscribeToGroups(GrupoProfile grupo)
		{
			grupo.onCambiar += Grupo_onCambiar;
			grupo.onEditar += Grupo_onEditar;
			grupo.onRemover += Grupo_onRemover;
		}

		private void UnSubscribeToGroups(GrupoProfile grupo)
		{
			if (grupo != null)
			{
				grupo.onCambiar -= Grupo_onCambiar;
				grupo.onEditar -= Grupo_onEditar;
				grupo.onRemover -= Grupo_onRemover;
			}
		}

		private void OnCrearClicked()
		{
			this.onCreate?.Invoke(this);
		}

		private void Grupo_onRemover(GrupoProfile obj)
		{
			this.onRemover?.Invoke(obj.index, obj, this);
		}

		private void Grupo_onEditar(GrupoProfile obj)
		{
			this.onEditar?.Invoke(obj.index, obj, this);
		}

		private void Grupo_onCambiar(GrupoProfile obj)
		{
			this.onCambiar?.Invoke(obj.index, obj, this);
		}

		public GrupoProfile GetGrupo(int index)
		{
			return index switch
			{
				0 => grupoA, 
				1 => grupoB, 
				2 => grupoC, 
				3 => grupoD, 
				4 => grupoE, 
				5 => grupoF, 
				6 => grupoG, 
				7 => grupoH, 
				8 => grupoI, 
				9 => grupoJ, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		public void AddElementos(IEnumerable<KeyValuePair<string, IUIElemento>> pares)
		{
			if (pares != null && pares.Count() > 0)
			{
				throw new NotSupportedException("este panel No es compatible con adiciones de elementos dinamicas");
			}
		}

		public void ReplaceElemento(IUIElemento elemento)
		{
			throw new NotSupportedException("este panel No es compatible con adiciones de elementos dinamicas");
		}

		public Transform GetParentPara(int index)
		{
			return m_panelParaFields;
		}

		public void AddElementOnAsyncMode(string model, IUIElemento element)
		{
			throw new NotSupportedException();
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
