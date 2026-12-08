using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts.Updaters;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.CuchiCuchi.Skins.ArmaduresSkins;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;

namespace Assets.NewFeatures.ClothAutoClip
{
    public sealed class ClothAutoClipSystem : MonoBehaviour
    {
        private const string ShaderResourceName = "ClothAutoClip";
        private const int MaxLayerIndex = 4;

        private sealed class RendererEntry : IDisposable
        {
            public SkinnedMeshRenderer smr;
            public Skin skin;
            public PiezaDeRopaBase pieza;
            public ClothClipLayer layer;
            public BodyZoneFlags allowedBodyZones;
            public ClothMeshTopology topology;
            public GraphicsBuffer cachedVb;
            public bool vbConfigured;
            public Bounds lastWorldBounds;

            public void DisposeBuffer()
            {
                if (cachedVb != null)
                {
                    cachedVb.Dispose();
                    cachedVb = null;
                }
            }

            public void Dispose()
            {
                DisposeBuffer();
            }
        }

        private sealed class TrackedCharacter : IDisposable
        {
            public ArmatureSkins armature;
            public RendererEntry body;
            public readonly List<RendererEntry>[] layers = new List<RendererEntry>[MaxLayerIndex + 1];
            public readonly Dictionary<EntityId, RendererEntry> entryPool = new Dictionary<EntityId, RendererEntry>();
            public bool dirty = true;

            public TrackedCharacter(ArmatureSkins arm)
            {
                armature = arm;
                for (int i = 0; i <= MaxLayerIndex; i++)
                {
                    layers[i] = new List<RendererEntry>(4);
                }
            }

            public void Dispose()
            {
                foreach (KeyValuePair<EntityId, RendererEntry> kvp in entryPool)
                {
                    kvp.Value?.Dispose();
                }
                entryPool.Clear();
                body = null;
                for (int i = 0; i <= MaxLayerIndex; i++)
                {
                    layers[i].Clear();
                }
            }
        }

        private static ClothAutoClipSystem s_instance;

        private ComputeShader m_cs;
        private int m_kClearGrid;
        private int m_kInsertSamples;
        private int m_kQueryPushOut;
        private int m_kQueryTuckInner;
        private int m_kWeldCombine;
        private int m_kSmoothWeldDelta;
        private int m_kApplyDelta;

        private ClothAutoClipGrid m_grid;

        private readonly Dictionary<EntityId, TrackedCharacter> m_characters =
            new Dictionary<EntityId, TrackedCharacter>();
        private readonly List<EntityId> m_deadChars = new List<EntityId>(8);
        private readonly List<EntityId> m_staleEntries = new List<EntityId>(16);
        private readonly HashSet<EntityId> m_seenEntries = new HashSet<EntityId>();
        private readonly List<RendererEntry> m_activeLayerScratch = new List<RendererEntry>(8);
        private readonly List<RendererEntry> m_tuckOuterScratch = new List<RendererEntry>(8);
        private readonly List<RendererEntry> m_tuckInnerScratch = new List<RendererEntry>(8);

        private float m_nextScanTime;
        private int m_lastProcessedFrame = -1;
        private bool m_hooked;

        // Cached shader property IDs
        private static readonly int IdCellHead = Shader.PropertyToID("_CellHead");
        private static readonly int IdCounters = Shader.PropertyToID("_Counters");
        private static readonly int IdSamplePool = Shader.PropertyToID("_SamplePool");
        private static readonly int IdNodes = Shader.PropertyToID("_Nodes");
        private static readonly int IdVertexBuffer = Shader.PropertyToID("_VertexBuffer");
        private static readonly int IdSampleRefs = Shader.PropertyToID("_SampleRefs");
        private static readonly int IdVertexZones = Shader.PropertyToID("_VertexZones");
        private static readonly int IdVertexChordPad = Shader.PropertyToID("_VertexChordPad");
        private static readonly int IdVertToWeld = Shader.PropertyToID("_VertToWeld");
        private static readonly int IdWeldVertRange = Shader.PropertyToID("_WeldVertRange");
        private static readonly int IdWeldVertIndices = Shader.PropertyToID("_WeldVertIndices");
        private static readonly int IdWeldNeighborRange = Shader.PropertyToID("_WeldNeighborRange");
        private static readonly int IdWeldNeighborIndices = Shader.PropertyToID("_WeldNeighborIndices");
        private static readonly int IdRawDelta = Shader.PropertyToID("_RawDelta");
        private static readonly int IdWeldRaw = Shader.PropertyToID("_WeldRaw");
        private static readonly int IdWeldDeltaIn = Shader.PropertyToID("_WeldDeltaIn");
        private static readonly int IdWeldDeltaOut = Shader.PropertyToID("_WeldDeltaOut");

