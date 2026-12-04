using System;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Estimulos
{
	[Serializable]
	public class EstimuloVisual : InteracionEstimulanteBasica
	{
		[Serializable]
		private struct DataVisual
		{
			public TipoDeEstimuloVisual tipoDeEstimuloVisual;

			public Vector puntoEstimulante;

			public bool outOfRange;
		}

		[SerializeField]
		private DataVisual m_DataVisual;

		public bool outOfRange => m_DataVisual.outOfRange;

		public float distancia => Vector3.Distance(puntoEstimulante, base.posicionGlobalDelEstimulo);

		public Vector3 direccionHaciaPosicionGlobalDelEstimulo => base.posicionGlobalDelEstimulo - puntoEstimulante;

		public float angleDesdePuntoVisual => Vector3.Angle(direccionHaciaPosicionGlobalDelEstimulo, -base.normalGlobalDelEstimulo);

		public Vector3 puntoEstimulante => m_DataVisual.puntoEstimulante.ObtenerVectorGlobal();

		public TipoDeEstimuloVisual tipoDeEstimuloVisual => m_DataVisual.tipoDeEstimuloVisual;

		public static void PoblarEstimuloDeObservador(EstimuloVisual emptyEstimulo, IParteDelCuerpoHumanoPrioridades EstimuladoPrioridades, bool enRango, AnimatorCharacter observadorMain, Component observadorSlave, MonoBehaviour observado, Transform boneObservado, Vector3 puntoVisualDeObservador, Vector3 direccionVisualDeObservador, Vector3? normalDePuntoSiendoVisto, Vector3 puntoSiendoVisto, ParteDelCuerpoHumano parteSiendoVista, Side sideSiendoVista, DireccionDeEstimulo direccion)
		{
			emptyEstimulo.tipoDeEstimulo = TipoDeEstimulo.visual;
			emptyEstimulo.m_DataVisual.outOfRange = !enRango;
			emptyEstimulo.side = sideSiendoVista;
			Component component;
			Transform transform;
			Transform transform2;
			if (observadorSlave == null)
			{
				component = (Component)(object)observadorMain;
				if ((bool)observadorMain.cameraAtadaTransform)
				{
					transform = observadorMain.cameraAtadaTransform;
					transform2 = observadorMain.bones.head.transform;
				}
				else
				{
					transform = observadorMain.bones.eyeL.transform;
					transform2 = observadorMain.bones.eyeR.transform;
				}
			}
			else
			{
				component = observadorSlave;
				transform = observadorSlave.transform;
				transform2 = null;
			}
			emptyEstimulo.DefinirReferencias(observado, EstimuladoPrioridades, component, transform, transform2);
			if (!normalDePuntoSiendoVisto.HasValue || normalDePuntoSiendoVisto.Value == Vector3.zero)
			{
				emptyEstimulo.DefinirTransformEstimuladoYVectoresDeEstimuloVisual(boneObservado, emptyEstimulo.transformEstimulante, -direccionVisualDeObservador, puntoSiendoVisto, puntoVisualDeObservador, null, emptyEstimulo.transformEstimulanteSegundario);
			}
			else
			{
				emptyEstimulo.DefinirTransformEstimuladoYVectoresDeEstimuloVisual(boneObservado, emptyEstimulo.transformEstimulante, normalDePuntoSiendoVisto.Value, puntoSiendoVisto, puntoVisualDeObservador, null, emptyEstimulo.transformEstimulanteSegundario);
			}
			emptyEstimulo.tipo = direccion;
			emptyEstimulo.AddParteEstimulada(parteSiendoVista);
		}

		public void SetTipoDeEstimuloVisual(TipoDeEstimuloVisual tipo)
		{
			m_DataVisual.tipoDeEstimuloVisual = tipo;
		}

		public void DefinirTransformEstimuladoYVectoresDeEstimuloVisual(Transform TransformEstimulado, Transform TransformEstimulante, Vector3 NormalGlobalDelEstimulo, Vector3 PosicionGlobalDelEstimulo, Vector3 puntoVisual, Transform TransformEstimuladoSegundario = null, Transform TransformEstimulanteSegundario = null)
		{
			DefinirTransformsYVectores(TransformEstimulado, NormalGlobalDelEstimulo, PosicionGlobalDelEstimulo, TransformEstimuladoSegundario);
			m_DataVisual.puntoEstimulante.Poblar(Vector.TipoDeVector.punto, puntoVisual, TransformEstimulante);
		}

		protected override bool ConvinableCon(InteracionEstimulanteBasica other)
		{
			if (!(other is EstimuloVisual estimuloVisual))
			{
				return false;
			}
			return estimuloVisual.m_DataVisual.tipoDeEstimuloVisual == m_DataVisual.tipoDeEstimuloVisual;
		}

		public Transform PuntoVisualTransform()
		{
			return m_DataVisual.puntoEstimulante.referencia;
		}

		public sealed override void Clear()
		{
			base.Clear();
			m_DataVisual.tipoDeEstimuloVisual = TipoDeEstimuloVisual.None;
			m_DataVisual.puntoEstimulante.Clear();
		}

		public sealed override void CopiarA(object resultado, bool convinarPartesEstimuladas)
		{
			base.CopiarA(resultado, convinarPartesEstimuladas);
			if (resultado is EstimuloVisual estimuloVisual)
			{
				estimuloVisual.m_DataVisual = m_DataVisual;
			}
		}
	}
}
