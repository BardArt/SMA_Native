using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands.AI
{
	public class HandJobTouchInyector : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public struct Pedido
		{
			public Vector3 velocidadPhyscis;

			public Vector3 recorridoPosition;

			public Quaternion recoridoRotation;

			public ICharacter por;

			public HitSkin porHand;

			public ICharacter to;

			public Penetrador toPenetrator;
		}

		private HandJobController controller;

		[SerializeField]
		private List<Pedido> m_pedidos = new List<Pedido>();

		[SerializeField]
		private List<HitSkin.TouchedBy<TocanteObjeto>.SkinTouchStats> m_usados = new List<HitSkin.TouchedBy<TocanteObjeto>.SkinTouchStats>();

		private PoolDeInteraccionEstimulante<HitSkin.TouchedBy<TocanteObjeto>.SkinTouchStats> m_poolDeEstimulos = new PoolDeInteraccionEstimulante<HitSkin.TouchedBy<TocanteObjeto>.SkinTouchStats>();

		private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.onAI0;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.onAI1;

		public override int updateEvent2ExtraCalls => 1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			controller = this.GetComponentEnRoot<HandJobController>();
			if (controller == null)
			{
				throw new ArgumentNullException("controller", "controller null reference.");
			}
			m_PrioridadesDeObjetoEstimulado = this.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (m_PrioridadesDeObjetoEstimulado == null)
			{
				throw new ArgumentNullException("m_PrioridadesDeObjetoEstimulado", "m_PrioridadesDeObjetoEstimulado null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			controller.onJobHandlerUpdate += Controller_onJobHandlerUpdate;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (controller != null)
			{
				controller.onJobHandlerUpdate -= Controller_onJobHandlerUpdate;
			}
			RetornarTodoAPool();
			m_pedidos.Clear();
		}

		private void Controller_onJobHandlerUpdate(Vector3 velocidadPhyscis, Vector3 recorridoPosition, Quaternion recoridoRotation, float recorridoVelocidad, float recorridoWeigth, bool comenzando, bool terminando, bool terminada, ICharacter por, HitSkin porHand, ICharacter to, Penetrador toPenetrator)
		{
			if (!(comenzando || terminando || terminada))
			{
				m_pedidos.Add(new Pedido
				{
					velocidadPhyscis = velocidadPhyscis,
					recorridoPosition = recorridoPosition,
					recoridoRotation = recoridoRotation,
					por = por,
					porHand = porHand,
					to = to,
					toPenetrator = toPenetrator
				});
			}
		}

		public override void OnUpdateEvent1()
		{
			RetornarTodoAPool();
		}

		private void RetornarTodoAPool()
		{
			for (int i = 0; i < m_usados.Count; i++)
			{
				m_poolDeEstimulos.ReturnItem(m_usados[i]);
			}
			m_usados.Clear();
		}

		public override void OnUpdateEvent2()
		{
			if (GlobalUpdater.CurrentUserCallCount(base.updaterUser) == 2)
			{
				for (int num = m_pedidos.Count - 1; num >= 0; num--)
				{
					Pedido pedido = m_pedidos[num];
					PenisPart penisPart = pedido.toPenetrator.partesEnOrden[pedido.toPenetrator.partesEnOrden.Count - 1];
					TocanteObjeto component = penisPart.GetComponent<TocanteObjeto>();
					TocanteObjeto component2 = pedido.porHand.GetComponent<TocanteObjeto>();
					HitSkin.TouchedBy<TocanteObjeto>.SkinTouchStats item = m_poolDeEstimulos.GetItem();
					HitSkin.TouchedBy<TocanteObjeto>.SkinTouchStats item2 = m_poolDeEstimulos.GetItem();
					item2.DefinirReferencias(component, m_PrioridadesDeObjetoEstimulado, component2, pedido.porHand.boneTarget, null);
					item2.DefinirTransformsYVectores(penisPart.physicBone.transform, pedido.recoridoRotation * Vector3.forward, pedido.recorridoPosition);
					item.DefinirReferencias(component2, m_PrioridadesDeObjetoEstimulado, component, penisPart.physicBone.transform, null);
					item.DefinirTransformsYVectores(pedido.porHand.boneTarget, pedido.recoridoRotation * Vector3.forward, pedido.recorridoPosition);
					Side side = (item2.side = Side.none);
					item.side = side;
					item2.AddParteEstimulada(ParteDelCuerpoHumano.pene);
					item.AddParteEstimulada(ParteDelCuerpoHumano.manos);
					TipoDeEstimulo tipoDeEstimulo = (item2.tipoDeEstimulo = TipoDeEstimulo.tactil);
					item.tipoDeEstimulo = tipoDeEstimulo;
					item2.tipo = DireccionDeEstimulo.dada;
					item.tipo = DireccionDeEstimulo.recibida;
					item2.SetTipoDeEstimuloTactil(TipoDeEstimuloTactil.caricia);
					item.SetTipoDeEstimuloTactil(TipoDeEstimuloTactil.caricia);
					item2.SetTipoDeEstimuloTactil(TipoDeEstimuloTactilInvertido.handjob);
					item.SetTipoDeEstimuloTactil(TipoDeEstimuloTactilInvertido.None);
					float velocidadRelativaEmuladaMaxima = (item2.velocidadRelativaEmuladaMaxima = pedido.velocidadPhyscis.magnitude);
					item.velocidadRelativaEmuladaMaxima = velocidadRelativaEmuladaMaxima;
					velocidadRelativaEmuladaMaxima = (item2.velocidadRelativaEmuladaTotal = item2.velocidadRelativaEmuladaMaxima);
					item.velocidadRelativaEmuladaTotal = velocidadRelativaEmuladaMaxima;
					Vector3 velocidadEstimuladoEmulada = (item2.velocidadEstimuladoEmulada = pedido.velocidadPhyscis);
					item.velocidadEstimuladoEmulada = velocidadEstimuladoEmulada;
					velocidadEstimuladoEmulada = (item2.velocidadEstimulanteEmulada = pedido.velocidadPhyscis);
					item.velocidadEstimulanteEmulada = velocidadEstimuladoEmulada;
					velocidadEstimuladoEmulada = (item2.velocidadRelativaEmulada = pedido.velocidadPhyscis);
					item.velocidadRelativaEmulada = velocidadEstimuladoEmulada;
					velocidadEstimuladoEmulada = (item2.velocidadRelativaPhysics = pedido.velocidadPhyscis);
					item.velocidadRelativaPhysics = velocidadEstimuladoEmulada;
					velocidadRelativaEmuladaMaxima = (item2.velocidadRelativaPhysicsMagnitud = pedido.velocidadPhyscis.magnitude);
					item.velocidadRelativaPhysicsMagnitud = velocidadRelativaEmuladaMaxima;
					velocidadEstimuladoEmulada = (item2.impulsoPhysics = pedido.velocidadPhyscis);
					item.impulsoPhysics = velocidadEstimuladoEmulada;
					bool esDePhysicsEngine = (item2.esDePhysicsEngine = false);
					item.esDePhysicsEngine = esDePhysicsEngine;
					int cantidadDeContanctos = (item2.cantidadDeContanctos = 1);
					item.cantidadDeContanctos = cantidadDeContanctos;
					pedido.porHand.touchedByCharacteres.TryInyectar(pedido.to, component2, item2);
					pedido.porHand.touchedByCharacteres.TryInyectar(pedido.to, component, item);
					((IInteracionEstimulanteInversible)item2).SetAsInvertedCopy((IInteracionEstimulanteBasica)item);
					m_usados.Add(item2);
					m_usados.Add(item);
					m_pedidos.RemoveAt(num);
				}
			}
		}
	}
}