        private static readonly int IdToCharSpace = Shader.PropertyToID("_ToCharSpace");
        private static readonly int IdFromCharSpace = Shader.PropertyToID("_FromCharSpace");
        private static readonly int IdMaxNodes = Shader.PropertyToID("_MaxNodes");
        private static readonly int IdMaxSamples = Shader.PropertyToID("_MaxSamples");
        private static readonly int IdSampleRefCount = Shader.PropertyToID("_SampleRefCount");
        private static readonly int IdVertexCount = Shader.PropertyToID("_VertexCount");
        private static readonly int IdWeldCount = Shader.PropertyToID("_WeldCount");
        private static readonly int IdVertexStride = Shader.PropertyToID("_VertexStride");
        private static readonly int IdInsertLayer = Shader.PropertyToID("_InsertLayer");
        private static readonly int IdTargetLayer = Shader.PropertyToID("_TargetLayer");
        private static readonly int IdGarmentZoneMask = Shader.PropertyToID("_GarmentZoneMask");
        private static readonly int IdInsertZoneOverride = Shader.PropertyToID("_InsertZoneOverride");
        private static readonly int IdUseVertexZoneFilter = Shader.PropertyToID("_UseVertexZoneFilter");
        private static readonly int IdCellSize = Shader.PropertyToID("_CellSize");
        private static readonly int IdClipAabbMin = Shader.PropertyToID("_ClipAabbMin");
        private static readonly int IdClipAabbMax = Shader.PropertyToID("_ClipAabbMax");
        private static readonly int IdBaseClearance = Shader.PropertyToID("_BaseClearance");
        private static readonly int IdSameUpperClearance = Shader.PropertyToID("_SameUpperClearance");
        private static readonly int IdMinNormalDot = Shader.PropertyToID("_MinNormalDot");
        private static readonly int IdMaxPenetration = Shader.PropertyToID("_MaxPenetration");
        private static readonly int IdMaxPush = Shader.PropertyToID("_MaxPush");
        private static readonly int IdSearchRadius = Shader.PropertyToID("_SearchRadius");
        private static readonly int IdTuckMargin = Shader.PropertyToID("_TuckMargin");
        private static readonly int IdMaxTuckPenetration = Shader.PropertyToID("_MaxTuckPenetration");
        private static readonly int IdMaxTuck = Shader.PropertyToID("_MaxTuck");
        private static readonly int IdSmoothWeight = Shader.PropertyToID("_SmoothWeight");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            s_instance = null;
            ClothMeshTopology.ClearCache();
            ClothAutoClipConfig.TrackedCharacters = 0;
            ClothAutoClipConfig.LastFrameCharactersProcessed = 0;
            ClothAutoClipConfig.LastFrameGarmentsPushed = 0;
            ClothAutoClipConfig.LastFrameGarmentsTucked = 0;
            ClothAutoClipConfig.LastFrameBodiesTucked = 0;
            ClothAutoClipConfig.LastFrameBodyInserted = 0;
            ClothAutoClipConfig.LastNote = "reset";
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (s_instance != null)
            {
                return;
            }

            if (!SystemInfo.supportsComputeShaders)
            {
                ClothAutoClipConfig.LastNote = "compute shaders unsupported";
                return;
            }

            GameObject go = new GameObject("ClothAutoClipSystem");
            DontDestroyOnLoad(go);
            s_instance = go.AddComponent<ClothAutoClipSystem>();
        }

        public static void MarkAllDirty()
        {
            if (s_instance == null)
            {
                return;
            }

            foreach (KeyValuePair<EntityId, TrackedCharacter> kvp in s_instance.m_characters)
            {
                if (kvp.Value != null)
                {
                    kvp.Value.dirty = true;
                }
            }
        }

        private void Awake()
        {
            if (s_instance != null && s_instance != this)
            {
                Destroy(gameObject);
                return;
            }
            s_instance = this;

            if (!InitShader())
            {
                ClothAutoClipConfig.LastNote = "ClothAutoClip.compute missing or invalid";
                enabled = false;
                return;
            }

            m_grid = new ClothAutoClipGrid();
            ClothAutoClipConfig.LastNote = "ready";
        }

        private void ReappendCameraHook()
        {
            if (m_cs == null || !isActiveAndEnabled)
            {
                return;
            }

            if (m_hooked)
            {
                RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
                m_hooked = false;
            }

            // Stay at the END of beginCameraRendering so every VertExmotionUpdater
            // restores smr.rootBone BEFORE ClothAutoClip reads/writes GPU vertex buffers.
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
            m_hooked = true;
        }

        private void OnEnable()
        {
            ReappendCameraHook();
        }

        private void OnDisable()
        {
            if (m_hooked)
            {
                RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
                m_hooked = false;
            }

            ReleaseAllVertexBuffers();
        }

        private void OnDestroy()
        {
            if (m_hooked)
            {
                RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
                m_hooked = false;
            }

            foreach (KeyValuePair<EntityId, TrackedCharacter> kvp in m_characters)
            {
                UnsubscribeArmature(kvp.Value);
                kvp.Value?.Dispose();
            }
            m_characters.Clear();

            m_grid?.Dispose();
            m_grid = null;
            ClothMeshTopology.ClearCache();

            if (s_instance == this)
            {
                s_instance = null;
            }
        }

        private bool InitShader()
        {
            m_cs = Resources.Load<ComputeShader>(ShaderResourceName);
            if (m_cs == null)
            {
                return false;
            }

            if (!m_cs.HasKernel("ClearGrid") ||
                !m_cs.HasKernel("InsertSamples") ||
                !m_cs.HasKernel("QueryPushOut") ||
                !m_cs.HasKernel("QueryTuckInner") ||
                !m_cs.HasKernel("WeldCombine") ||
                !m_cs.HasKernel("SmoothWeldDelta") ||
                !m_cs.HasKernel("ApplyDelta"))
            {
                return false;
            }

            m_kClearGrid = m_cs.FindKernel("ClearGrid");
            m_kInsertSamples = m_cs.FindKernel("InsertSamples");
            m_kQueryPushOut = m_cs.FindKernel("QueryPushOut");
            m_kQueryTuckInner = m_cs.FindKernel("QueryTuckInner");
            m_kWeldCombine = m_cs.FindKernel("WeldCombine");
            m_kSmoothWeldDelta = m_cs.FindKernel("SmoothWeldDelta");
            m_kApplyDelta = m_cs.FindKernel("ApplyDelta");
            return true;
        }

        private void Update()
        {
            if (!ClothAutoClipConfig.Enabled)
            {
                return;
            }

            float now = Time.unscaledTime;
            if (now < m_nextScanTime)
            {
                return;
            }
            m_nextScanTime = now + Mathf.Max(0.15f, ClothAutoClipConfig.RescanIntervalSeconds);

            DiscoverCharacters();
        }

