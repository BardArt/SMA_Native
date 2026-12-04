using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos.Sonidos.Toques;
using Assets._ReusableScripts.Sonidos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins.Estimulos.Sonidos
{
	public static class RerpoductorHitSkinsTouchParaManyHelpler
	{
		public enum TipoDeHitSkinsDebug
		{
			normal,
			@virtual,
			emulada
		}

		public static void CancelInit(this ReproductorDeSonidos repro)
		{
			repro.SetAutoStart();
			repro.CancelInicializable();
		}

		public static bool TrySetEstimulables(this IReproductorDeSonidoDeToques repro, List<HitPartEnum> paraHitSkins, List<BodyPartEnum> paraEmulatedHitSkins, bool paraPadre)
		{
			if (paraHitSkins.Count == 0 && paraEmulatedHitSkins.Count == 0 && !paraPadre)
			{
				throw new InvalidOperationException();
			}
			Component component = repro as Component;
			List<IEstimulablePorToques> list = new List<IEstimulablePorToques>();
			if (!paraPadre)
			{
				List<IHitSkinEstimulablePorToques> list2 = new List<IHitSkinEstimulablePorToques>();
				component.GetComponentsEnRoot(includeInactive: false, list2);
				paraHitSkins.Distinct();
				for (int num = list2.Count - 1; num >= 0; num--)
				{
					IHitSkinEstimulablePorToques hitSkinEstimulablePorToques = list2[num];
					if (!paraHitSkins.Contains(hitSkinEstimulablePorToques.hitParte))
					{
						list2.RemoveAt(num);
					}
				}
				for (int i = 0; i < list2.Count; i++)
				{
					list.Add(list2[i]);
				}
				List<IEmulatedHitSkinEstimulablePorToques> list3 = new List<IEmulatedHitSkinEstimulablePorToques>();
				component.GetComponentsEnRoot(includeInactive: false, list3);
				paraEmulatedHitSkins.Distinct();
				for (int num2 = list3.Count - 1; num2 >= 0; num2--)
				{
					IEmulatedHitSkinEstimulablePorToques emulatedHitSkinEstimulablePorToques = list3[num2];
					if (!paraEmulatedHitSkins.Contains(emulatedHitSkinEstimulablePorToques.bodyPart))
					{
						list3.RemoveAt(num2);
					}
				}
				for (int j = 0; j < list3.Count; j++)
				{
					list.Add(list3[j]);
				}
			}
			else
			{
				IEstimulablePorToques componentInParent = component.GetComponentInParent<IEstimulablePorToques>();
				if (componentInParent != null)
				{
					list.Add(componentInParent);
				}
			}
			if (list.Count == 0)
			{
				return false;
			}
			repro.Init(list);
			return true;
		}

		public static void ForceEstimulablesOfGenericHitSkin(this IReproductorDeSonidoDeToques repro, List<HitPartEnum> paraHitSkins)
		{
			HitPartEnum hitParte = ((paraHitSkins.Count != 0) ? paraHitSkins.First() : HitPartEnum.torzo);
			Component component = repro as Component;
			Rigidbody componentInParent = component.GetComponentInParent<Rigidbody>();
			Transform transform = ((!(componentInParent == null)) ? componentInParent.transform : component.transform);
			GenericHitSkin genericHitSkin = transform.gameObject.AddComponent<GenericHitSkin>();
			genericHitSkin.Init(hitParte, transform, null);
			genericHitSkin.bodyPartEnum = BodyPartEnum.frente;
			repro.Init(genericHitSkin);
		}

		public static void ForceEstimulablesOfGenericVirtualHitSkin(this IReproductorDeSonidoDeToques repro, List<HitPartEnum> paraHitSkins)
		{
			HitPartEnum hitParte = ((paraHitSkins.Count != 0) ? paraHitSkins.First() : HitPartEnum.torzo);
			Component component = repro as Component;
			Rigidbody componentInParent = component.GetComponentInParent<Rigidbody>();
			Transform transform = ((!(componentInParent == null)) ? componentInParent.transform : component.transform);
			GenericVirtualHitSkin genericVirtualHitSkin = transform.gameObject.AddComponent<GenericVirtualHitSkin>();
			genericVirtualHitSkin.Init(hitParte, BodyPartEnum.frente, transform, null, Side.none);
			repro.Init(genericVirtualHitSkin);
		}

		public static void ForceEstimulablesOfGenericEmulatedHitSkin(this IReproductorDeSonidoDeToques repro, LayerMask layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			Component component = repro as Component;
			SphereCollider sphereCollider = component.GetComponentInParent<SphereCollider>();
			if (sphereCollider == null)
			{
				sphereCollider = component.transform.root.gameObject.AddComponent<SphereCollider>();
			}
			GenericProxyHitSkin genericProxyHitSkin = sphereCollider.gameObject.AddComponent<GenericProxyHitSkin>();
			genericProxyHitSkin.Init(sphereCollider, Side.none, BodyPartEnum.frente, component.transform, null, layerMask, queryTriggerInteraction);
			repro.Init(genericProxyHitSkin);
		}
	}
}
