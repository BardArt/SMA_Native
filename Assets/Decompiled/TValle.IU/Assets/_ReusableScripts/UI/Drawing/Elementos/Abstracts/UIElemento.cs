using System;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public class UIElemento : AplicableCustomMonobehaviour, IUIElemento, IUIElementoSecondaryBindable
	{
		[ReadOnlyUI]
		[SerializeField]
		private Transform m_panelTransform;

		[ReadOnlyUI]
		[SerializeField]
		private SerializableType m_ModelSerializableType;

		[ReadOnlyUI]
		[SerializeField]
		private string m_model;

		[ReadOnlyUI]
		[SerializeField]
		private int m_modelItemIndex = -1;

		[NonSerialized]
		[Obsolete]
		public Graphic elmentoBase;

		[ReadOnlyUI]
		[SerializeField]
		private SerializableType m_secondaryModelType;

		[ReadOnlyUI]
		[SerializeField]
		private string m_secondaryModelName;

		[ReadOnlyUI]
		[SerializeField]
		private int m_secondaryModelIndex;

		private Func<object> m_secondaryModeloValueGetter;

		public virtual ScrollRect scrollRectUI => null;

		public virtual bool requiereFixDeScrollRect => true;

		public string modelName => m_model;

		public Type modelType => m_ModelSerializableType.type;

		public bool isBinded
		{
			get
			{
				if (!string.IsNullOrWhiteSpace(m_model))
				{
					return m_ModelSerializableType.type != null;
				}
				return false;
			}
		}

		public int modelItemIndex => m_modelItemIndex;

		public bool isSecondaryBinded
		{
			get
			{
				if (!string.IsNullOrWhiteSpace(m_secondaryModelName))
				{
					return m_secondaryModelType.type != null;
				}
				return false;
			}
		}

		public Type secondaryModelType => m_secondaryModelType.type;

		public string secondaryModelName => m_secondaryModelName;

		public int secondaryModelIndex => m_secondaryModelIndex;

		public Func<object> secondaryModeloValueGetter => m_secondaryModeloValueGetter;

		public Transform panelTransform => m_panelTransform;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public virtual void Bind(string modeloName, Type modeloType, bool isListItem)
		{
			if (modeloType == null)
			{
				throw new ArgumentNullException("modeloType", "modeloType null reference.");
			}
			if (string.IsNullOrWhiteSpace(modeloName))
			{
				throw new ArgumentNullException("modeloName", "modeloName null reference.");
			}
			m_ModelSerializableType.type = modeloType;
			if (isListItem)
			{
				ModeloConIndex modeloConIndex = null;
				try
				{
					modeloConIndex = JsonUtility.FromJson<ModeloConIndex>(modeloName);
				}
				catch (Exception exception)
				{
					base.name = modeloName;
					m_model = modeloName;
					Debug.LogException(exception, this);
				}
				if (modeloConIndex != null)
				{
					base.name = modeloConIndex.modeloName + "->" + modeloConIndex.index;
					m_model = modeloConIndex.modeloName;
					m_modelItemIndex = modeloConIndex.index;
				}
			}
			else
			{
				base.name = modeloName;
				m_model = modeloName;
			}
		}

		public void SecondaryBind(string ModeloName, Type ModeloType, int ModeloIndex, Func<object> ModeloValueGetter)
		{
			m_secondaryModelType.type = ModeloType;
			m_secondaryModelName = ModeloName;
			m_secondaryModelIndex = ModeloIndex;
			m_secondaryModeloValueGetter = ModeloValueGetter;
		}

		public void AddedTo(Transform PanelTransform)
		{
			m_panelTransform = PanelTransform;
		}

		string IUIElemento.name => base.name;

		Transform IUIElemento.transform => base.transform;
	}
}