        private void DiscoverCharacters()
        {
            bool foundViaRoster = false;
            if (Singleton<CharacteresActivos>.IsInScene && Singleton<CharacteresActivos>.instance != null)
            {
                IReadOnlyList<ICharacterUnico> chars = Singleton<CharacteresActivos>.instance.characteres;
                if (chars != null)
                {
                    for (int i = 0; i < chars.Count; i++)
                    {
                        if (chars[i] is Component comp && comp != null && comp.gameObject.activeInHierarchy)
                        {
                            ArmatureSkins arm = comp.GetComponentInChildren<ArmatureSkins>(false);
                            if (arm != null)
                            {
                                foundViaRoster = true;
                                TryTrackArmature(arm);
                            }
                        }
                    }
                }
            }

            if (!foundViaRoster)
            {
                ArmatureSkins[] all = FindObjectsByType<ArmatureSkins>(FindObjectsInactive.Exclude);
                for (int i = 0; i < all.Length; i++)
                {
                    TryTrackArmature(all[i]);
                }
            }

            CleanDeadCharacters();
            ClothAutoClipConfig.TrackedCharacters = m_characters.Count;
        }

        private void TryTrackArmature(ArmatureSkins arm)
        {
            if (arm == null || !arm.gameObject.activeInHierarchy)
            {
                return;
            }

            if (!ClothAutoClipConfig.IncludeMaleCharacters && arm is ArmatureMaleSkinsClasificada)
            {
                return;
            }

            EntityId id = arm.GetEntityId();
            if (m_characters.ContainsKey(id))
            {
                return;
            }

            TrackedCharacter tc = new TrackedCharacter(arm);
            arm.skinAdded += OnArmatureSkinChanged;
            arm.skinRemoved += OnArmatureSkinChanged;
            arm.skinHidden += OnArmatureSkinChanged;
            arm.skinShowed += OnArmatureSkinChanged;
            m_characters.Add(id, tc);
            ReappendCameraHook();
        }

        private void UnsubscribeArmature(TrackedCharacter tc)
        {
            if (tc == null || tc.armature == null)
            {
                return;
            }

            tc.armature.skinAdded -= OnArmatureSkinChanged;
            tc.armature.skinRemoved -= OnArmatureSkinChanged;
            tc.armature.skinHidden -= OnArmatureSkinChanged;
            tc.armature.skinShowed -= OnArmatureSkinChanged;
        }

        private void OnArmatureSkinChanged(ArmatureSkins arm, Skin skin)
        {
            if (arm == null)
            {
                return;
            }

            if (m_characters.TryGetValue(arm.GetEntityId(), out TrackedCharacter tc) && tc != null)
            {
                tc.dirty = true;
            }
        }

        private void CleanDeadCharacters()
        {
            m_deadChars.Clear();
            foreach (KeyValuePair<EntityId, TrackedCharacter> kvp in m_characters)
            {
                TrackedCharacter tc = kvp.Value;
                if (tc == null || tc.armature == null)
                {
                    m_deadChars.Add(kvp.Key);
                }
            }

            for (int i = 0; i < m_deadChars.Count; i++)
            {
                EntityId key = m_deadChars[i];
                if (m_characters.TryGetValue(key, out TrackedCharacter tc))
                {
                    UnsubscribeArmature(tc);
                    tc?.Dispose();
                    m_characters.Remove(key);
                }
            }
            m_deadChars.Clear();
        }

