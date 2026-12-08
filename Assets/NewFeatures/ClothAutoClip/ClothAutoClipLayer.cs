using System;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets.NewFeatures.ClothAutoClip
{
    public static class ClothLayerClassifier
    {
        private static readonly string[] ExcludedExactNames =
        {
            "VagInternal",
            "AnusInternal",
            "Amigdalas",
            "CC_Base_Body.Cejas",
            "CC_Base_Scalp",
            "CC_Base_Pubes",
            "CC_Base_Eye",
            "CC_Base_EyeOcclusion",
            "CC_Base_TearLine",
            "CC_Base_Teeth",
            "CC_Base_Tongue",
            "HitAnim.Head"
        };

        public static bool IsExcludedRenderer(SkinnedMeshRenderer smr, Skin skin)
        {
            if (smr == null || smr.sharedMesh == null || !smr.enabled || !smr.gameObject.activeInHierarchy)
            {
                return true;
            }

            if (skin != null && (skin.skinMeshIsHidden || skin.hidden))
            {
                return true;
            }

            string name = smr.name;
            if (string.IsNullOrEmpty(name))
            {
                return true;
            }

            if (name.IndexOf(".Hit", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("Collider", StringComparison.OrdinalIgnoreCase) >= 0 ||
                name.IndexOf("HitSkin", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            for (int i = 0; i < ExcludedExactNames.Length; i++)
            {
                if (string.Equals(name, ExcludedExactNames[i], StringComparison.Ordinal))
                {
                    return true;
                }
            }

            // Exclude GPU strand hair meshes (handled separately so long hair sits above shirts/jackets)
            Material[] mats = smr.sharedMaterials;
            if (mats != null && mats.Length > 0 && mats[0] != null && mats[0].shader != null)
            {
                string shaderName = mats[0].shader.name;
                if (!string.IsNullOrEmpty(shaderName) &&
                    (shaderName.IndexOf("Hair", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     shaderName.IndexOf("Eye", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    return true;
                }
            }

            return false;
        }

        public static ClothClipLayer ClassifyGarment(PiezaDeRopaBase pieza)
        {
            if (pieza == null)
            {
                return ClothClipLayer.Excluded;
            }

            MapaDeRopa.RopaData data = pieza.dataDeRopa;
            if (data == null)
            {
                return ClothClipLayer.Excluded;
            }

            if (!string.IsNullOrEmpty(data.stringId) &&
                ClothAutoClipConfig.ItemIdOverrides.TryGetValue(data.stringId, out ClothClipLayer idOverride))
            {
                return idOverride;
            }

            if (ClothAutoClipConfig.TipoOverrides.TryGetValue(data.tipoDePrenda, out ClothClipLayer tipoOverride))
            {
                return tipoOverride;
            }

            switch (data.tipoDePrenda)
            {
                // Layer 1: Accessories, stockings/socks, and tight arm-sleeves/gloves (sit over skin, under tops/skirts/outerwear)
                case MapaDeRopa.TipoDePrenda.accessories:
                case MapaDeRopa.TipoDePrenda.socks:
                case MapaDeRopa.TipoDePrenda.underwearSuperiorAccessories:
                case MapaDeRopa.TipoDePrenda.underwearInferiorAccessories:
                    return ClothClipLayer.Accessory;

                // Gloves / mesh arm-warmers: sit under sweater sleeves (Layer 1) unless explicitly marked as coat/outerwear layer
                case MapaDeRopa.TipoDePrenda.gloves:
                    return data.layer >= RopaLayer.debajoDeAbrigo
                        ? ClothClipLayer.Outerwear
                        : ClothClipLayer.Accessory;

                // Layer 2: Underwear (panties, thongs, boyshorts, bras)
                case MapaDeRopa.TipoDePrenda.underwearInferior:
                case MapaDeRopa.TipoDePrenda.underwearSuperior:
                    return ClothClipLayer.Underwear;

                // Layer 3: Tops, bottoms, skirts, pants, shorts, dresses, swimsuits
                case MapaDeRopa.TipoDePrenda.inferior:
                case MapaDeRopa.TipoDePrenda.superior:
                case MapaDeRopa.TipoDePrenda.swimsuit:
                    return ClothClipLayer.Clothing;

                // Layer 4: Outerwear / outer surface layers (blazer, cardigan, shoes, hat)
                case MapaDeRopa.TipoDePrenda.superiorExterior:
                case MapaDeRopa.TipoDePrenda.shoes:
                case MapaDeRopa.TipoDePrenda.hat:
                    return ClothClipLayer.Outerwear;

                // Glasses sit on the nose/face with no body/clothing stacking conflict
                case MapaDeRopa.TipoDePrenda.glases:
                    return ClothClipLayer.Excluded;

                default:
                    return ClassifyFromRopaLayerFallback(data.layer);
            }
        }

        private static ClothClipLayer ClassifyFromRopaLayerFallback(RopaLayer layer)
        {
            switch (layer)
            {
                case RopaLayer.debajoDeRopaInterior:
                case RopaLayer.ropaInterior:
                    return ClothClipLayer.Underwear;
                case RopaLayer.debajoDeRopa:
                case RopaLayer.ropa:
                    return ClothClipLayer.Clothing;
                case RopaLayer.debajoDeAccesorios:
                case RopaLayer.accesorios:
                    return ClothClipLayer.Accessory;
                case RopaLayer.debajoDeAbrigo:
                case RopaLayer.abrigo:
                    return ClothClipLayer.Outerwear;
                default:
                    return ClothClipLayer.Clothing;
            }
        }

        public static BodyZoneFlags ClassifyBoneName(string boneName)
        {
            if (string.IsNullOrEmpty(boneName))
            {
                return BodyZoneFlags.Torso;
            }

            // Explicit pelvic / torso bones FIRST so names like DEF_Vag_Middle never match finger tokens ("Middle")
            if (ContainsOrdinalIgnoreCase(boneName, "Vag") ||
                ContainsOrdinalIgnoreCase(boneName, "Clit") ||
                ContainsOrdinalIgnoreCase(boneName, "Anus") ||
                ContainsOrdinalIgnoreCase(boneName, "Pelvis") ||
                ContainsOrdinalIgnoreCase(boneName, "Hip") ||
                ContainsOrdinalIgnoreCase(boneName, "Spine") ||
                ContainsOrdinalIgnoreCase(boneName, "Waist") ||
                ContainsOrdinalIgnoreCase(boneName, "Chest") ||
                ContainsOrdinalIgnoreCase(boneName, "Breast") ||
                ContainsOrdinalIgnoreCase(boneName, "Pecho") ||
                ContainsOrdinalIgnoreCase(boneName, "Seno") ||
                ContainsOrdinalIgnoreCase(boneName, "Teta") ||
                ContainsOrdinalIgnoreCase(boneName, "Nalga") ||
                ContainsOrdinalIgnoreCase(boneName, "Glute") ||
                ContainsOrdinalIgnoreCase(boneName, "Belly"))
            {
                return BodyZoneFlags.Torso;
            }

            // Hands & fingers (before arm checks)
            if (ContainsOrdinalIgnoreCase(boneName, "Hand") ||
                ContainsOrdinalIgnoreCase(boneName, "Thumb") ||
                ContainsOrdinalIgnoreCase(boneName, "Index") ||
                ContainsOrdinalIgnoreCase(boneName, "_Mid") ||
                ContainsOrdinalIgnoreCase(boneName, "Middle") ||
                ContainsOrdinalIgnoreCase(boneName, "_Ring") ||
                ContainsOrdinalIgnoreCase(boneName, "Pinky") ||
                ContainsOrdinalIgnoreCase(boneName, "Finger"))
            {
                return BodyZoneFlags.Hands;
            }

            // Head / face / neck
            if (ContainsOrdinalIgnoreCase(boneName, "Head") ||
                ContainsOrdinalIgnoreCase(boneName, "Neck") ||
                ContainsOrdinalIgnoreCase(boneName, "Jaw") ||
                ContainsOrdinalIgnoreCase(boneName, "Eye") ||
                ContainsOrdinalIgnoreCase(boneName, "Tongue") ||
                ContainsOrdinalIgnoreCase(boneName, "Teeth") ||
                ContainsOrdinalIgnoreCase(boneName, "Facial"))
            {
                return BodyZoneFlags.Head;
            }

            // Feet & toes
            if (ContainsOrdinalIgnoreCase(boneName, "Foot") ||
                ContainsOrdinalIgnoreCase(boneName, "Toe"))
            {
                return BodyZoneFlags.Feet;
            }

            // Arms
            if (ContainsOrdinalIgnoreCase(boneName, "Upperarm") ||
                ContainsOrdinalIgnoreCase(boneName, "Forearm") ||
                ContainsOrdinalIgnoreCase(boneName, "Clavicle") ||
                ContainsOrdinalIgnoreCase(boneName, "Shoulder") ||
                ContainsOrdinalIgnoreCase(boneName, "Arm"))
            {
                return BodyZoneFlags.Arms;
            }

            // Legs
            if (ContainsOrdinalIgnoreCase(boneName, "Thigh") ||
                ContainsOrdinalIgnoreCase(boneName, "Calf") ||
                ContainsOrdinalIgnoreCase(boneName, "Shin") ||
                ContainsOrdinalIgnoreCase(boneName, "Knee") ||
                ContainsOrdinalIgnoreCase(boneName, "Leg"))
            {
                return BodyZoneFlags.Legs;
            }

            return BodyZoneFlags.Torso;
        }

        public static BodyZoneFlags GetAllowedBodyZones(PiezaDeRopaBase pieza, BodyZoneFlags skinnedZones)
        {
            BodyZoneFlags fallback = BodyZoneFlags.None;
            MapaDeRopa.TipoDePrenda tipo = MapaDeRopa.TipoDePrenda.None;

            if (pieza != null && pieza.dataDeRopa != null)
            {
                tipo = pieza.dataDeRopa.tipoDePrenda;
                switch (tipo)
                {
                    case MapaDeRopa.TipoDePrenda.underwearInferior:
                    case MapaDeRopa.TipoDePrenda.underwearInferiorAccessories:
                    case MapaDeRopa.TipoDePrenda.inferior:
                        fallback = BodyZoneFlags.Torso | BodyZoneFlags.Legs;
                        break;
                    case MapaDeRopa.TipoDePrenda.underwearSuperior:
                    case MapaDeRopa.TipoDePrenda.underwearSuperiorAccessories:
                        fallback = BodyZoneFlags.Torso | BodyZoneFlags.Arms;
                        break;
                    case MapaDeRopa.TipoDePrenda.superior:
                    case MapaDeRopa.TipoDePrenda.superiorExterior:
                        fallback = BodyZoneFlags.Torso | BodyZoneFlags.Arms;
                        break;
                    case MapaDeRopa.TipoDePrenda.swimsuit:
                        fallback = BodyZoneFlags.Torso | BodyZoneFlags.Legs | BodyZoneFlags.Arms;
                        break;
                    case MapaDeRopa.TipoDePrenda.socks:
                        fallback = BodyZoneFlags.Legs | BodyZoneFlags.Feet;
                        break;
                    case MapaDeRopa.TipoDePrenda.shoes:
                        fallback = BodyZoneFlags.Feet | BodyZoneFlags.Legs;
                        break;
                    case MapaDeRopa.TipoDePrenda.gloves:
                        fallback = BodyZoneFlags.Hands | BodyZoneFlags.Arms;
                        break;
                    case MapaDeRopa.TipoDePrenda.hat:
                    case MapaDeRopa.TipoDePrenda.glases:
                        fallback = BodyZoneFlags.Head;
                        break;
                    default:
                        fallback = BodyZoneFlags.Torso | BodyZoneFlags.Legs | BodyZoneFlags.Arms;
                        break;
                }
            }

            BodyZoneFlags combined = skinnedZones | fallback;
            if (combined == BodyZoneFlags.None)
            {
                combined = BodyZoneFlags.Torso | BodyZoneFlags.Legs | BodyZoneFlags.Arms;
            }

            // Prevent hands/fingers resting on hips/skirts/chests from falsely pushing clothes outward
            if (ClothAutoClipConfig.ExcludeHandsFromTorsoAndLegs &&
                tipo != MapaDeRopa.TipoDePrenda.gloves &&
                tipo != MapaDeRopa.TipoDePrenda.accessories)
            {
                combined &= ~BodyZoneFlags.Hands;
            }

            // Prevent chin/face from falsely pushing collars/tops outward
            if (ClothAutoClipConfig.ExcludeHeadFromTorso &&
                tipo != MapaDeRopa.TipoDePrenda.hat &&
                tipo != MapaDeRopa.TipoDePrenda.glases &&
                tipo != MapaDeRopa.TipoDePrenda.accessories)
            {
                combined &= ~BodyZoneFlags.Head;
            }

            return combined;
        }

        private static bool ContainsOrdinalIgnoreCase(string source, string token)
        {
            return source.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
