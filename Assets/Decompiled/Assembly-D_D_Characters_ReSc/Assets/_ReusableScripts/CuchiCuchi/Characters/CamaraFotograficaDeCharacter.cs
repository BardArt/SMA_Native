using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters
{
	[RequireComponent(typeof(Camera))]
	public class CamaraFotograficaDeCharacter : CustomMonobehaviour, IPertenecibleDeCharacter, ICamara, IDefinedProp
	{
		[SerializeField]
		private TipoDeProp m_TipoDeProp;

		[SerializeField]
		private Renderer m_screen;

		[SerializeField]
		private int m_MaterialIndex;

		[SerializeField]
		[ReadOnlyUI]
		private Material m_screenMaterialClone;

		[SerializeField]
		[ReadOnlyUI]
		private float m_screenDefaultEmision;

		private Camera m_Camera;

		public ICharacter inmediateOwner => CurrentMainCharacter<CurrentMainChar, MainChar>.current?.character;

		public Camera camara => m_Camera;

		TipoDeProp IDefinedProp.tipo => m_TipoDeProp;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Camera = GetComponent<Camera>();
			Material[] sharedMaterials = m_screen.sharedMaterials;
			Material material = sharedMaterials[m_MaterialIndex];
			m_screenDefaultEmision = material.GetFloat("_EmissiveIntensity");
			m_screenMaterialClone = Object.Instantiate(material);
			sharedMaterials[m_MaterialIndex] = m_screenMaterialClone;
			m_screen.sharedMaterials = sharedMaterials;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_screenMaterialClone.SetFloat("_EmissiveIntensity", Singleton<LucesEnEscena>.instance.modificableDeEmisionDeCamaraScreens.ModificarValor(m_screenDefaultEmision));
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Object.Destroy(m_screenMaterialClone);
		}
	}
}
