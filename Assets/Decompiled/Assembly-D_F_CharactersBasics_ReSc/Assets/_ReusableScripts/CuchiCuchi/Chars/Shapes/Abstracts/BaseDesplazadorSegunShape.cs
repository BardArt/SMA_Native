using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Shapes.Abstracts
{
	public abstract class BaseDesplazadorSegunShape : AplicableBehaviour
	{
		public abstract class DesplazamientoInfo
		{
			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMainSkins), "fieldsEditor")]
			private string m_skin;

			public float desplazamientoX;

			public float desplazamientoY;

			public float desplazamientoZ;

			private ShapeKey m_shape;

			private SkinnedMeshRenderer m_renderer;

			public abstract string normbreDeShape { get; }

			public bool isValid
			{
				get
				{
					if (m_renderer != null)
					{
						return !string.IsNullOrEmpty(normbreDeShape);
					}
					return false;
				}
			}

			public void Init(Animator anim)
			{
				if (anim == null)
				{
					throw new ArgumentNullException("anim", "anim null reference.");
				}
				Transform transform = anim.transform.FindDeepChild(MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(m_skin));
				if (transform == null)
				{
					throw new NotSupportedException();
				}
				m_renderer = transform.GetComponent<SkinnedMeshRenderer>();
				if (m_renderer == null)
				{
					throw new NotSupportedException();
				}
				m_shape = new ShapeKey(normbreDeShape);
			}

			public void Actualizar(Transform target)
			{
				float valor = m_shape.GetValor(m_renderer);
				float num = MathfExtension.InverseLerpUnclamped(0f, 100f, valor);
				float num2 = desplazamientoX * num;
				float num3 = desplazamientoY * num;
				float num4 = desplazamientoZ * num;
				Vector3 localPosition = target.localPosition;
				localPosition.x += num2;
				localPosition.y += num3;
				localPosition.z += num4;
				target.localPosition = localPosition;
			}
		}

		[SerializeField]
		protected Vector3 m_defaultLocalPosition;

		public abstract IReadOnlyList<DesplazamientoInfo> desplazamientoInfo { get; }

		public abstract Transform target { get; }

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Init();
		}

		public void Init()
		{
			Character componentEnRoot = this.GetComponentEnRoot<Character>();
			m_defaultLocalPosition = target.localPosition;
			foreach (DesplazamientoInfo item in desplazamientoInfo)
			{
				item.Init(componentEnRoot.bodyAnimator);
				if (!item.isValid)
				{
					Debug.LogError("DesplazamientoInfo no es valida.");
				}
			}
		}

		public void Actualizar()
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			target.localPosition = m_defaultLocalPosition;
			for (int i = 0; i < this.desplazamientoInfo.Count; i++)
			{
				DesplazamientoInfo desplazamientoInfo = this.desplazamientoInfo[i];
				if (desplazamientoInfo.isValid)
				{
					desplazamientoInfo.Actualizar(target);
				}
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Reset Local Position",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Init();
		}
	}
}
