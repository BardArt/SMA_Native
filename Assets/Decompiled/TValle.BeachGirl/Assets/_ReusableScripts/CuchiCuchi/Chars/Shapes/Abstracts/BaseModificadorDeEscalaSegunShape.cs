using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Shapes.Abstracts
{
	public abstract class BaseModificadorDeEscalaSegunShape : CustomUpdatedMonobehaviourBase
	{
		public abstract class ModificacionInfo
		{
			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeMainSkins), "fieldsEditor")]
			private string m_skin;

			public float xChange = 1f;

			public float yChange = 1f;

			public float zChange = 1f;

			private ShapeKey m_shape;

			private SkinnedMeshRenderer m_renderer;

			private ModificadorDeFloat XModificador;

			private ModificadorDeFloat YModificador;

			private ModificadorDeFloat ZModificador;

			private ITransformScaleModificable m_modificable;

			public abstract string normbreDeShape { get; }

			public bool isValid
			{
				get
				{
					if (m_renderer != null && !string.IsNullOrEmpty(normbreDeShape))
					{
						return m_modificable != null;
					}
					return false;
				}
			}

			public void Init(Animator anim, ITransformScaleModificable modificable, BaseModificadorDeEscalaSegunShape holder)
			{
				if (holder == null)
				{
					throw new ArgumentNullException("holder", "holder null reference.");
				}
				if (anim == null)
				{
					throw new ArgumentNullException("anim", "anim null reference.");
				}
				Transform transform = anim.transform.FindDeepChild(MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(m_skin));
				if (transform == null)
				{
					throw new NotSupportedException();
				}
				if (modificable == null)
				{
					throw new ArgumentNullException("modificable", "modificable null reference.");
				}
				m_modificable = modificable;
				m_renderer = transform.GetComponent<SkinnedMeshRenderer>();
				if (m_renderer == null)
				{
					throw new NotSupportedException();
				}
				m_shape = new ShapeKey(normbreDeShape);
				XModificador = modificable.x.ObtenerModificadorNotNull(holder.name + normbreDeShape);
				YModificador = modificable.y.ObtenerModificadorNotNull(holder.name + normbreDeShape);
				ZModificador = modificable.z.ObtenerModificadorNotNull(holder.name + normbreDeShape);
			}

			public void Destroy()
			{
				XModificador?.TryRemoverDeOwner();
				YModificador?.TryRemoverDeOwner();
				ZModificador?.TryRemoverDeOwner();
			}

			public void Actualizar()
			{
				float valor = m_shape.GetValor(m_renderer);
				float t = MathfExtension.InverseLerpUnclamped(0f, 100f, valor);
				float num = Mathf.LerpUnclamped(1f, xChange, t);
				if (num == 0f)
				{
					num = 1E-05f;
				}
				float num2 = Mathf.LerpUnclamped(1f, yChange, t);
				if (num2 == 0f)
				{
					num2 = 1E-05f;
				}
				float num3 = Mathf.LerpUnclamped(1f, zChange, t);
				if (num3 == 0f)
				{
					num3 = 1E-05f;
				}
				XModificador.valor.valor = num;
				YModificador.valor.valor = num2;
				ZModificador.valor.valor = num3;
			}
		}

		public abstract IReadOnlyList<ModificacionInfo> infos { get; }

		public abstract ITransformScaleModificable modificable { get; }

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			ICharacter componentEnRoot = this.GetComponentEnRoot<ICharacter>();
			foreach (ModificacionInfo info in infos)
			{
				info.Init(componentEnRoot.bodyAnimator, modificable, this);
				if (!info.isValid)
				{
					Debug.LogError("ModificacionInfo no es valida.");
				}
			}
		}

		public void Actualizar()
		{
			for (int i = 0; i < infos.Count; i++)
			{
				ModificacionInfo modificacionInfo = infos[i];
				if (modificacionInfo.isValid)
				{
					modificacionInfo.Actualizar();
				}
			}
		}
	}
}
