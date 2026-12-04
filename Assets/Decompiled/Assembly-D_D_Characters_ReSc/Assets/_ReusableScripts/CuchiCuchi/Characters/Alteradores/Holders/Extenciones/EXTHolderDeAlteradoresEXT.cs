using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones
{
	public static class EXTHolderDeAlteradoresEXT
	{
		public static AlteradorDeScalaDeBone ProducirScala(HolderDeAlteradores holder, Animator anim, Side side, string nameBase, Func<Side, string> getter, Vector3 min, Vector3 max, bool ignorarScalaDeParent)
		{
			string name = getter(side);
			Transform boneTransform = anim.GetBoneTransform(name);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			return new AlteradorDeScalaDeBone(nameBase, holder, boneTransform, min, max)
			{
				ignorarScalaDeParent = ignorarScalaDeParent
			};
		}

		public static AlteradorDeScalaDeBone ProducirScala(HolderDeAlteradores holder, Animator anim, string nameBase, string namePri, Vector3 min, Vector3 max, bool applyOnEveryUpdate)
		{
			Transform boneTransform = anim.GetBoneTransform(namePri);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bonePRi", "bonePRi null reference.");
			}
			return new AlteradorDeScalaDeBone(nameBase, holder, boneTransform, min, max)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		public static AlteradorDeScalaDeBoneEnDobleAxis ProducirScalaEnDobleAxis(HolderDeAlteradores holder, Animator anim, string nameBase, string namePri, Axis aAxis, Axis bAxis, float aAxisMin, float aAxisMax, float bAxisMin, float bAxisMax, bool applyOnEveryUpdate)
		{
			Transform boneTransform = anim.GetBoneTransform(namePri);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bonePRi", "bonePRi null reference.");
			}
			return new AlteradorDeScalaDeBoneEnDobleAxis(nameBase, holder, boneTransform, aAxis, bAxis, aAxisMin, aAxisMax, bAxisMin, bAxisMax)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		public static AlteradorDeScalaDeBoneDual ProducirScalaDual(HolderDeAlteradores holder, Animator anim, Side side, string nameBase, Func<Side, string> getterPrimario, Func<Side, string> getterSegundario, Vector3 min, Vector3 max, Vector3 mods)
		{
			string name = getterPrimario(side);
			string name2 = getterSegundario(side);
			Transform boneTransform = anim.GetBoneTransform(name);
			Transform boneTransform2 = anim.GetBoneTransform(name2);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bonePRi", "bonePRi null reference.");
			}
			if (boneTransform2 == null)
			{
				throw new ArgumentNullException("boneSeg", "boneSeg null reference.");
			}
			return new AlteradorDeScalaDeBoneDual(nameBase, holder, boneTransform, boneTransform2, min, max, mods);
		}

		public static AlteradorDeScalaDeBoneDual ProducirScalaDual(HolderDeAlteradores holder, Animator anim, Side side, string nameBase, HumanBodyBones boneEnum, Func<Side, string> getterSegundario, Vector3 min, Vector3 max, Vector3 mods)
		{
			string name = getterSegundario(side);
			Transform boneTransform = anim.GetBoneTransform(boneEnum);
			Transform boneTransform2 = anim.GetBoneTransform(name);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bonePRi", "bonePRi null reference.");
			}
			if (boneTransform2 == null)
			{
				throw new ArgumentNullException("boneSeg", "boneSeg null reference.");
			}
			return new AlteradorDeScalaDeBoneDual(nameBase, holder, boneTransform, boneTransform2, min, max, mods);
		}

		public static AlteradorDePosicionLocalDeBone ProducirPositionLocal(HolderDeAlteradores holder, Animator anim, Side side, string nameBase, Func<Side, string> getter, Vector3 positive, Vector3 negative, bool applyOnEveryUpdate, bool invertirModX)
		{
			string name = getter(side);
			Transform boneTransform = anim.GetBoneTransform(name);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			return new AlteradorDePosicionLocalDeBone(nameBase, holder, boneTransform, positive, negative)
			{
				applyOnEveryUpdate = applyOnEveryUpdate,
				invertirX = invertirModX
			};
		}

		public static AlteradorDePosicionLocalDeBoneDual ProducirPositionLocalDual(HolderDeAlteradores holder, Animator anim, Side side, string nameBase, HumanBodyBones boneEnum, Func<Side, string> getterSegundario, Vector3 positive, Vector3 negative, bool applyOnEveryUpdate)
		{
			string name = getterSegundario(side);
			Transform boneTransform = anim.GetBoneTransform(name);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("boneSeg", "boneSeg null reference.");
			}
			Transform boneTransform2 = anim.GetBoneTransform(boneEnum);
			if (boneTransform2 == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			return new AlteradorDePosicionLocalDeBoneDual(nameBase, holder, boneTransform2, boneTransform, positive, negative)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		public static AlteradorDePosicionLocalEnAxisDeBoneDual ProducirLocalAxisDual(HolderDeAlteradores holder, Animator anim, Side side, string nameBase, HumanBodyBones boneEnum, Func<Side, string> getterSegundario, Axis axis, float positive, float negative, bool applyOnEveryUpdate)
		{
			string name = getterSegundario(side);
			Transform boneTransform = anim.GetBoneTransform(name);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("boneSeg", "boneSeg null reference.");
			}
			Transform boneTransform2 = anim.GetBoneTransform(boneEnum);
			if (boneTransform2 == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			return new AlteradorDePosicionLocalEnAxisDeBoneDual(nameBase, holder, boneTransform2, boneTransform, axis, positive, negative)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		public static AlteradorDePosicionLocalEnAxisDeBoneV2 ProducirLocalAxisV2(HolderDeAlteradores holder, Animator anim, string nameBase, HumanBodyBones boneEnum, Axis axis, float positive, float negative)
		{
			Transform boneTransform = anim.GetBoneTransform(boneEnum);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			return new AlteradorDePosicionLocalEnAxisDeBoneV2(nameBase, holder, boneTransform, axis, positive, negative);
		}

		public static AlteradorDePosicionLocalEnAxisDeBone ProducirLocalAxis(HolderDeAlteradores holder, Animator anim, string nameBase, HumanBodyBones boneEnum, Axis axis, float positive, float negative, bool applyOnEveryUpdate)
		{
			Transform boneTransform = anim.GetBoneTransform(boneEnum);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			return new AlteradorDePosicionLocalEnAxisDeBone(nameBase, holder, boneTransform, axis, positive, negative)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		[Obsolete]
		public static AlteradorDePosicionLocalEnAxisDeBoneMiltipleMaster ProducirDesplaLocalAxisMultiple(HolderDeAlteradores holder, Animator anim, Side side, string nameBase, Func<Side, string> getterMaster, Axis axis, float positive, float negative, bool applyOnEveryUpdate, bool invertAxis, params Func<Side, string>[] getters)
		{
			string name = getterMaster(side);
			Transform boneTransform = anim.GetBoneTransform(name);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			Transform[] array = new Transform[getters.Length];
			for (int i = 0; i < getters.Length; i++)
			{
				string name2 = getters[i](side);
				Transform boneTransform2 = anim.GetBoneTransform(name2);
				if (boneTransform2 == null)
				{
					throw new ArgumentNullException("b", "b null reference.");
				}
				array[i] = boneTransform2;
			}
			return new AlteradorDePosicionLocalEnAxisDeBoneMiltipleMaster(boneTransform, nameBase, holder, axis, positive, negative, array)
			{
				applyOnEveryUpdate = applyOnEveryUpdate,
				inverAxis = invertAxis
			};
		}

		public static AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2 ProducirDesplaLocalAxisMultipleV2(HolderDeAlteradores holder, Animator anim, Side side, string nameBase, Func<Side, string> getterMaster, Axis axis, float positive, float negative, bool applyOnEveryUpdate, bool invertAxis, Func<float> minValueGetter, Func<float> maxValueGetter, params Func<Side, string>[] getters)
		{
			string name = getterMaster(side);
			Transform boneTransform = anim.GetBoneTransform(name);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			Transform[] array = new Transform[getters.Length];
			for (int i = 0; i < getters.Length; i++)
			{
				string name2 = getters[i](side);
				Transform boneTransform2 = anim.GetBoneTransform(name2);
				if (boneTransform2 == null)
				{
					throw new ArgumentNullException("b", "b null reference.");
				}
				array[i] = boneTransform2;
			}
			AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2 obj = new AlteradorDePosicionLocalEnAxisDeBoneMiltipleMasterV2(boneTransform, nameBase, holder, axis, positive, negative, minValueGetter, maxValueGetter, array)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
			bool flag = (obj.inverAxisZ = invertAxis);
			bool inverAxisX = (obj.inverAxisY = flag);
			obj.inverAxisX = inverAxisX;
			return obj;
		}

		public static AlteradorDeRotacionLocalEnAxisDeBoneDual ProducirRotaLocalAxisDual(HolderDeAlteradores holder, Animator anim, Side side, string nameBase, Func<Side, string> getterPrimari, AxisPolarizado axisPrimari, float positiveAngle, float negativeAngle, Func<Side, string> getterSegundari, AxisPolarizado axisSegundari, bool applyOnEveryUpdate, bool invertAxis, Func<float> minValueGetter = null, Func<float> maxValueGetter = null)
		{
			string name = getterPrimari(side);
			Transform boneTransform = anim.GetBoneTransform(name);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			string name2 = getterSegundari(side);
			Transform boneTransform2 = anim.GetBoneTransform(name2);
			if (boneTransform2 == null)
			{
				throw new ArgumentNullException("boneSeg", "boneSeg null reference.");
			}
			AlteradorDeRotacionLocalEnAxisDeBoneDual alteradorDeRotacionLocalEnAxisDeBoneDual = new AlteradorDeRotacionLocalEnAxisDeBoneDual(nameBase, holder, boneTransform, axisPrimari, boneTransform2, axisSegundari, positiveAngle, negativeAngle, minValueGetter, maxValueGetter);
			alteradorDeRotacionLocalEnAxisDeBoneDual.applyOnEveryUpdate = applyOnEveryUpdate;
			if (invertAxis)
			{
				alteradorDeRotacionLocalEnAxisDeBoneDual.InvertAxis();
			}
			return alteradorDeRotacionLocalEnAxisDeBoneDual;
		}

		public static AlteradorDeRotacionLocalEnAxisDeBoneDualV2 ProducirRotaLocalAxisDualV2(HolderDeAlteradores holder, Animator anim, Side side, string nameBase, Func<Side, string> getterPrimari, AxisPolarizado axisPrimari, float positiveAngle, float negativeAngle, Func<Side, string> getterSegundari, AxisPolarizado axisSegundari, bool invertAngles, Func<float> minValueGetter = null, Func<float> maxValueGetter = null)
		{
			string name = getterPrimari(side);
			Transform boneTransform = anim.GetBoneTransform(name);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			string name2 = getterSegundari(side);
			Transform boneTransform2 = anim.GetBoneTransform(name2);
			if (boneTransform2 == null)
			{
				throw new ArgumentNullException("boneSeg", "boneSeg null reference.");
			}
			AlteradorDeRotacionLocalEnAxisDeBoneDualV2 alteradorDeRotacionLocalEnAxisDeBoneDualV = new AlteradorDeRotacionLocalEnAxisDeBoneDualV2(nameBase, holder, boneTransform, axisPrimari, boneTransform2, axisSegundari, positiveAngle, negativeAngle, minValueGetter, maxValueGetter);
			if (invertAngles)
			{
				alteradorDeRotacionLocalEnAxisDeBoneDualV.InverAngles();
			}
			return alteradorDeRotacionLocalEnAxisDeBoneDualV;
		}

		public static AlteradorDeRotacionLocalEnAxisDeBone ProducirRotaLocalAxis(HolderDeAlteradores holder, Animator anim, Side side, string nameBase, Func<Side, string> getterPrimari, AxisPolarizado axisPrimari, float positiveAngle, float negativeAngle, bool applyOnEveryUpdate, bool invertAxis)
		{
			return ProducirRotaLocalAxis(holder, anim, nameBase, getterPrimari(side), axisPrimari, positiveAngle, negativeAngle, applyOnEveryUpdate, invertAxis);
		}

		public static AlteradorDeRotacionLocalEnAxisDeBone ProducirRotaLocalAxis(HolderDeAlteradores holder, Animator anim, string nameBase, string boneName, AxisPolarizado axisPrimari, float positiveAngle, float negativeAngle, bool applyOnEveryUpdate, bool invertAxis)
		{
			Transform boneTransform = anim.GetBoneTransform(boneName);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			AlteradorDeRotacionLocalEnAxisDeBone alteradorDeRotacionLocalEnAxisDeBone = new AlteradorDeRotacionLocalEnAxisDeBone(nameBase, holder, boneTransform, axisPrimari, positiveAngle, negativeAngle);
			alteradorDeRotacionLocalEnAxisDeBone.applyOnEveryUpdate = applyOnEveryUpdate;
			if (invertAxis)
			{
				alteradorDeRotacionLocalEnAxisDeBone.InvertAxis();
			}
			return alteradorDeRotacionLocalEnAxisDeBone;
		}

		public static AlteradorGenericoSingle ProducirGenerico(HolderDeAlteradores holder, string nameBase, Action<float> setter, Func<float> defValueGetter, float minA, float maxA, bool applyOnEveryUpdate)
		{
			return new AlteradorGenericoSingle(nameBase, holder, setter, defValueGetter, minA, maxA)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		public static AlteradorGenericoDirectoSingle ProducirGenericoDirecto(HolderDeAlteradores holder, string nameBase, Action<float> setter, float defValueA, float maxA, bool applyOnEveryUpdate)
		{
			return new AlteradorGenericoDirectoSingle(nameBase, holder, setter, defValueA, maxA)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		public static AlteradorDePosicionLocalEnDosAxisDeBone ProducirPosicionLocalDosAxis(HolderDeAlteradores holder, Animator anim, string nameBase, string boneName, Axis axisA, Axis axisB, float positiveDisplaA, float negativeDisplaA, float positiveDisplaB, float negativeDisplaB, bool applyOnEveryUpdate)
		{
			Transform boneTransform = anim.GetBoneTransform(boneName);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			return new AlteradorDePosicionLocalEnDosAxisDeBone(nameBase, holder, boneTransform, axisA, axisB, positiveDisplaA, negativeDisplaA, positiveDisplaB, negativeDisplaB)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		public static AlteradorGenericoDual ProducirGenericoDual(HolderDeAlteradores holder, string nameBase, Action<float, float> setter, float defValueA, float minA, float maxA, float defValueB, float minB, float maxB, bool applyOnEveryUpdate)
		{
			return new AlteradorGenericoDual(nameBase, holder, setter, defValueA, minA, maxA, defValueB, minB, maxB)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		public static AlteradorDeShapeKey ProducirShapeKey(HolderDeAlteradores holder, string nameBase, string shapeKeyNameNegative, string shapeKeyNamePositive, bool applyOnEveryUpdate, params SkinnedMeshRenderer[] skins)
		{
			return new AlteradorDeShapeKey(nameBase, holder, shapeKeyNameNegative, shapeKeyNamePositive, 100f, 100f, skins)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		public static AlteradorDeShapeKey ProducirShapeKey(HolderDeAlteradores holder, string nameBase, string shapeKeyNameNegative, string shapeKeyNamePositive, bool applyOnEveryUpdate, float MaxPositiveValue, float MaxNegativeValue, params SkinnedMeshRenderer[] skins)
		{
			return new AlteradorDeShapeKey(nameBase, holder, shapeKeyNameNegative, shapeKeyNamePositive, MaxPositiveValue, MaxNegativeValue, skins)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		public static AlteradorDirectoDeShapeKey ProducirShapeKeyDirecto(HolderDeAlteradores holder, string nameBase, string shapeKeyName, bool applyOnEveryUpdate, params SkinnedMeshRenderer[] skins)
		{
			return new AlteradorDirectoDeShapeKey(nameBase, holder, shapeKeyName, 100f, skins)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		public static AlteradorDirectoDeShapeKey ProducirShapeKeyDirecto(HolderDeAlteradores holder, string nameBase, string shapeKeyName, bool applyOnEveryUpdate, float MaxValue, params SkinnedMeshRenderer[] skins)
		{
			return new AlteradorDirectoDeShapeKey(nameBase, holder, shapeKeyName, MaxValue, skins)
			{
				applyOnEveryUpdate = applyOnEveryUpdate
			};
		}

		public static AlteradorDeScalaDeBoneIndividual ProducirScalerIndividual(HolderDeAlteradores holder, Animator anim, Side side, string nameBase, Func<Side, string> getter, Vector3 min, Vector3 max)
		{
			string name = getter(side);
			Transform boneTransform = anim.GetBoneTransform(name);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			return new AlteradorDeScalaDeBoneIndividual(nameBase, holder, boneTransform, min, max);
		}
	}
}
