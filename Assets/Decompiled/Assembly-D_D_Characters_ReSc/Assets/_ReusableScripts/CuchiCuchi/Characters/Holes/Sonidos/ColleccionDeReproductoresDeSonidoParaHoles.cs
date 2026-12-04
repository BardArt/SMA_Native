using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Holes.Sonidos;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Holes.Sonidos
{
	public class ColleccionDeReproductoresDeSonidoParaHoles : Singleton<ColleccionDeReproductoresDeSonidoParaHoles>
	{
		public ReporductorDeSonidosConstantesDeHolePenetracion holePenetracion;

		public ReporductorDeSonidosConstantesDeHolePenetracion bocaPenetracion;

		public SonidosGenericosSegunInputTrial semenLiberadoPorAno;

		public SonidosGenericosSegunInputSingle semenLiberadoPorVag;

		public SonidosGenericosSegunInputDual semenLiberadoPorPene;

		protected override void InitData(bool esEditorTime)
		{
			if (holePenetracion == null)
			{
				throw new ArgumentNullException("holePenetracion", "holePenetracion null reference.");
			}
			if (bocaPenetracion == null)
			{
				throw new ArgumentNullException("bocaPenetracion", "bocaPenetracion null reference.");
			}
			if (semenLiberadoPorAno == null)
			{
				throw new ArgumentNullException("semenLiberadoPorAno", "semenLiberadoPorAno null reference.");
			}
			if (semenLiberadoPorVag == null)
			{
				throw new ArgumentNullException("semenLiberadoPorVag", "semenLiberadoPorVag null reference.");
			}
			if (semenLiberadoPorPene == null)
			{
				throw new ArgumentNullException("semenLiberadoPorPene", "semenLiberadoPorPene null reference.");
			}
		}

		public static SonidosGenericosSegunInputDual AddToPenisLiberadorTip(Transform tip, int layer)
		{
			SonidoProductor componentNotNull = tip.GetComponentNotNull<SonidoProductor>();
			componentNotNull.textura = TexturaDeObjetoSonoro.skin;
			componentNotNull.forma = FormaDeObjetoSonoro.puntiaguda;
			SonidosGenericosSegunInputDual sonidosGenericosSegunInputDual = UnityEngine.Object.Instantiate(Singleton<ColleccionDeReproductoresDeSonidoParaHoles>.instance.semenLiberadoPorPene);
			sonidosGenericosSegunInputDual.productor = componentNotNull;
			sonidosGenericosSegunInputDual.transform.parent = tip;
			sonidosGenericosSegunInputDual.transform.localPosition = Vector3.zero;
			sonidosGenericosSegunInputDual.transform.localScale = Vector3.one;
			sonidosGenericosSegunInputDual.transform.localRotation = Quaternion.identity;
			if (sonidosGenericosSegunInputDual.isStared || sonidosGenericosSegunInputDual.isAwaken)
			{
				throw new NotSupportedException();
			}
			sonidosGenericosSegunInputDual.gameObject.layer = layer;
			sonidosGenericosSegunInputDual.enabled = true;
			sonidosGenericosSegunInputDual.gameObject.SetActive(value: false);
			sonidosGenericosSegunInputDual.gameObject.SetActive(value: true);
			sonidosGenericosSegunInputDual.transform.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = layer;
			});
			return sonidosGenericosSegunInputDual;
		}

		public static SonidosGenericosSegunInputDual AddToPenisLiberadorTip(Penetrador pene)
		{
			return AddToPenisLiberadorTip(pene.tipPhysics, pene.gameObject.layer);
		}
	}
}
