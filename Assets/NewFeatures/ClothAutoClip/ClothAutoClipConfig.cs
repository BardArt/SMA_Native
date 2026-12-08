using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Ropa;

namespace Assets.NewFeatures.ClothAutoClip
{
    public enum ClothClipLayer
    {
        Excluded = -1,
        Skin = 0,
        Accessory = 1,
        Underwear = 2,
        Clothing = 3,
        Outerwear = 4
    }

    [Flags]
    public enum BodyZoneFlags : uint
    {
        None = 0u,
        Torso = 1u << 0,
        Legs = 1u << 1,
        Arms = 1u << 2,
        Hands = 1u << 3,
        Feet = 1u << 4,
        Head = 1u << 5,
        All = 0x3Fu
    }

    public static class ClothAutoClipConfig
    {
        public static bool Enabled = true;

        /// <summary>
        /// Runs a reverse micro-tuck pass (4 -> 3 -> 2 -> 1) after push-out so underwear (panties/bra)
        /// and arm-warmers/gloves/stockings never poke out through skirts, sweaters, or outerwear,
        /// while staying untouched under loose skirts.
        /// </summary>
        public static bool EnableInnerTuck = true;

        /// <summary>
        /// Gently compresses protruding soft body vertices (Layer 0, e.g. dense labia/glute/breast peaks
        /// poking through coarse underwear or clothing triangle centers) slightly behind tight garments.
        /// Respects BodyZoneFlags (never tucks hands/head) and open-hem guards (never affects legs under skirts).
        /// </summary>
        public static bool EnableBodyMicroTuck = true;

        /// <summary>
        /// Also resolves clothing clipping on male characters when they wear garments.
        /// </summary>
        public static bool IncludeMaleCharacters = true;

        /// <summary>
        /// Prevent hands/fingers from falsely pushing torso/leg garments (e.g. hand resting on skirt or hip).
        /// </summary>
        public static bool ExcludeHandsFromTorsoAndLegs = true;

        /// <summary>
        /// Prevent head/chin from falsely pushing torso/collar garments.
        /// </summary>
        public static bool ExcludeHeadFromTorso = true;

        /// <summary>
        /// Minimum clearance (meters) from Skin (0) for each clothing layer.
        /// Includes margin for Phong tessellation on CC_Base_Body and garments.
        /// </summary>
        public static float AccessoryClearance = 0.0018f;
        public static float UnderwearClearance = 0.0032f;
        public static float ClothingClearance = 0.0040f;
        public static float OuterwearClearance = 0.0038f;

        /// <summary>
        /// Minimum clearance (meters) when pushing a higher clothing layer over a lower clothing layer (e.g. skirt over panties).
        /// </summary>
        public static float ClothOverClothClearance = 0.0026f;

        /// <summary>
        /// Extra per-vertex chord padding = min(edgeLen^2 * ChordCurvatureFactor, MaxChordPad) to prevent flat triangle centers dipping into curved hips/glutes.
        /// </summary>
        public static float ChordCurvatureFactor = 1.6f;
        public static float MaxChordPad = 0.0030f;

        /// <summary>
        /// Spatial grid cell size (meters) for uniform 5.5mm surface samples.
        /// With 2x2x2 (8-cell) query, guaranteed search radius = 0.5 * CellSize = 1.8 cm,
        /// with at most ~40-80 samples per cell (zero truncation, zero jitter, < 0.2ms GPU).
        /// </summary>
        public static float CellSize = 0.036f;
        public static float SearchRadius = 0.018f;

        /// <summary>
        /// Minimum dot(N_cloth, N_inner) to accept a surface match.
        /// Rejects opposite legs, inner thighs, and far inner skirt walls when looking under a skirt.
        /// </summary>
        public static float MinNormalDot = 0.15f;

        /// <summary>
        /// Deepest inward penetration (meters) accepted for push-out before rejecting opposite walls.
        /// </summary>
        public static float MaxPenetration = 0.045f;

        /// <summary>
        /// Hard clamp on outward displacement per vertex (meters).
        /// </summary>
        public static float MaxPush = 0.035f;

        /// <summary>
        /// Reverse tuck-in margin (meters): poking inner garment vertices are placed this far inside the outer garment.
        /// </summary>
        public static float TuckMargin = 0.0020f;
        public static float TuckMinNormalDot = 0.20f;
        public static float TuckSearchRadius = 0.018f;
        public static float MaxTuckPenetration = 0.025f;
        public static float MaxTuck = 0.016f;

        /// <summary>
        /// Soft body micro-tuck parameters (Layer 0 vertices poking through coarse Layer 2/3 triangles).
        /// </summary>
        public static float BodyTuckMargin = 0.0022f;
        public static float BodyTuckMinNormalDot = 0.25f;
        public static float BodyTuckSearchRadius = 0.018f;
        public static float MaxBodyTuckPenetration = 0.025f;
        public static float MaxBodyTuck = 0.018f;

        /// <summary>
        /// Welded push-preserving Laplacian smoothing passes (0..4) and blend weight.
        /// </summary>
        public static int SmoothIterations = 1;
        public static float SmoothWeight = 0.55f;

        /// <summary>
        /// Padding (meters) added to combined garment bounds when culling body triangles inserted into the grid.
        /// </summary>
        public static float GarmentAabbPadding = 0.06f;

        /// <summary>
        /// Interval (seconds) for fallback scene scan for newly spawned characters.
        /// </summary>
        public static float RescanIntervalSeconds = 0.5f;

        /// <summary>
        /// Optional per-TipoDePrenda layer overrides.
        /// </summary>
        public static readonly Dictionary<MapaDeRopa.TipoDePrenda, ClothClipLayer> TipoOverrides =
            new Dictionary<MapaDeRopa.TipoDePrenda, ClothClipLayer>();

        /// <summary>
        /// Optional per-item ID (RopaData.stringId) layer overrides.
        /// </summary>
        public static readonly Dictionary<string, ClothClipLayer> ItemIdOverrides =
            new Dictionary<string, ClothClipLayer>(StringComparer.OrdinalIgnoreCase);

        // Runtime diagnostics (readable via unity command script eval / debugger)
        public static int TrackedCharacters { get; internal set; }
        public static int LastFrameCharactersProcessed { get; internal set; }
        public static int LastFrameGarmentsPushed { get; internal set; }
        public static int LastFrameGarmentsTucked { get; internal set; }
        public static int LastFrameBodiesTucked { get; internal set; }
        public static int LastFrameBodyInserted { get; internal set; }
        public static string LastNote { get; internal set; } = "not initialized";

        public static float GetClearanceForLayer(ClothClipLayer layer)
        {
            switch (layer)
            {
                case ClothClipLayer.Accessory:
                    return AccessoryClearance;
                case ClothClipLayer.Underwear:
                    return UnderwearClearance;
                case ClothClipLayer.Clothing:
                    return ClothingClearance;
                case ClothClipLayer.Outerwear:
                    return OuterwearClearance;
                default:
                    return UnderwearClearance;
            }
        }
    }
}
