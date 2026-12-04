using System;
using System.Collections;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.Spa
{
	[RequireComponent(typeof(Interaccion))]
	public class CamillaPoseTraslateHandJobInteractionsToGoto : CustomMonobehaviour
	{
		internal class IntersData
		{
			public InterData grabR;

			public InterData grabL;

			public InterData jobR;

			public InterData jobL;

			public IntersData(Interaccion Interaccion)
			{
				InteraccionAdderOnRange[] componentsInChildren = Interaccion.owner.character.GetComponentsInChildren<InteraccionAdderOnRange>(includeInactive: false);
				InteraccionAdderOnRange adder = componentsInChildren.First((InteraccionAdderOnRange ad) => ad.stringID == "tvalle.inter.HandJobGrabInMaleR");
				InteraccionAdderOnRange adder2 = componentsInChildren.First((InteraccionAdderOnRange ad) => ad.stringID == "tvalle.inter.HandJobGrabInMaleL");
				InteraccionAdderOnRange adder3 = componentsInChildren.First((InteraccionAdderOnRange ad) => ad.stringID == "tvalle.inter.HandJobInMaleR");
				InteraccionAdderOnRange adder4 = componentsInChildren.First((InteraccionAdderOnRange ad) => ad.stringID == "tvalle.inter.HandJobInMaleL");
				grabR = new InterData(adder);
				grabL = new InterData(adder2);
				jobR = new InterData(adder3);
				jobL = new InterData(adder4);
			}

			public void Restore()
			{
				grabR.Restore();
				grabL.Restore();
				jobR.Restore();
				jobL.Restore();
			}
		}

		internal class InterData
		{
			public InteraccionAdderOnRange adder;

			public Vector3 defaultLocalPosition;

			public Quaternion defaultLocalRotation;

			public InterData(InteraccionAdderOnRange Adder)
			{
				adder = Adder;
				defaultLocalPosition = Adder.toAdd.transform.localPosition;
				defaultLocalRotation = Adder.toAdd.transform.localRotation;
			}

			public void Restore()
			{
				adder.toAdd.transform.SetLocalPositionAndRotation(defaultLocalPosition, defaultLocalRotation);
			}
		}

		private Interaccion m_Interaccion;

		private GlobalUpdater.Corrutina m_Coroutine;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Interaccion = GetComponent<Interaccion>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Interaccion.comenzada += M_Interaccion_comenzada;
			m_Interaccion.terminada += M_Interaccion_terminada;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_Interaccion.comenzada -= M_Interaccion_comenzada;
			m_Interaccion.terminada -= M_Interaccion_terminada;
		}

		private void M_Interaccion_comenzada(Interaccion obj)
		{
			m_Coroutine?.Stop();
			IntersData intersData = new IntersData(obj);
			m_Coroutine = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, intersData, this, TranslateRutine(intersData), OnEnded_TranslateRutine);
		}

		private void M_Interaccion_terminada(Interaccion obj)
		{
			m_Coroutine?.Stop();
			m_Coroutine = null;
		}

		private IEnumerator TranslateRutine(IntersData data)
		{
			GoToScenaManager.GoTo GoTo = Singleton<GoToScenaManager>.instance.Obtener("GOTO.camillaHandJob");
			if (GoTo == null)
			{
				Debug.LogError("No se encontro handjob goto", this);
				yield break;
			}
			ManualCorrutina.TValleWaitForSeconds w = new ManualCorrutina.TValleWaitForSeconds(2f.Random(0.2f));
			while (true)
			{
				data.grabL.adder.toAdd.transform.SetPositionAndRotation(GoTo.transform.position, GoTo.transform.rotation);
				data.grabR.adder.toAdd.transform.SetPositionAndRotation(GoTo.transform.position, GoTo.transform.rotation);
				data.jobL.adder.toAdd.transform.SetPositionAndRotation(GoTo.transform.position, GoTo.transform.rotation);
				data.jobR.adder.toAdd.transform.SetPositionAndRotation(GoTo.transform.position, GoTo.transform.rotation);
				yield return w;
			}
		}

		private void OnEnded_TranslateRutine(IntersData estado, MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			estado.Restore();
		}
	}
}