        private void ReleaseAllVertexBuffers()
        {
            foreach (KeyValuePair<EntityId, TrackedCharacter> kvp in m_characters)
            {
                TrackedCharacter tc = kvp.Value;
                if (tc == null)
                {
                    continue;
                }

                foreach (KeyValuePair<EntityId, RendererEntry> entry in tc.entryPool)
                {
                    entry.Value?.DisposeBuffer();
                }
            }
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
        {
            if (!ClothAutoClipConfig.Enabled || m_cs == null || m_grid == null)
            {
                return;
            }

            if (camera == null || (camera.cameraType != CameraType.Game && camera.cameraType != CameraType.SceneView))
            {
                return;
            }

            int frame = Time.frameCount;
            if (m_lastProcessedFrame == frame)
            {
                return;
            }
            m_lastProcessedFrame = frame;

            if (m_characters.Count == 0)
            {
                DiscoverCharacters();
            }

            int charsProcessed = 0;
            int garmentsPushed = 0;
            int garmentsTucked = 0;
            int bodiesTucked = 0;
            int bodiesInserted = 0;

            Profiler.BeginSample("ClothAutoClip.Frame");
            try
            {
                foreach (KeyValuePair<EntityId, TrackedCharacter> kvp in m_characters)
                {
                    TrackedCharacter tc = kvp.Value;
                    if (tc == null || tc.armature == null || !tc.armature.gameObject.activeInHierarchy)
                    {
                        continue;
                    }

                    if (!ClothAutoClipConfig.IncludeMaleCharacters && tc.armature is ArmatureMaleSkinsClasificada)
                    {
                        continue;
                    }

                    if (tc.dirty)
                    {
                        RebuildCharacterRoster(tc);
                    }

                    if (ProcessCharacter(tc, ref bodiesInserted, ref garmentsPushed, ref garmentsTucked, ref bodiesTucked))
                    {
                        charsProcessed++;
                    }
                }
            }
            finally
            {
                Profiler.EndSample();
            }

            ClothAutoClipConfig.LastFrameCharactersProcessed = charsProcessed;
            ClothAutoClipConfig.LastFrameBodyInserted = bodiesInserted;
            ClothAutoClipConfig.LastFrameGarmentsPushed = garmentsPushed;
            ClothAutoClipConfig.LastFrameGarmentsTucked = garmentsTucked;
            ClothAutoClipConfig.LastFrameBodiesTucked = bodiesTucked;
        }

        private void RebuildCharacterRoster(TrackedCharacter tc)
        {
            tc.dirty = false;
            tc.body = null;
            for (int i = 0; i <= MaxLayerIndex; i++)
            {
                tc.layers[i].Clear();
            }

            m_seenEntries.Clear();

            ArmatureSkins arm = tc.armature;
            Skin bodySkin = FindBodySkin(arm);
            if (bodySkin != null && bodySkin.skinnedMeshRenderer != null)
            {
                RendererEntry bodyEntry = GetOrCreateEntry(tc, bodySkin.skinnedMeshRenderer, bodySkin, null, ClothClipLayer.Skin);
                if (bodyEntry != null)
                {
                    tc.body = bodyEntry;
                    tc.layers[0].Add(bodyEntry);
                    m_seenEntries.Add(bodyEntry.smr.GetEntityId());
                }
            }

            IReadOnlyList<Skin> addedSkins = arm.addedSkins;
            if (addedSkins != null)
            {
                for (int i = 0; i < addedSkins.Count; i++)
                {
                    if (!(addedSkins[i] is PiezaDeRopaBase pieza) || pieza == null)
                    {
                        continue;
                    }

                    SkinnedMeshRenderer smr = pieza.skinnedMeshRenderer;
                    if (smr == null || smr.sharedMesh == null)
                    {
                        continue;
                    }

                    ClothClipLayer layer = ClothLayerClassifier.ClassifyGarment(pieza);
                    if (layer <= ClothClipLayer.Skin || (int)layer > MaxLayerIndex)
                    {
                        continue;
                    }

                    RendererEntry entry = GetOrCreateEntry(tc, smr, pieza, pieza, layer);
                    if (entry != null)
                    {
                        tc.layers[(int)layer].Add(entry);
                        m_seenEntries.Add(smr.GetEntityId());
                    }
                }
            }

            m_staleEntries.Clear();
            foreach (KeyValuePair<EntityId, RendererEntry> kvp in tc.entryPool)
            {
                if (!m_seenEntries.Contains(kvp.Key))
                {
                    m_staleEntries.Add(kvp.Key);
                }
            }
            for (int i = 0; i < m_staleEntries.Count; i++)
            {
                EntityId key = m_staleEntries[i];
                if (tc.entryPool.TryGetValue(key, out RendererEntry dead))
                {
                    dead?.Dispose();
                    tc.entryPool.Remove(key);
                }
            }
            m_staleEntries.Clear();
            m_seenEntries.Clear();
            ReappendCameraHook();
        }

        private static Skin FindBodySkin(ArmatureSkins arm)
        {
            if (arm == null)
            {
                return null;
            }

            Skin main = arm.mainSkin;
            if (main != null && main.skinnedMeshRenderer != null)
            {
                return main;
            }

            IList<Skin> mains = arm.mainSkins;
            if (mains != null)
            {
                for (int i = 0; i < mains.Count; i++)
                {
                    Skin s = mains[i];
                    if (s != null && s.skinnedMeshRenderer != null &&
                        string.Equals(s.skinnedMeshRenderer.name, "CC_Base_Body", StringComparison.Ordinal))
                    {
                        return s;
                    }
                }
            }

            return null;
        }

        private RendererEntry GetOrCreateEntry(
            TrackedCharacter tc,
            SkinnedMeshRenderer smr,
            Skin skin,
            PiezaDeRopaBase pieza,
            ClothClipLayer layer)
        {
            EntityId id = smr.GetEntityId();
            if (!tc.entryPool.TryGetValue(id, out RendererEntry entry) || entry == null)
            {
                entry = new RendererEntry { smr = smr };
                tc.entryPool[id] = entry;
            }

            entry.skin = skin;
            entry.pieza = pieza;
            entry.layer = layer;

            bool needWeld = layer > ClothClipLayer.Skin || ClothAutoClipConfig.EnableBodyMicroTuck;
            ClothMeshTopology topo = ClothMeshTopology.GetOrBuild(smr, needWeld);
            if (topo == null || !topo.IsValid)
            {
                return null;
            }

            entry.topology = topo;
            entry.allowedBodyZones = layer > ClothClipLayer.Skin
                ? ClothLayerClassifier.GetAllowedBodyZones(pieza, topo.SkinnedZones)
                : BodyZoneFlags.All;

            if (!entry.vbConfigured)
            {
                smr.vertexBufferTarget |= GraphicsBuffer.Target.Raw;
                if ((layer > ClothClipLayer.Skin || ClothAutoClipConfig.EnableBodyMicroTuck) &&
                    smr.GetComponent<VertExmotionUpdater>() == null)
                {
                    smr.forceMatrixRecalculationPerRender = true;
                }
                entry.vbConfigured = true;
            }

            return entry;
        }

        private bool ProcessCharacter(
            TrackedCharacter tc,
            ref int bodiesInserted,
            ref int garmentsPushed,
            ref int garmentsTucked,
            ref int bodiesTucked)
        {
            RendererEntry body = tc.body;
            if (body == null || ClothLayerClassifier.IsExcludedRenderer(body.smr, body.skin))
            {
                return false;
            }

            Transform charSpaceTransform = GetBufferSpaceTransform(body.smr);
            if (charSpaceTransform == null)
            {
                return false;
            }

            Matrix4x4 charWorldToLocal = charSpaceTransform.worldToLocalMatrix;
            Matrix4x4 charLocalToWorld = charSpaceTransform.localToWorldMatrix;

            int visibleGarments = 0;
            int highestActiveLayer = 0;
            int estimatedSamples = body.topology != null ? body.topology.SampleCount : 0;

            Vector3 aabbMin = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
            Vector3 aabbMax = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
            bool hasValidBounds = false;

            for (int l = 1; l <= MaxLayerIndex; l++)
            {
                List<RendererEntry> list = tc.layers[l];
                for (int i = 0; i < list.Count; i++)
                {
                    RendererEntry g = list[i];
                    if (g == null || ClothLayerClassifier.IsExcludedRenderer(g.smr, g.skin))
                    {
                        continue;
                    }

                    // Skip off-screen garments (saves thousands of vertices on partially visible / off-screen chars)
                    if (!g.smr.isVisible)
                    {
                        g.DisposeBuffer();
                        continue;
                    }

                    if (g.topology == null || g.topology.VertexCount != g.smr.sharedMesh.vertexCount)
                    {
                        g.topology = ClothMeshTopology.GetOrBuild(g.smr, needWeldGraph: true);
                        if (g.topology == null || !g.topology.IsValid)
                        {
                            continue;
                        }
                    }

                    g.lastWorldBounds = g.smr.bounds;
                    visibleGarments++;
                    highestActiveLayer = l;
                    estimatedSamples += g.topology.SampleCount;

                    EncapsulateWorldBoundsInCharSpace(g.lastWorldBounds, charWorldToLocal, ref aabbMin, ref aabbMax, ref hasValidBounds);
                }
            }

            if (visibleGarments == 0)
            {
                return false;
            }

            if (body.topology == null ||
                body.topology.VertexCount != body.smr.sharedMesh.vertexCount ||
                (ClothAutoClipConfig.EnableBodyMicroTuck && body.topology.VertToWeldBuffer == null))
            {
                body.topology = ClothMeshTopology.GetOrBuild(body.smr, needWeldGraph: ClothAutoClipConfig.EnableBodyMicroTuck);
                if (body.topology == null || !body.topology.IsValid)
                {
                    return false;
                }
            }

            if (!AcquireVertexBuffer(body))
            {
                return false;
            }

            if (!hasValidBounds)
            {
                aabbMin = new Vector3(-10f, -10f, -10f);
                aabbMax = new Vector3(10f, 10f, 10f);
            }
            else
            {
                float pad = Mathf.Max(0.02f, ClothAutoClipConfig.GarmentAabbPadding);
                Vector3 padVec = new Vector3(pad, pad, pad);
                aabbMin -= padVec;
                aabbMax += padVec;
            }

            m_grid.EnsureSampleCapacity(estimatedSamples);

            // =========================================================================
            // STAGE 1: Outward Push Cascade (0 -> 1 -> 2 -> 3 -> 4)
            // Uniform ~5.5mm surface samples (1 cell per sample) + 2x2x2 point-plane query.
            // =========================================================================
            ClearGrid();

            InsertRendererSamples(body, 0u, charWorldToLocal, aabbMin, aabbMax, zoneOverride: 0u);
            bodiesInserted++;

            for (int l = 1; l <= highestActiveLayer; l++)
            {
                List<RendererEntry> layerList = tc.layers[l];
                if (layerList.Count == 0)
                {
                    continue;
                }

                m_activeLayerScratch.Clear();
                for (int i = 0; i < layerList.Count; i++)
                {
                    RendererEntry g = layerList[i];
                    if (g == null || !g.smr.isVisible || ClothLayerClassifier.IsExcludedRenderer(g.smr, g.skin) || g.topology == null)
                    {
                        continue;
                    }

                    if (!AcquireVertexBuffer(g))
                    {
                        continue;
                    }

                    m_activeLayerScratch.Add(g);
                }

                if (m_activeLayerScratch.Count == 0)
                {
                    continue;
                }

                float baseClearance = ClothAutoClipConfig.GetClearanceForLayer((ClothClipLayer)l);
                for (int i = 0; i < m_activeLayerScratch.Count; i++)
                {
                    RendererEntry g = m_activeLayerScratch[i];
                    ResolveGarmentPushOut(g, (uint)l, baseClearance, charWorldToLocal, charLocalToWorld);
                    garmentsPushed++;
                }

                if (l < highestActiveLayer)
                {
                    for (int i = 0; i < m_activeLayerScratch.Count; i++)
                    {
                        InsertRendererSamples(m_activeLayerScratch[i], (uint)l, charWorldToLocal, aabbMin, aabbMax, zoneOverride: 0u);
                    }
                }
            }

            // =========================================================================
            // STAGE 2a: Reverse Inner-Layer Micro-Tuck (4 -> 3 -> 2 -> 1)
            // Only runs on inner garments whose world AABB actually overlaps an outer garment!
            // =========================================================================
            if (ClothAutoClipConfig.EnableInnerTuck && highestActiveLayer >= 2)
            {
                for (int outerLayer = highestActiveLayer; outerLayer >= 2; outerLayer--)
                {
                    m_tuckOuterScratch.Clear();
                    List<RendererEntry> outerList = tc.layers[outerLayer];
                    for (int i = 0; i < outerList.Count; i++)
                    {
                        RendererEntry o = outerList[i];
                        if (o != null && o.cachedVb != null && o.topology != null && o.smr.isVisible &&
                            !ClothLayerClassifier.IsExcludedRenderer(o.smr, o.skin))
                        {
                            m_tuckOuterScratch.Add(o);
                        }
                    }

                    if (m_tuckOuterScratch.Count == 0)
                    {
                        continue;
                    }

                    m_tuckInnerScratch.Clear();
                    for (int innerLayer = outerLayer - 1; innerLayer >= 1; innerLayer--)
                    {
                        List<RendererEntry> innerList = tc.layers[innerLayer];
                        for (int i = 0; i < innerList.Count; i++)
                        {
                            RendererEntry inner = innerList[i];
                            if (inner == null || inner.cachedVb == null || inner.topology == null || !inner.smr.isVisible ||
                                ClothLayerClassifier.IsExcludedRenderer(inner.smr, inner.skin))
                            {
                                continue;
                            }

                            if (OverlapsAny(inner.lastWorldBounds, m_tuckOuterScratch))
                            {
                                m_tuckInnerScratch.Add(inner);
                            }
                        }
                    }

                    if (m_tuckInnerScratch.Count == 0)
                    {
                        continue;
                    }

                    // Compute tight AABB of this outer layer for fast early-out
                    Vector3 outerMin = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
                    Vector3 outerMax = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
                    bool outerValid = false;

                    ClearGrid();
                    for (int i = 0; i < m_tuckOuterScratch.Count; i++)
                    {
                        RendererEntry o = m_tuckOuterScratch[i];
                        EncapsulateWorldBoundsInCharSpace(o.lastWorldBounds, charWorldToLocal, ref outerMin, ref outerMax, ref outerValid);
                        InsertRendererSamples(o, (uint)outerLayer, charWorldToLocal, aabbMin, aabbMax, zoneOverride: 0u);
                    }

                    if (!outerValid)
                    {
                        outerMin = aabbMin;
                        outerMax = aabbMax;
                    }
                    else
                    {
                        Vector3 pVec = new Vector3(0.03f, 0.03f, 0.03f);
                        outerMin -= pVec;
                        outerMax += pVec;
                    }

                    for (int i = 0; i < m_tuckInnerScratch.Count; i++)
                    {
                        ResolveGarmentTuckInner(m_tuckInnerScratch[i], charWorldToLocal, charLocalToWorld, outerMin, outerMax, isBodyPass: false);
                        garmentsTucked++;
                    }
                }
            }

            // =========================================================================
            // STAGE 2b: Soft Body Micro-Tuck (Layer 0 skin vs Layer 2..4 garment samples)
            // Tight AABB early-out + zone filter + open-hem guard.
            // =========================================================================
            if (ClothAutoClipConfig.EnableBodyMicroTuck &&
                body.smr.isVisible &&
                body.topology.VertToWeldBuffer != null &&
                body.topology.VertexZonesBuffer != null &&
                highestActiveLayer >= 2)
            {
                m_tuckOuterScratch.Clear();
                Vector3 tightMin = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
                Vector3 tightMax = new Vector3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity);
                bool tightValid = false;

                for (int l = 2; l <= highestActiveLayer; l++)
                {
                    List<RendererEntry> list = tc.layers[l];
                    for (int i = 0; i < list.Count; i++)
                    {
                        RendererEntry g = list[i];
                        if (g != null && g.cachedVb != null && g.topology != null && g.smr.isVisible &&
                            !ClothLayerClassifier.IsExcludedRenderer(g.smr, g.skin))
                        {
                            m_tuckOuterScratch.Add(g);
                            EncapsulateWorldBoundsInCharSpace(g.lastWorldBounds, charWorldToLocal, ref tightMin, ref tightMax, ref tightValid);
                        }
                    }
                }

                if (m_tuckOuterScratch.Count > 0)
                {
                    if (!tightValid)
                    {
                        tightMin = aabbMin;
                        tightMax = aabbMax;
                    }
                    else
                    {
                        Vector3 pVec = new Vector3(0.03f, 0.03f, 0.03f);
                        tightMin -= pVec;
                        tightMax += pVec;
                    }

                    ClearGrid();
                    for (int i = 0; i < m_tuckOuterScratch.Count; i++)
                    {
                        RendererEntry g = m_tuckOuterScratch[i];
                        InsertRendererSamples(g, (uint)g.layer, charWorldToLocal, tightMin, tightMax, zoneOverride: (uint)g.allowedBodyZones);
                    }

                    ResolveGarmentTuckInner(body, charWorldToLocal, charLocalToWorld, tightMin, tightMax, isBodyPass: true);
                    bodiesTucked++;
                }
            }

            return true;
        }

        private static bool OverlapsAny(Bounds target, List<RendererEntry> candidates)
        {
            if (target.extents.sqrMagnitude < 1e-8f)
            {
                return true;
            }

            Bounds expanded = target;
            expanded.Expand(0.04f);
            for (int i = 0; i < candidates.Count; i++)
            {
                Bounds cb = candidates[i].lastWorldBounds;
                if (cb.extents.sqrMagnitude < 1e-8f || expanded.Intersects(cb))
                {
                    return true;
                }
            }
            return false;
        }

        private static Transform GetBufferSpaceTransform(SkinnedMeshRenderer smr)
        {
            if (smr == null)
            {
                return null;
            }
            return smr.rootBone != null ? smr.rootBone : smr.transform;
        }

        private static bool AcquireVertexBuffer(RendererEntry entry)
        {
            entry.DisposeBuffer();
            if (entry.smr == null || entry.smr.sharedMesh == null)
            {
                return false;
            }

            GraphicsBuffer vb = entry.smr.GetVertexBuffer();
            if (vb == null || vb.stride < 24)
            {
                vb?.Dispose();
                return false;
            }

            entry.cachedVb = vb;
            return true;
        }

        private static void EncapsulateWorldBoundsInCharSpace(
            Bounds worldBounds,
            Matrix4x4 charWorldToLocal,
            ref Vector3 aabbMin,
            ref Vector3 aabbMax,
            ref bool hasValid)
        {
            Vector3 ext = worldBounds.extents;
            if (ext.sqrMagnitude < 1e-8f)
            {
                return;
            }

            Vector3 c = worldBounds.center;
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int sy = -1; sy <= 1; sy += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        Vector3 corner = new Vector3(c.x + ext.x * sx, c.y + ext.y * sy, c.z + ext.z * sz);
                        Vector3 local = charWorldToLocal.MultiplyPoint3x4(corner);
                        aabbMin = Vector3.Min(aabbMin, local);
                        aabbMax = Vector3.Max(aabbMax, local);
                    }
                }
            }
            hasValid = true;
        }

        private void ClearGrid()
        {
            m_cs.SetBuffer(m_kClearGrid, IdCellHead, m_grid.CellHead);
            m_cs.SetBuffer(m_kClearGrid, IdCounters, m_grid.Counters);
            m_cs.Dispatch(m_kClearGrid, (ClothAutoClipGrid.GridSize + 255) / 256, 1, 1);
        }

        private void InsertRendererSamples(
            RendererEntry entry,
            uint layerIndex,
            Matrix4x4 charWorldToLocal,
            Vector3 aabbMin,
            Vector3 aabbMax,
            uint zoneOverride)
        {
            ClothMeshTopology topo = entry.topology;
            Transform space = GetBufferSpaceTransform(entry.smr);
            Matrix4x4 toChar = charWorldToLocal * space.localToWorldMatrix;

            m_cs.SetMatrix(IdToCharSpace, toChar);
            m_cs.SetInt(IdMaxSamples, m_grid.MaxSamples);
            m_cs.SetInt(IdMaxNodes, m_grid.MaxNodes);
            m_cs.SetInt(IdSampleRefCount, topo.SampleCount);
            m_cs.SetInt(IdVertexStride, entry.cachedVb.stride);
            m_cs.SetInt(IdInsertLayer, (int)layerIndex);
            m_cs.SetInt(IdInsertZoneOverride, (int)zoneOverride);
            m_cs.SetFloat(IdCellSize, Mathf.Max(0.01f, ClothAutoClipConfig.CellSize));
            m_cs.SetVector(IdClipAabbMin, aabbMin);
            m_cs.SetVector(IdClipAabbMax, aabbMax);

            m_cs.SetBuffer(m_kInsertSamples, IdVertexBuffer, entry.cachedVb);
            m_cs.SetBuffer(m_kInsertSamples, IdSampleRefs, topo.SampleRefsBuffer);
            m_cs.SetBuffer(m_kInsertSamples, IdCellHead, m_grid.CellHead);
            m_cs.SetBuffer(m_kInsertSamples, IdCounters, m_grid.Counters);
            m_cs.SetBuffer(m_kInsertSamples, IdSamplePool, m_grid.SamplePool);
            m_cs.SetBuffer(m_kInsertSamples, IdNodes, m_grid.Nodes);

            m_cs.Dispatch(m_kInsertSamples, (topo.SampleCount + 63) / 64, 1, 1);
        }

        private void ResolveGarmentPushOut(
            RendererEntry garment,
            uint targetLayer,
            float baseClearance,
            Matrix4x4 charWorldToLocal,
            Matrix4x4 charLocalToWorld)
        {
            ClothMeshTopology topo = garment.topology;
            int vCount = topo.VertexCount;
            int wCount = topo.WeldCount;
            m_grid.EnsureScratchCapacity(vCount, wCount);

            Transform space = GetBufferSpaceTransform(garment.smr);
            Matrix4x4 toChar = charWorldToLocal * space.localToWorldMatrix;
            Matrix4x4 fromChar = space.worldToLocalMatrix * charLocalToWorld;

            m_cs.SetMatrix(IdToCharSpace, toChar);
            m_cs.SetMatrix(IdFromCharSpace, fromChar);
            m_cs.SetInt(IdVertexCount, vCount);
            m_cs.SetInt(IdWeldCount, wCount);
            m_cs.SetInt(IdVertexStride, garment.cachedVb.stride);
            m_cs.SetInt(IdTargetLayer, (int)targetLayer);
            m_cs.SetInt(IdGarmentZoneMask, (int)garment.allowedBodyZones);
            m_cs.SetFloat(IdCellSize, Mathf.Max(0.01f, ClothAutoClipConfig.CellSize));
            m_cs.SetFloat(IdBaseClearance, Mathf.Max(0f, baseClearance));
            m_cs.SetFloat(IdSameUpperClearance, Mathf.Max(0f, ClothAutoClipConfig.ClothOverClothClearance));
            m_cs.SetFloat(IdMinNormalDot, ClothAutoClipConfig.MinNormalDot);
            m_cs.SetFloat(IdMaxPenetration, Mathf.Max(0.005f, ClothAutoClipConfig.MaxPenetration));
            m_cs.SetFloat(IdMaxPush, Mathf.Max(0.001f, ClothAutoClipConfig.MaxPush));
            m_cs.SetFloat(IdSearchRadius, Mathf.Max(0.005f, ClothAutoClipConfig.SearchRadius));

            m_cs.SetBuffer(m_kQueryPushOut, IdVertexBuffer, garment.cachedVb);
            m_cs.SetBuffer(m_kQueryPushOut, IdVertexChordPad, topo.VertexChordPadBuffer);
            m_cs.SetBuffer(m_kQueryPushOut, IdCellHead, m_grid.CellHead);
            m_cs.SetBuffer(m_kQueryPushOut, IdSamplePool, m_grid.SamplePool);
            m_cs.SetBuffer(m_kQueryPushOut, IdNodes, m_grid.Nodes);
            m_cs.SetBuffer(m_kQueryPushOut, IdRawDelta, m_grid.RawDelta);
            m_cs.Dispatch(m_kQueryPushOut, (vCount + 63) / 64, 1, 1);

            DispatchWeldSmoothApply(garment, topo, vCount, wCount, ClothAutoClipConfig.MaxPush);
        }

        private void ResolveGarmentTuckInner(
            RendererEntry innerGarment,
            Matrix4x4 charWorldToLocal,
            Matrix4x4 charLocalToWorld,
            Vector3 aabbMin,
            Vector3 aabbMax,
            bool isBodyPass)
        {
            ClothMeshTopology topo = innerGarment.topology;
            int vCount = topo.VertexCount;
            int wCount = topo.WeldCount;
            m_grid.EnsureScratchCapacity(vCount, wCount);

            Transform space = GetBufferSpaceTransform(innerGarment.smr);
            Matrix4x4 toChar = charWorldToLocal * space.localToWorldMatrix;
            Matrix4x4 fromChar = space.worldToLocalMatrix * charLocalToWorld;

            float minDot = isBodyPass ? ClothAutoClipConfig.BodyTuckMinNormalDot : ClothAutoClipConfig.TuckMinNormalDot;
            float searchR = isBodyPass ? ClothAutoClipConfig.BodyTuckSearchRadius : ClothAutoClipConfig.TuckSearchRadius;
            float margin = isBodyPass ? ClothAutoClipConfig.BodyTuckMargin : ClothAutoClipConfig.TuckMargin;
            float maxPen = isBodyPass ? ClothAutoClipConfig.MaxBodyTuckPenetration : ClothAutoClipConfig.MaxTuckPenetration;
            float maxTuck = isBodyPass ? ClothAutoClipConfig.MaxBodyTuck : ClothAutoClipConfig.MaxTuck;

            m_cs.SetMatrix(IdToCharSpace, toChar);
            m_cs.SetMatrix(IdFromCharSpace, fromChar);
            m_cs.SetInt(IdVertexCount, vCount);
            m_cs.SetInt(IdWeldCount, wCount);
            m_cs.SetInt(IdVertexStride, innerGarment.cachedVb.stride);
            m_cs.SetInt(IdUseVertexZoneFilter, isBodyPass ? 1 : 0);
            m_cs.SetFloat(IdCellSize, Mathf.Max(0.01f, ClothAutoClipConfig.CellSize));
            m_cs.SetVector(IdClipAabbMin, aabbMin);
            m_cs.SetVector(IdClipAabbMax, aabbMax);
            m_cs.SetFloat(IdMinNormalDot, minDot);
            m_cs.SetFloat(IdSearchRadius, Mathf.Max(0.005f, searchR));
            m_cs.SetFloat(IdTuckMargin, Mathf.Max(0.0005f, margin));
            m_cs.SetFloat(IdMaxTuckPenetration, Mathf.Max(0.005f, maxPen));
            m_cs.SetFloat(IdMaxTuck, Mathf.Max(0.001f, maxTuck));
            m_cs.SetFloat(IdMaxPush, Mathf.Max(0.001f, maxTuck));

            m_cs.SetBuffer(m_kQueryTuckInner, IdVertexBuffer, innerGarment.cachedVb);
            m_cs.SetBuffer(m_kQueryTuckInner, IdVertexZones, topo.VertexZonesBuffer);
            m_cs.SetBuffer(m_kQueryTuckInner, IdCellHead, m_grid.CellHead);
            m_cs.SetBuffer(m_kQueryTuckInner, IdSamplePool, m_grid.SamplePool);
            m_cs.SetBuffer(m_kQueryTuckInner, IdNodes, m_grid.Nodes);
            m_cs.SetBuffer(m_kQueryTuckInner, IdRawDelta, m_grid.RawDelta);
            m_cs.Dispatch(m_kQueryTuckInner, (vCount + 63) / 64, 1, 1);

            DispatchWeldSmoothApply(innerGarment, topo, vCount, wCount, maxTuck);
        }

        private void DispatchWeldSmoothApply(
            RendererEntry garment,
            ClothMeshTopology topo,
            int vCount,
            int wCount,
            float maxClamp)
        {
            int wGroups = (wCount + 63) / 64;
            int vGroups = (vCount + 63) / 64;

            m_cs.SetBuffer(m_kWeldCombine, IdRawDelta, m_grid.RawDelta);
            m_cs.SetBuffer(m_kWeldCombine, IdWeldVertRange, topo.WeldVertRangeBuffer);
            m_cs.SetBuffer(m_kWeldCombine, IdWeldVertIndices, topo.WeldVertIndicesBuffer);
            m_cs.SetBuffer(m_kWeldCombine, IdWeldRaw, m_grid.WeldRaw);
            m_cs.SetBuffer(m_kWeldCombine, IdWeldDeltaOut, m_grid.WeldDeltaA);
            m_cs.Dispatch(m_kWeldCombine, wGroups, 1, 1);

            ComputeBuffer currentIn = m_grid.WeldDeltaA;
            ComputeBuffer currentOut = m_grid.WeldDeltaB;
            int smoothIters = Mathf.Clamp(ClothAutoClipConfig.SmoothIterations, 0, 4);
            m_cs.SetFloat(IdSmoothWeight, Mathf.Clamp01(ClothAutoClipConfig.SmoothWeight));
            m_cs.SetFloat(IdMaxPush, Mathf.Max(0.001f, maxClamp));

            for (int iter = 0; iter < smoothIters; iter++)
            {
                m_cs.SetBuffer(m_kSmoothWeldDelta, IdWeldDeltaIn, currentIn);
                m_cs.SetBuffer(m_kSmoothWeldDelta, IdWeldRaw, m_grid.WeldRaw);
                m_cs.SetBuffer(m_kSmoothWeldDelta, IdWeldNeighborRange, topo.WeldNeighborRangeBuffer);
                m_cs.SetBuffer(m_kSmoothWeldDelta, IdWeldNeighborIndices, topo.WeldNeighborIndicesBuffer);
                m_cs.SetBuffer(m_kSmoothWeldDelta, IdWeldDeltaOut, currentOut);
                m_cs.Dispatch(m_kSmoothWeldDelta, wGroups, 1, 1);

                ComputeBuffer swap = currentIn;
                currentIn = currentOut;
                currentOut = swap;
            }

            m_cs.SetBuffer(m_kApplyDelta, IdVertexBuffer, garment.cachedVb);
            m_cs.SetBuffer(m_kApplyDelta, IdVertToWeld, topo.VertToWeldBuffer);
            m_cs.SetBuffer(m_kApplyDelta, IdWeldDeltaIn, currentIn);
            m_cs.Dispatch(m_kApplyDelta, vGroups, 1, 1);
        }
    }
}
