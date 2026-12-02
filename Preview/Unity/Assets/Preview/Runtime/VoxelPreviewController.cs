using System;
using System.Collections.Generic;
using System.Globalization;
using Hero.Camera.Control;
using Hero.Voxel.Render.Runtime.Unity;
using UnityEngine;
using UnityEngine.UIElements;

namespace VoxelStore.Preview.Runtime
{
    public readonly struct VoxelPreviewSafeAreaInsets
    {
        public VoxelPreviewSafeAreaInsets(
            float left,
            float top,
            float right,
            float bottom)
        {
            Left = left;
            Top = top;
            Right = right;
            Bottom = bottom;
        }

        public float Left { get; }
        public float Top { get; }
        public float Right { get; }
        public float Bottom { get; }

        public static VoxelPreviewSafeAreaInsets Zero =>
            new VoxelPreviewSafeAreaInsets(
                0f,
                0f,
                0f,
                0f);
    }

    public enum VoxelPreviewMode : byte
    {
        Grid = 0,
        Focus = 1
    }

    public sealed class VoxelPreviewState
    {
        public VoxelPreviewMode Mode { get; internal set; } =
            VoxelPreviewMode.Grid;
        public string SelectedModelId { get; internal set; } =
            string.Empty;
        public bool ReferenceVisible { get; internal set; } = true;
    }

    public sealed class VoxelPreviewController :
        MonoBehaviour
    {
        public const string CatalogResourceName =
            "VoxelPreviewCatalog";

        [SerializeField] private VoxelRenderWorld _world;
        [SerializeField] private OrbitCameraControl _cameraControl;
        [SerializeField] private UIDocument _uiDocument;
        [SerializeField] private VoxelPreviewSpatialReference _spatialReference;
        [SerializeField] private VoxelPreviewGameStage _gameStage;
        [SerializeField] private PanelSettings _panelSettings;
        [SerializeField] private VisualTreeAsset _visualTreeAsset;

        private VoxelPreviewCatalog _catalog;
        private VoxelPreviewFocusNavigation _navigation;
        private VoxelPreviewFocusPresenter _focusPresenter;
        private VoxelPreviewGridPresenter _gridPresenter;
        private readonly VoxelPreviewState _state =
            new VoxelPreviewState();
        private readonly List<Label> _rulerLabels =
            new List<Label>();
        private bool _initialized;
        private bool _referenceVisible = true;
        private int _fitCount;

        private Label _modelLabel;
        private Label _positionLabel;
        private Label _modelKeyLabel;
        private Label _rootPoseKeyLabel;
        private Label _socketKeyLabel;
        private Label _contentKeyLabel;
        private Label _childPoseKeyLabel;
        private VisualElement _modelStripHost;
        private VisualElement _rootPoseStripHost;
        private VisualElement _socketStripHost;
        private VisualElement _contentStripHost;
        private VisualElement _childPoseStripHost;
        private Label _trisLabel;
        private VisualElement _viewportStatus;
        private VisualElement _viewportIdentity;
        private VisualElement _subjectLane;
        private VisualElement _attachmentLane;
        private VisualElement _rootPoseRow;
        private VisualElement _socketRow;
        private VisualElement _contentRow;
        private VisualElement _childPoseRow;
        private VisualElement _socketBeaconHost;
        private Button _modelAutoButton;
        private Button _rootPoseAutoButton;
        private Button _socketAutoButton;
        private Button _contentAutoButton;
        private Button _childPoseAutoButton;
        private Button _referenceButton;
        private Button _projectionButton;
        private Button _fitButton;
        private VisualElement _toolStrip;
        private Label _sizeLabel;
        private Label _vpuLabel;
        private Label _facingLabel;
        private VisualElement _referenceMetrics;
        private VisualElement _referenceOverlay;
        private VisualElement _rulerLabelsContainer;
        private VisualElement _compass;
        private Label _axisXLabel;
        private Label _axisYLabel;
        private Label _axisZLabel;
        private Label _compassXLabel;
        private Label _compassYLabel;
        private Label _compassZLabel;
        private VisualElement _bottomDeck;
        private Label _modeLabel;
        private Label _gridSelectionLabel;
        private VisualElement _gridControls;
        private VisualElement _focusControls;
        private Button _focusButton;
        private Button _gridButton;
        private VoxelPreviewThumbnailRenderer _thumbnailRenderer;
        private VoxelPreviewChoiceStrip _modelStrip;
        private VoxelPreviewChoiceStrip _rootPoseStrip;
        private VoxelPreviewChoiceStrip _socketStrip;
        private VoxelPreviewChoiceStrip _contentStrip;
        private VoxelPreviewChoiceStrip _childPoseStrip;
        private VoxelPreviewSocketBeaconOverlay _socketBeaconOverlay;
        private readonly List<VoxelPreviewChoiceItem> _modelChoiceItems =
            new List<VoxelPreviewChoiceItem>();
        private readonly List<VoxelPreviewChoiceItem> _rootPoseChoiceItems =
            new List<VoxelPreviewChoiceItem>();
        private readonly List<VoxelPreviewChoiceItem> _socketChoiceItems =
            new List<VoxelPreviewChoiceItem>();
        private readonly List<VoxelPreviewChoiceItem> _contentChoiceItems =
            new List<VoxelPreviewChoiceItem>();
        private readonly List<VoxelPreviewChoiceItem> _childPoseChoiceItems =
            new List<VoxelPreviewChoiceItem>();
        private string _choiceStripModelId;
        private string _choiceStripSocketName;
        private string _choiceStripContentLabel;
        private string _choiceStripRootPoseName;
        private string _choiceStripChildModelId;
        private string _choiceStripChildPoseName;
        private VoxelPreviewLabelDensity _rowLabelDensity =
            VoxelPreviewLabelDensity.Tight;
        private VoxelPreviewLabelDensity _toolLabelDensity =
            VoxelPreviewLabelDensity.Tight;
        private bool _responsiveLayoutScheduled;
        private bool _responsiveLayoutApplying;
        private int _responsiveDisplayRevision;
        private int _responsiveLayoutApplyCount;
        private float _responsiveLastDeckWidth = float.NaN;
        private float _responsiveLastToolWidth = float.NaN;
        private int _responsiveLastVisibilityMask = -1;
        private int _responsiveLastRevision = -1;
        private int _statusFitRevision;
        private float _statusLastWidth = float.NaN;
        private float _statusLastModeWidth = float.NaN;
        private float _statusLastPositionWidth = float.NaN;
        private float _statusLastSizeWidth = float.NaN;
        private float _statusLastVpuWidth = float.NaN;
        private float _statusLastTrisWidth = float.NaN;
        private float _statusLastFacingWidth = float.NaN;
        private string _statusLastMode = string.Empty;
        private string _statusLastPosition = string.Empty;
        private string _statusLastSize = string.Empty;
        private string _statusLastVpu = string.Empty;
        private string _statusLastTris = string.Empty;
        private string _statusLastFacing = string.Empty;
        private int _pointerId = -1;
        private Vector2 _pointerStart;
        private bool _pointerMoved;
        private VoxelPreviewSafeAreaInsets _safeAreaInsets;
        private int _safeAreaScreenWidth = -1;
        private int _safeAreaScreenHeight = -1;
        private Rect _lastSafeArea = new Rect(
            float.NaN,
            float.NaN,
            float.NaN,
            float.NaN);
        private float _safeAreaPanelWidth = -1f;
        private float _safeAreaPanelHeight = -1f;

        public bool IsInitialized => _initialized;
        public string CurrentModelId =>
            CurrentModel?.Id ?? string.Empty;
        public string CurrentPoseName =>
            CurrentRootPose?.Name ?? string.Empty;
        public string CurrentChildPoseName =>
            CurrentChildPose?.Name ?? string.Empty;
        public string CurrentSocketName =>
            CurrentRootSocket?.Frame ?? "Root";
        public string CurrentContentLabel =>
            FormatContentChoice(CurrentContentChoice);
        public bool AutoplayPoses =>
            _navigation != null && _navigation.RootPoseAuto;
        public bool RootPoseAuto =>
            _navigation != null && _navigation.RootPoseAuto;
        public bool ChildPoseAuto =>
            _navigation != null && _navigation.ChildPoseAuto;
        public bool AutoNextModel =>
            _navigation != null && _navigation.AutoNextModel;
        public bool SocketAuto =>
            _navigation != null && _navigation.SocketAuto;
        public bool ContentAuto =>
            _navigation != null && _navigation.ContentAuto;
        public int CurrentStructuralTargetCount =>
            _navigation?.CurrentStructuralTargetCount ?? 0;
        public bool ReferenceVisible => _referenceVisible;
        public int FitCount => _fitCount;
        public VoxelPreviewMode Mode => _state.Mode;
        public VoxelPreviewState State => _state;
        public VoxelPreviewGridPresenter GridPresenter =>
            _gridPresenter;
        public VoxelPreviewFocusPresenter FocusPresenter =>
            _focusPresenter;
        public VoxelPreviewFocusPresenter Session =>
            _focusPresenter;
        public VoxelRenderWorld World => _world;
        public OrbitCameraControl CameraControl => _cameraControl;
        public VoxelPreviewSpatialReference SpatialReference =>
            _spatialReference;
        public VoxelPreviewGameStage GameStage =>
            _gameStage;
        public VoxelPreviewSafeAreaInsets SafeAreaInsets =>
            _safeAreaInsets;
        public float BottomSafeAreaInset =>
            _safeAreaInsets.Bottom;
        public VoxelPreviewLabelDensity RowLabelDensity =>
            _rowLabelDensity;
        public VoxelPreviewLabelDensity ToolLabelDensity =>
            _toolLabelDensity;
        public int ResponsiveLayoutApplyCount =>
            _responsiveLayoutApplyCount;
        public int StatusFitRevision => _statusFitRevision;
        public int SocketBeaconCount =>
            _socketBeaconOverlay?.Count ?? 0;
        public int SocketBeaconRebuildRevision =>
            _socketBeaconOverlay?.RebuildRevision ?? 0;
        public int ModelSelectorChoiceCount =>
            _modelChoiceItems.Count;
        public int SocketSelectorChoiceCount =>
            _socketChoiceItems.Count;
        public int ContentSelectorChoiceCount =>
            _contentChoiceItems.Count;
        public int PoseSelectorChoiceCount =>
            _rootPoseChoiceItems.Count;
        public int ChildPoseSelectorChoiceCount =>
            _childPoseChoiceItems.Count;
        public int ModelActiveVisualCellCount =>
            _modelStrip?.ActiveVisualTargetCount ?? 0;
        public int ContentActiveVisualCellCount =>
            _contentStrip?.ActiveVisualTargetCount ?? 0;
        public int ThumbnailRenderRevision =>
            _thumbnailRenderer?.RenderRevision ?? 0;
        public string ModelSelectedVisualId =>
            _modelStrip?.SelectedVisualId ?? string.Empty;
        public string ContentSelectedVisualId =>
            _contentStrip?.SelectedVisualId ?? string.Empty;
        public int CurrentModelIndex =>
            _navigation?.ModelIndex ?? -1;
        public int CurrentPoseIndex =>
            _navigation?.RootPoseIndex ?? -1;
        public int CurrentChildPoseIndex =>
            _navigation?.SelectedChildPoseIndex ?? -1;
        public int CurrentStructuralTargetIndex =>
            _navigation?.StructuralTargetIndex ?? -1;
        public int CurrentContentIndex =>
            _navigation?.CurrentContentIndex ?? -1;

        private VoxelPreviewModel CurrentModel =>
            _catalog != null && _navigation != null
                ? _catalog.GetModel(_navigation.ModelIndex)
                : null;

        private VoxelPreviewPose CurrentRootPose
        {
            get
            {
                VoxelPreviewModel model = CurrentModel;
                if (model == null ||
                    _navigation == null ||
                    model.Poses == null ||
                    model.Poses.Length == 0)
                    return null;
                return model.Poses[_navigation.RootPoseIndex];
            }
        }

        private VoxelPreviewPose CurrentChildPose
        {
            get
            {
                VoxelPreviewModel model = CurrentInspectedModel;
                if (_navigation == null ||
                    _navigation.IsRootTarget ||
                    model == null ||
                    model.Poses == null ||
                    model.Poses.Length == 0)
                    return null;
                return model.Poses[
                    _navigation.SelectedChildPoseIndex];
            }
        }

        private VoxelPreviewRootSocket CurrentRootSocket
        {
            get
            {
                VoxelPreviewModel model = CurrentModel;
                if (model == null ||
                    _navigation == null ||
                    _navigation.IsRootTarget)
                    return null;
                VoxelPreviewRootSocket[] sockets =
                    model.RootSockets ?? Array.Empty<VoxelPreviewRootSocket>();
                int index = _navigation.CurrentSocketIndex;
                return index >= 0 && index < sockets.Length
                    ? sockets[index]
                    : null;
            }
        }

        private VoxelPreviewSocketChoice CurrentContentChoice
        {
            get
            {
                VoxelPreviewRootSocket socket = CurrentRootSocket;
                if (socket == null || _navigation == null)
                    return null;
                int contentIndex = _navigation.CurrentContentIndex;
                if (contentIndex <= 0)
                    return null;
                VoxelPreviewSocketChoice[] choices =
                    socket.Choices ?? Array.Empty<VoxelPreviewSocketChoice>();
                int choiceIndex = contentIndex - 1;
                return choiceIndex < choices.Length
                    ? choices[choiceIndex]
                    : null;
            }
        }

        private VoxelPreviewModel CurrentInspectedModel
        {
            get
            {
                if (_navigation == null || _navigation.IsRootTarget)
                    return CurrentModel;
                VoxelPreviewSocketChoice choice = CurrentContentChoice;
                return choice != null &&
                       _catalog.TryGetModel(
                           choice.ChildModelId,
                           out VoxelPreviewModel child)
                    ? child
                    : null;
            }
        }

        private static string FormatContentChoice(
            VoxelPreviewSocketChoice choice) =>
            choice == null
                ? "-"
                : choice.ChildModelId + "@" + choice.ChildAnchorFrame;

        private void RefreshChoiceStrips()
        {
            if (_modelStrip == null ||
                _rootPoseStrip == null ||
                _socketStrip == null ||
                _contentStrip == null ||
                _childPoseStrip == null ||
                _navigation == null)
            {
                return;
            }

            string modelId = CurrentModelId;
            string socketName = CurrentSocketName;
            string contentLabel = CurrentContentLabel;
            string rootPoseName =
                CurrentRootPose?.Name ?? string.Empty;
            string childModelId =
                _navigation.IsRootTarget
                    ? string.Empty
                    : CurrentInspectedModel?.Id ?? string.Empty;
            string childPoseName =
                CurrentChildPose?.Name ?? string.Empty;

            bool modelChanged =
                !string.Equals(
                    _choiceStripModelId,
                    modelId,
                    StringComparison.Ordinal);
            bool socketChanged =
                modelChanged ||
                !string.Equals(
                    _choiceStripSocketName,
                    socketName,
                    StringComparison.Ordinal);
            bool contentChanged =
                socketChanged ||
                !string.Equals(
                    _choiceStripContentLabel,
                    contentLabel,
                    StringComparison.Ordinal);
            bool rootPoseChanged =
                modelChanged ||
                !string.Equals(
                    _choiceStripRootPoseName,
                    rootPoseName,
                    StringComparison.Ordinal);
            bool childPoseChanged =
                contentChanged ||
                !string.Equals(
                    _choiceStripChildModelId,
                    childModelId,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    _choiceStripChildPoseName,
                    childPoseName,
                    StringComparison.Ordinal);

            _modelChoiceItems.Clear();
            IReadOnlyList<VoxelPreviewModel> models = _catalog.Models;
            for (int i = 0; i < models.Count; i++)
            {
                VoxelPreviewModel model = models[i];
                _modelChoiceItems.Add(
                    new VoxelPreviewChoiceItem(
                        model.Id,
                        ShortModelLabel(model.Id),
                        visualModel: model));
            }
            _modelStrip.SetItems(
                _modelChoiceItems,
                _navigation.ModelIndex,
                modelChanged);

            _rootPoseChoiceItems.Clear();
            VoxelPreviewPose[] rootPoses =
                CurrentModel?.Poses ??
                Array.Empty<VoxelPreviewPose>();
            for (int i = 0; i < rootPoses.Length; i++)
            {
                _rootPoseChoiceItems.Add(
                    new VoxelPreviewChoiceItem(
                        rootPoses[i].Name,
                        rootPoses[i].Name));
            }
            _rootPoseStrip.SetItems(
                _rootPoseChoiceItems,
                _rootPoseChoiceItems.Count == 0
                    ? -1
                    : Mathf.Clamp(
                        _navigation.RootPoseIndex,
                        0,
                        _rootPoseChoiceItems.Count - 1),
                rootPoseChanged);

            _socketChoiceItems.Clear();
            _socketChoiceItems.Add(
                new VoxelPreviewChoiceItem("Root", "Root"));
            VoxelPreviewRootSocket[] sockets =
                CurrentModel?.RootSockets ??
                Array.Empty<VoxelPreviewRootSocket>();
            for (int i = 0; i < sockets.Length; i++)
            {
                _socketChoiceItems.Add(
                    new VoxelPreviewChoiceItem(
                        sockets[i].Frame,
                        VoxelPreviewResponsiveUi.FormatSocket(
                            sockets[i].Frame,
                            _rowLabelDensity)));
            }
            _socketStrip.SetItems(
                _socketChoiceItems,
                Mathf.Clamp(
                    _navigation.StructuralTargetIndex,
                    0,
                    _socketChoiceItems.Count - 1),
                socketChanged);
            _socketBeaconOverlay?.SetSockets(
                modelId,
                sockets);

            _contentChoiceItems.Clear();
            _contentChoiceItems.Add(
                new VoxelPreviewChoiceItem(string.Empty, "Empty"));
            VoxelPreviewRootSocket socket = CurrentRootSocket;
            VoxelPreviewSocketChoice[] choices =
                socket?.Choices ??
                Array.Empty<VoxelPreviewSocketChoice>();
            for (int i = 0; i < choices.Length; i++)
            {
                VoxelPreviewSocketChoice choice = choices[i];
                _catalog.TryGetModel(
                    choice.ChildModelId,
                    out VoxelPreviewModel childModel);
                string secondary =
                    CountChoicesForModel(
                        choices,
                        choice.ChildModelId) > 1
                        ? choice.ChildAnchorFrame
                        : string.Empty;
                _contentChoiceItems.Add(
                    new VoxelPreviewChoiceItem(
                        FormatContentChoice(choice),
                        ShortModelLabel(choice.ChildModelId),
                        secondary,
                        childModel));
            }
            _contentStrip.SetItems(
                _contentChoiceItems,
                Mathf.Clamp(
                    _navigation.CurrentContentIndex,
                    0,
                    _contentChoiceItems.Count - 1),
                contentChanged);

            _childPoseChoiceItems.Clear();
            VoxelPreviewPose[] childPoses =
                !_navigation.IsRootTarget
                    ? CurrentInspectedModel?.Poses ??
                      Array.Empty<VoxelPreviewPose>()
                    : Array.Empty<VoxelPreviewPose>();
            for (int i = 0; i < childPoses.Length; i++)
            {
                _childPoseChoiceItems.Add(
                    new VoxelPreviewChoiceItem(
                        childPoses[i].Name,
                        childPoses[i].Name));
            }
            _childPoseStrip.SetItems(
                _childPoseChoiceItems,
                _childPoseChoiceItems.Count == 0
                    ? -1
                    : Mathf.Clamp(
                        _navigation.SelectedChildPoseIndex,
                        0,
                        _childPoseChoiceItems.Count - 1),
                childPoseChanged);

            _choiceStripModelId = modelId;
            _choiceStripSocketName = socketName;
            _choiceStripContentLabel = contentLabel;
            _choiceStripRootPoseName = rootPoseName;
            _choiceStripChildModelId = childModelId;
            _choiceStripChildPoseName = childPoseName;
        }

        private static int CountChoicesForModel(
            IReadOnlyList<VoxelPreviewSocketChoice> choices,
            string modelId)
        {
            int count = 0;
            if (choices == null)
                return count;
            for (int i = 0; i < choices.Count; i++)
            {
                if (choices[i] != null &&
                    string.Equals(
                        choices[i].ChildModelId,
                        modelId,
                        StringComparison.Ordinal))
                {
                    count++;
                }
            }
            return count;
        }

        private static string ShortModelLabel(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return string.Empty;
            int separator = id.IndexOf('.');
            return separator >= 0 && separator + 1 < id.Length
                ? id.Substring(separator + 1)
                : id;
        }

        public void Configure(
            VoxelRenderWorld world,
            OrbitCameraControl cameraControl,
            UIDocument uiDocument,
            VoxelPreviewSpatialReference spatialReference,
            VoxelPreviewGameStage gameStage,
            PanelSettings panelSettings,
            VisualTreeAsset visualTreeAsset)
        {
            _world = world;
            _cameraControl = cameraControl;
            _uiDocument = uiDocument;
            _spatialReference = spatialReference;
            _gameStage = gameStage;
            _panelSettings = panelSettings;
            _visualTreeAsset = visualTreeAsset;
        }

        public void SetCatalogForTesting(
            VoxelPreviewCatalog catalog)
        {
            if (_initialized)
                throw new InvalidOperationException(
                    "Runtime reviewer is already initialized.");
            _catalog = catalog;
        }

        private void Awake()
        {
            if (_world == null)
                _world = GetComponent<VoxelRenderWorld>();
            if (_cameraControl == null)
                _cameraControl =
                    FindFirstObjectByType<OrbitCameraControl>();
            if (_uiDocument == null)
                _uiDocument =
                    FindFirstObjectByType<UIDocument>();
            if (_spatialReference == null)
                _spatialReference =
                    GetComponent<VoxelPreviewSpatialReference>();
            if (_gameStage == null)
                _gameStage =
                    GetComponent<VoxelPreviewGameStage>();
            EnsureUiDocumentBindings();
        }

        private void Start()
        {
            InitializeIfNeeded();
        }

        private void Update()
        {
            if (!_initialized)
                return;
            HandleKeyboard();
            Tick(Time.deltaTime);
            UpdateSafeAreaLayout();
        }

        private void OnDestroy()
        {
            _modelStrip?.Dispose();
            _modelStrip = null;
            _rootPoseStrip?.Dispose();
            _rootPoseStrip = null;
            _socketStrip?.Dispose();
            _socketStrip = null;
            _contentStrip?.Dispose();
            _contentStrip = null;
            _childPoseStrip?.Dispose();
            _childPoseStrip = null;
            _socketBeaconOverlay?.Dispose();
            _socketBeaconOverlay = null;
            _thumbnailRenderer?.Dispose();
            _thumbnailRenderer = null;
            _gridPresenter?.Dispose();
            _gridPresenter = null;
            _focusPresenter?.Dispose();
            _focusPresenter = null;
            _state.SelectedModelId = string.Empty;
        }

        public void InitializeIfNeeded()
        {
            if (_initialized)
                return;
            if (_world == null ||
                _cameraControl == null ||
                _uiDocument == null ||
                _spatialReference == null ||
                _gameStage == null)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer scene is missing world, Hero Camera, UIDocument, spatial reference, or game stage.");
            }
            EnsureUiDocumentBindings();
            if (_uiDocument.panelSettings == null ||
                _uiDocument.visualTreeAsset == null)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer UIDocument has no runtime PanelSettings or UXML binding.");
            }

            if (_catalog == null)
            {
                _catalog =
                    Resources.Load<VoxelPreviewCatalog>(
                        CatalogResourceName);
            }
            if (_catalog == null)
            {
                throw new InvalidOperationException(
                    "Prepared VoxelPreviewCatalog is unavailable.");
            }
            _catalog.Validate();

            _navigation =
                new VoxelPreviewFocusNavigation(_catalog.Models);
            _state.SelectedModelId =
                _catalog.GetModel(0).Id;

            BindUi();
            _initialized = true;
            EnterGrid(autoFit: true);
            RefreshUi();
        }

        private void EnsureUiDocumentBindings()
        {
            if (_uiDocument == null)
                return;

            if (_uiDocument.panelSettings == null &&
                _panelSettings != null)
            {
                _uiDocument.panelSettings =
                    _panelSettings;
            }
            if (_uiDocument.visualTreeAsset == null &&
                _visualTreeAsset != null)
            {
                _uiDocument.visualTreeAsset =
                    _visualTreeAsset;
            }
        }

        public void Tick(float deltaSeconds)
        {
            if (!_initialized)
                return;

            if (_state.Mode == VoxelPreviewMode.Focus &&
                _focusPresenter != null &&
                _focusPresenter.HasSubject)
            {
                _focusPresenter.Advance(deltaSeconds);

                float rootDuration = 1f;
                bool rootLoop = CurrentRootPose?.Loop ?? false;
                if (CurrentRootPose != null &&
                    _focusPresenter.RootTrack != null &&
                    _focusPresenter.RootTrack.HasSelection)
                {
                    rootDuration =
                        _focusPresenter.RootTrack
                            .SelectedClip.Duration;
                }

                float childDuration = 1f;
                bool childLoop = CurrentChildPose?.Loop ?? false;
                if (CurrentChildPose != null &&
                    _focusPresenter.ActiveTrack != null &&
                    _focusPresenter.ActiveTrack.HasSelection)
                {
                    childDuration =
                        _focusPresenter.ActiveTrack
                            .SelectedClip.Duration;
                }

                VoxelPreviewAdvanceResult result =
                    _navigation.AdvanceAuto(
                        deltaSeconds,
                        rootDuration,
                        rootLoop,
                        childDuration,
                        childLoop);
                ApplyNavigationResult(result);
                UpdateSocketBeacons();
            }
            UpdateReferenceUi();
        }

        public void PreviousModel()
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.MoveModel(-1));
        }

        public void NextModel()
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.MoveModel(1));
        }

        public void SelectModelIndex(int index)
        {
            if (_state.Mode != VoxelPreviewMode.Focus ||
                index == _navigation.ModelIndex)
            {
                return;
            }
            ApplyNavigationResult(
                _navigation.SelectModel(index));
        }

        public void PreviousPose()
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.MoveRootPose(-1));
        }

        public void NextPose()
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.MoveRootPose(1));
        }

        public void SelectPoseIndex(int index) =>
            SelectRootPoseIndex(index);

        public void SelectRootPoseIndex(int index)
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.SelectRootPose(index));
        }

        public void SelectChildPoseIndex(int index)
        {
            if (_state.Mode != VoxelPreviewMode.Focus ||
                _navigation.IsRootTarget)
            {
                return;
            }
            ApplyNavigationResult(
                _navigation.SelectChildPose(index));
        }

        public void PreviousSocket()
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.MoveStructuralTarget(-1));
        }

        public void NextSocket()
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.MoveStructuralTarget(1));
        }

        public void SelectSocketTarget(int index)
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.SelectStructuralTarget(index));
        }

        public void PreviousContent()
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.MoveContent(-1));
        }

        public void NextContent()
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.MoveContent(1));
        }

        public void SelectContentIndex(int index)
        {
            if (_state.Mode != VoxelPreviewMode.Focus ||
                _navigation.IsRootTarget)
            {
                return;
            }
            ApplyNavigationResult(
                _navigation.SelectContent(index));
        }

        public void SetAutoplayPoses(bool value) =>
            SetRootPoseAuto(value);

        public void SetRootPoseAuto(bool value)
        {
            _navigation.RootPoseAuto = value;
            _navigation.ResetPoseClock();
            RefreshUi();
        }

        public void SetChildPoseAuto(bool value)
        {
            _navigation.ChildPoseAuto = value;
            _navigation.ResetPoseClock();
            RefreshUi();
        }

        public void SetAutoNextModel(bool value)
        {
            _navigation.AutoNextModel = value;
            _navigation.ResetPoseClock();
            RefreshUi();
        }

        public void SetSocketAuto(bool value)
        {
            _navigation.SocketAuto = value;
            _navigation.ResetPoseClock();
            RefreshUi();
        }

        public void SetContentAuto(bool value)
        {
            _navigation.ContentAuto = value;
            _navigation.ResetPoseClock();
            RefreshUi();
        }
        public void SetReferenceVisible(bool value)
        {
            _referenceVisible = value;
            _state.ReferenceVisible = value;
            if (_spatialReference != null)
                _spatialReference.SetReferenceVisible(value);
            RefreshUi();
        }

        public void ToggleProjection()
        {
            OrbitCameraProjection projection =
                _cameraControl.Projection ==
                OrbitCameraProjection.Perspective
                    ? OrbitCameraProjection.Orthographic
                    : OrbitCameraProjection.Perspective;
            _cameraControl.SetProjection(projection);
            RefreshUi();
            UpdateReferenceUi();
        }

        public void FitCurrent()
        {
            if (!_initialized)
                return;

            Bounds bounds;
            if (_state.Mode == VoxelPreviewMode.Grid)
            {
                if (_gridPresenter == null ||
                    !_gridPresenter.HasContent)
                    return;
                bounds = _gridPresenter.CombinedBounds;
            }
            else
            {
                if (_focusPresenter == null ||
                    !_focusPresenter.HasSubject)
                    return;
                bounds =
                    _focusPresenter.ComputeMotionEnvelope();
            }

            _cameraControl.Fit(bounds, 1.18f);
            _fitCount++;
        }

        public bool HandleNavigationKey(KeyCode key)
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return false;

            switch (key)
            {
                case KeyCode.UpArrow:
                    PreviousModel();
                    return true;
                case KeyCode.DownArrow:
                    NextModel();
                    return true;
                case KeyCode.LeftArrow:
                    PreviousPose();
                    return true;
                case KeyCode.RightArrow:
                    NextPose();
                    return true;
                default:
                    return false;
            }
        }

        public void HandleViewportClick(int clickCount)
        {
            if (_state.Mode == VoxelPreviewMode.Focus &&
                clickCount >= 2)
                FitCurrent();
        }

        public void EnterGrid() =>
            EnterGrid(autoFit: true);

        public void EnterFocus()
        {
            if (!_initialized ||
                string.IsNullOrWhiteSpace(
                    _state.SelectedModelId))
                return;

            int index =
                FindModelIndex(_state.SelectedModelId);
            if (index < 0)
                return;

            _gridPresenter?.Dispose();
            _gridPresenter = null;
            _state.Mode = VoxelPreviewMode.Focus;
            _navigation.SelectModel(index);
            EnsureFocusPresenter();
            LoadCurrentModel(autoFit: true);
            RefreshUi();
        }

        public void SelectGridModel(string modelId)
        {
            if (_state.Mode != VoxelPreviewMode.Grid)
                return;

            int index = FindModelIndex(modelId);
            if (index < 0)
                return;

            _state.SelectedModelId = modelId;
            _navigation.SelectModel(index);
            RefreshUi();
        }

        public bool TrySelectGrid(
            Ray ray,
            int clickCount = 1)
        {
            if (_state.Mode != VoxelPreviewMode.Grid ||
                _gridPresenter == null)
            {
                return false;
            }

            if (!_gridPresenter.TryPick(
                    ray,
                    out string modelId))
            {
                return false;
            }

            SelectGridModel(modelId);
            if (clickCount >= 2)
                EnterFocus();
            return true;
        }

        public bool TrySelectGridAtScreenPosition(
            Vector2 screenPosition,
            int clickCount = 1)
        {
            if (_state.Mode != VoxelPreviewMode.Grid ||
                _gridPresenter == null ||
                _cameraControl?.targetCamera == null)
            {
                return false;
            }

            Ray ray =
                _cameraControl.targetCamera.ScreenPointToRay(
                    screenPosition);
            return TrySelectGrid(ray, clickCount);
        }

        public static Vector2 ConvertPanelToScreen(
            Vector2 panelPosition,
            float panelWidth,
            float panelHeight,
            float screenWidth,
            float screenHeight)
        {
            if (!float.IsFinite(panelWidth) ||
                !float.IsFinite(panelHeight) ||
                !float.IsFinite(screenWidth) ||
                !float.IsFinite(screenHeight) ||
                panelWidth <= 0f ||
                panelHeight <= 0f ||
                screenWidth <= 0f ||
                screenHeight <= 0f)
            {
                return panelPosition;
            }

            return new Vector2(
                panelPosition.x / panelWidth *
                    screenWidth,
                screenHeight -
                panelPosition.y / panelHeight *
                    screenHeight);
        }

        private void EnterGrid(bool autoFit)
        {
            if (!_initialized)
                return;

            _focusPresenter?.Dispose();
            _focusPresenter = null;
            _gridPresenter?.Dispose();
            _gridPresenter =
                new VoxelPreviewGridPresenter(
                    _world,
                    _catalog);
            _gridPresenter.Load();
            _state.Mode = VoxelPreviewMode.Grid;

            int selected =
                FindModelIndex(
                    _state.SelectedModelId);
            if (selected < 0)
            {
                selected = 0;
                _state.SelectedModelId =
                    _catalog.GetModel(0).Id;
            }
            _navigation.SelectModel(selected);

            Bounds bounds =
                _gridPresenter.CombinedBounds;
            _gameStage.Configure(bounds);
            _spatialReference.Configure(
                bounds,
                bounds);
            _spatialReference.SetReferenceVisible(
                _referenceVisible);
            RebuildRulerLabels();
            if (autoFit)
                FitCurrent();
            RefreshUi();
            UpdateReferenceUi();
        }

        private void EnsureFocusPresenter()
        {
            if (_focusPresenter == null)
            {
                _focusPresenter =
                    new VoxelPreviewFocusPresenter(
                        _world);
            }
        }

        private int FindModelIndex(string modelId)
        {
            if (string.IsNullOrWhiteSpace(modelId))
                return -1;

            for (int i = 0; i < _catalog.Count; i++)
            {
                if (string.Equals(
                        _catalog.GetModel(i).Id,
                        modelId,
                        StringComparison.Ordinal))
                    return i;
            }
            return -1;
        }

        private void LoadCurrentModel(bool autoFit)
        {
            VoxelPreviewModel model = CurrentModel;
            EnsureFocusPresenter();
            _focusPresenter.Load(model, _catalog);
            _focusPresenter.SelectInspectionTarget(
                _navigation.StructuralTargetIndex);
            _state.SelectedModelId = model.Id;
            if (CurrentRootPose != null)
                SelectCurrentRootPose();
            else
                _navigation.ResetPoseClock();
            Bounds envelope =
                _focusPresenter.ComputeMotionEnvelope();
            _gameStage.Configure(envelope);
            ConfigureSpatialReference(envelope);
            if (autoFit)
                FitCurrent();
            RefreshUi();
        }

        private void SelectCurrentRootPose()
        {
            VoxelPreviewPose pose = CurrentRootPose;
            if (pose == null ||
                CurrentModel == null ||
                !CurrentModel.PoseAuthored ||
                _focusPresenter.RootTrack == null)
                return;
            _focusPresenter.SelectRootPose(pose);
            _navigation.ResetPoseClock();
            RefreshUi();
        }

        private void SelectCurrentChildPose()
        {
            VoxelPreviewPose pose = CurrentChildPose;
            if (pose == null ||
                _navigation.IsRootTarget ||
                CurrentInspectedModel == null ||
                !CurrentInspectedModel.PoseAuthored ||
                _focusPresenter.ActiveTrack == null)
                return;
            _focusPresenter.SelectSelectedChildPose(pose);
            _navigation.ResetPoseClock();
            RefreshUi();
        }

        private void SelectCurrentStructuralTarget()
        {
            _focusPresenter.SelectInspectionTarget(
                _navigation.StructuralTargetIndex);
            if (!_navigation.IsRootTarget &&
                CurrentChildPose != null &&
                _focusPresenter.ActiveTrack != null &&
                !_focusPresenter.ActiveTrack.HasSelection)
            {
                SelectCurrentChildPose();
            }
            else
            {
                _navigation.ResetPoseClock();
            }
            RefreshFocusPresentation(autoFit: false);
        }

        private void ApplyCurrentContent()
        {
            if (_navigation.IsRootTarget)
                return;
            int socketIndex = _navigation.CurrentSocketIndex;
            _focusPresenter.SetContent(
                socketIndex,
                CurrentContentChoice);
            _focusPresenter.SelectInspectionTarget(
                _navigation.StructuralTargetIndex);
            if (CurrentChildPose != null &&
                _focusPresenter.ActiveTrack != null)
            {
                SelectCurrentChildPose();
            }
            else
            {
                _navigation.ResetPoseClock();
            }
            RefreshFocusPresentation(autoFit: false);
        }

        private void RefreshFocusPresentation(bool autoFit)
        {
            Bounds envelope =
                _focusPresenter.ComputeMotionEnvelope();
            _gameStage.Configure(envelope);
            ConfigureSpatialReference(envelope);
            if (autoFit)
                FitCurrent();
            RefreshUi();
        }

        private void ConfigureSpatialReference(
            Bounds envelope)
        {
            _spatialReference.Configure(
                envelope,
                _focusPresenter.ReferenceMetrics);
            _spatialReference.SetReferenceVisible(
                _referenceVisible);
            RebuildRulerLabels();
            UpdateReferenceUi();
        }

        private void ApplyNavigationResult(
            VoxelPreviewAdvanceResult result)
        {
            if (result == VoxelPreviewAdvanceResult.None)
                return;
            switch (result)
            {
                case VoxelPreviewAdvanceResult.ModelChanged:
                    LoadCurrentModel(autoFit: true);
                    break;
                case VoxelPreviewAdvanceResult.StructuralTargetChanged:
                    SelectCurrentStructuralTarget();
                    break;
                case VoxelPreviewAdvanceResult.ContentChanged:
                    ApplyCurrentContent();
                    break;
                case VoxelPreviewAdvanceResult.RootPoseChanged:
                    SelectCurrentRootPose();
                    break;
                case VoxelPreviewAdvanceResult.ChildPoseChanged:
                    SelectCurrentChildPose();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(result));
            }
            RefreshUi();
        }

        public static bool NavigationResultRequestsAutoFit(
            VoxelPreviewAdvanceResult result) =>
            result == VoxelPreviewAdvanceResult.ModelChanged;

        public static bool IsPoseRowApplicable(
            bool grid,
            VoxelPreviewModel model) =>
            !grid &&
            model != null &&
            model.PoseAuthored &&
            model.Poses != null &&
            model.Poses.Length > 0;

        public static bool IsSocketRowApplicable(
            bool grid,
            VoxelPreviewModel model) =>
            !grid &&
            model != null;

        public static bool IsContentRowApplicable(
            bool grid,
            bool rootTarget,
            VoxelPreviewRootSocket socket) =>
            !grid && !rootTarget && socket != null;

        private void BindUi()
        {
            VisualElement root =
                _uiDocument.rootVisualElement;
            if (root == null)
                throw new InvalidOperationException(
                    "Runtime reviewer UIDocument has no root.");

            _modelLabel = root.Q<Label>("model-name");
            _positionLabel = root.Q<Label>("model-position");
            _modelKeyLabel = root.Q<Label>("model-key");
            _rootPoseKeyLabel = root.Q<Label>("root-pose-key");
            _socketKeyLabel = root.Q<Label>("socket-key");
            _contentKeyLabel = root.Q<Label>("content-key");
            _childPoseKeyLabel = root.Q<Label>("child-pose-key");
            _modelStripHost =
                root.Q<VisualElement>("model-strip");
            _rootPoseStripHost =
                root.Q<VisualElement>("root-pose-strip");
            _socketStripHost =
                root.Q<VisualElement>("socket-strip");
            _contentStripHost =
                root.Q<VisualElement>("content-strip");
            _childPoseStripHost =
                root.Q<VisualElement>("child-pose-strip");
            _viewportStatus =
                root.Q<VisualElement>("viewport-status");
            _viewportIdentity =
                root.Q<VisualElement>("viewport-identity");
            _subjectLane =
                root.Q<VisualElement>("subject-lane");
            _attachmentLane =
                root.Q<VisualElement>("attachment-lane");
            _rootPoseRow =
                root.Q<VisualElement>("root-pose-row");
            _socketRow = root.Q<VisualElement>("socket-row");
            _contentRow = root.Q<VisualElement>("content-row");
            _childPoseRow =
                root.Q<VisualElement>("child-pose-row");
            _socketBeaconHost =
                root.Q<VisualElement>("socket-beacon-overlay");
            _modelAutoButton =
                root.Q<Button>("model-auto");
            _rootPoseAutoButton =
                root.Q<Button>("root-pose-auto");
            _socketAutoButton =
                root.Q<Button>("socket-auto");
            _contentAutoButton =
                root.Q<Button>("content-auto");
            _childPoseAutoButton =
                root.Q<Button>("child-pose-auto");
            _referenceButton = root.Q<Button>("reference");
            _projectionButton =
                root.Q<Button>("projection");
            _fitButton = root.Q<Button>("fit");
            _toolStrip = root.Q<VisualElement>("tool-strip");
            _sizeLabel = root.Q<Label>("model-size");
            _vpuLabel = root.Q<Label>("model-vpu");
            _trisLabel = root.Q<Label>("model-tris");
            _facingLabel = root.Q<Label>("model-facing");
            _referenceMetrics =
                root.Q<VisualElement>("reference-metrics");
            _referenceOverlay =
                root.Q<VisualElement>("reference-overlay");
            _rulerLabelsContainer =
                root.Q<VisualElement>("ruler-labels");
            _compass =
                root.Q<VisualElement>("orientation-compass");
            _axisXLabel = root.Q<Label>("axis-label-x");
            _axisYLabel = root.Q<Label>("axis-label-y");
            _axisZLabel = root.Q<Label>("axis-label-z");
            _compassXLabel = root.Q<Label>("compass-x");
            _compassYLabel = root.Q<Label>("compass-y");
            _compassZLabel = root.Q<Label>("compass-z");
            _bottomDeck =
                root.Q<VisualElement>("bottom-interaction-deck");
            _modeLabel = root.Q<Label>("mode-name");
            _gridSelectionLabel =
                root.Q<Label>("grid-selection-current");
            _gridControls =
                root.Q<VisualElement>("grid-controls");
            _focusControls =
                root.Q<VisualElement>("focus-controls");
            _focusButton = root.Q<Button>("focus");
            _gridButton = root.Q<Button>("grid");

            RequireElement(_modelLabel, "model-name");
            RequireElement(_positionLabel, "model-position");
            RequireElement(_modelKeyLabel, "model-key");
            RequireElement(_rootPoseKeyLabel, "root-pose-key");
            RequireElement(_socketKeyLabel, "socket-key");
            RequireElement(_contentKeyLabel, "content-key");
            RequireElement(_childPoseKeyLabel, "child-pose-key");
            RequireElement(_modelStripHost, "model-strip");
            RequireElement(_rootPoseStripHost, "root-pose-strip");
            RequireElement(_socketStripHost, "socket-strip");
            RequireElement(_contentStripHost, "content-strip");
            RequireElement(_childPoseStripHost, "child-pose-strip");
            RequireElement(_viewportStatus, "viewport-status");
            RequireElement(_viewportIdentity, "viewport-identity");
            RequireElement(_subjectLane, "subject-lane");
            RequireElement(_attachmentLane, "attachment-lane");
            RequireElement(_rootPoseRow, "root-pose-row");
            RequireElement(_socketRow, "socket-row");
            RequireElement(_contentRow, "content-row");
            RequireElement(_childPoseRow, "child-pose-row");
            RequireElement(_socketBeaconHost, "socket-beacon-overlay");
            RequireElement(_modelAutoButton, "model-auto");
            RequireElement(_rootPoseAutoButton, "root-pose-auto");
            RequireElement(_socketAutoButton, "socket-auto");
            RequireElement(_contentAutoButton, "content-auto");
            RequireElement(_childPoseAutoButton, "child-pose-auto");
            RequireElement(_referenceButton, "reference");
            RequireElement(_projectionButton, "projection");
            RequireElement(_fitButton, "fit");
            RequireElement(_toolStrip, "tool-strip");
            RequireElement(_sizeLabel, "model-size");
            RequireElement(_vpuLabel, "model-vpu");
            RequireElement(_trisLabel, "model-tris");
            RequireElement(_facingLabel, "model-facing");
            RequireElement(_referenceMetrics, "reference-metrics");
            RequireElement(_referenceOverlay, "reference-overlay");
            RequireElement(_rulerLabelsContainer, "ruler-labels");
            RequireElement(_compass, "orientation-compass");
            RequireElement(_axisXLabel, "axis-label-x");
            RequireElement(_axisYLabel, "axis-label-y");
            RequireElement(_axisZLabel, "axis-label-z");
            RequireElement(_compassXLabel, "compass-x");
            RequireElement(_compassYLabel, "compass-y");
            RequireElement(_compassZLabel, "compass-z");
            RequireElement(_bottomDeck, "bottom-interaction-deck");
            RequireElement(_modeLabel, "mode-name");
            RequireElement(_gridSelectionLabel, "grid-selection-current");
            RequireElement(_gridControls, "grid-controls");
            RequireElement(_focusControls, "focus-controls");
            RequireElement(_focusButton, "focus");
            RequireElement(_gridButton, "grid");

            _fitButton.clicked += FitCurrent;
            _focusButton.clicked += EnterFocus;
            _gridButton.clicked += EnterGrid;
            _projectionButton.clicked += ToggleProjection;
            _modelAutoButton.clicked +=
                () => SetAutoNextModel(!_navigation.ModelAuto);
            _rootPoseAutoButton.clicked +=
                () => SetRootPoseAuto(!_navigation.RootPoseAuto);
            _socketAutoButton.clicked +=
                () => SetSocketAuto(!_navigation.SocketAuto);
            _contentAutoButton.clicked +=
                () => SetContentAuto(!_navigation.ContentAuto);
            _childPoseAutoButton.clicked +=
                () => SetChildPoseAuto(!_navigation.ChildPoseAuto);
            _referenceButton.clicked +=
                () => SetReferenceVisible(!_referenceVisible);

            _thumbnailRenderer =
                new VoxelPreviewThumbnailRenderer();
            _modelStrip =
                new VoxelPreviewChoiceStrip(
                    _modelStripHost,
                    true,
                    96f,
                    _thumbnailRenderer,
                    SelectModelIndex,
                    1);
            _rootPoseStrip =
                new VoxelPreviewChoiceStrip(
                    _rootPoseStripHost,
                    false,
                    126f,
                    null,
                    SelectRootPoseIndex,
                    1);
            _socketStrip =
                new VoxelPreviewChoiceStrip(
                    _socketStripHost,
                    false,
                    104f,
                    null,
                    SelectSocketTarget,
                    1);
            _contentStrip =
                new VoxelPreviewChoiceStrip(
                    _contentStripHost,
                    true,
                    92f,
                    _thumbnailRenderer,
                    SelectContentIndex,
                    1);
            _childPoseStrip =
                new VoxelPreviewChoiceStrip(
                    _childPoseStripHost,
                    false,
                    126f,
                    null,
                    SelectChildPoseIndex,
                    1);
            _socketBeaconOverlay =
                new VoxelPreviewSocketBeaconOverlay(
                    _socketBeaconHost);

            _bottomDeck.RegisterCallback<GeometryChangedEvent>(
                OnResponsiveGeometryChanged);
            _toolStrip.RegisterCallback<GeometryChangedEvent>(
                OnResponsiveGeometryChanged);
            _viewportStatus.RegisterCallback<GeometryChangedEvent>(
                OnStatusGeometryChanged);
            _modeLabel.RegisterCallback<GeometryChangedEvent>(
                OnStatusGeometryChanged);
            _positionLabel.RegisterCallback<GeometryChangedEvent>(
                OnStatusGeometryChanged);
            _sizeLabel.RegisterCallback<GeometryChangedEvent>(
                OnStatusGeometryChanged);
            _vpuLabel.RegisterCallback<GeometryChangedEvent>(
                OnStatusGeometryChanged);
            _trisLabel.RegisterCallback<GeometryChangedEvent>(
                OnStatusGeometryChanged);
            _facingLabel.RegisterCallback<GeometryChangedEvent>(
                OnStatusGeometryChanged);

            root.RegisterCallback<PointerDownEvent>(
                OnRootPointerDown,
                TrickleDown.TrickleDown);
            root.RegisterCallback<PointerMoveEvent>(
                OnRootPointerMove,
                TrickleDown.TrickleDown);
            root.RegisterCallback<PointerUpEvent>(
                OnRootPointerUp,
                TrickleDown.TrickleDown);
            root.RegisterCallback<PointerCancelEvent>(
                OnRootPointerCancel,
                TrickleDown.TrickleDown);
            root.focusable = true;
            root.Focus();
            UpdateSafeAreaLayout();
        }

        private void OnRootPointerDown(
            PointerDownEvent evt)
        {
            if (evt.target is not VisualElement target ||
                target.GetFirstAncestorOfType<Button>() != null ||
                target.GetFirstAncestorOfType<Toggle>() != null ||
                IsInside(target, _bottomDeck))
            {
                return;
            }

            if (evt.button != 0 || _pointerId >= 0)
                return;

            _pointerId = evt.pointerId;
            _pointerStart =
                new Vector2(evt.position.x, evt.position.y);
            _pointerMoved = false;
        }

        public static bool ExceedsGridSelectionDrag(
            Vector2 start,
            Vector2 current) =>
            ExceedsViewportTapDrag(start, current);

        public static bool ExceedsViewportTapDrag(
            Vector2 start,
            Vector2 current) =>
            (current - start).sqrMagnitude > 36f;

        private void OnRootPointerMove(
            PointerMoveEvent evt)
        {
            if (evt.pointerId != _pointerId)
                return;

            Vector2 position =
                new Vector2(
                    evt.position.x,
                    evt.position.y);
            if (ExceedsViewportTapDrag(
                    _pointerStart,
                    position))
            {
                _pointerMoved = true;
            }
        }

        private void OnRootPointerUp(
            PointerUpEvent evt)
        {
            if (evt.pointerId != _pointerId)
                return;

            bool moved = _pointerMoved;
            _pointerId = -1;
            _pointerMoved = false;
            if (moved)
                return;

            if (_state.Mode == VoxelPreviewMode.Focus)
            {
                if (evt.clickCount >= 2)
                {
                    HandleViewportClick(evt.clickCount);
                    return;
                }

                if (_socketBeaconOverlay != null &&
                    _socketBeaconOverlay.TryHit(
                        new Vector2(
                            evt.position.x,
                            evt.position.y),
                        out int structuralTargetIndex))
                {
                    SelectSocketTarget(structuralTargetIndex);
                }
                return;
            }

            VisualElement root =
                _uiDocument.rootVisualElement;
            Vector2 screen =
                ConvertPanelToScreen(
                    new Vector2(
                        evt.position.x,
                        evt.position.y),
                    root.resolvedStyle.width,
                    root.resolvedStyle.height,
                    Screen.width,
                    Screen.height);
            TrySelectGridAtScreenPosition(
                screen,
                evt.clickCount);
        }

        private void OnRootPointerCancel(
            PointerCancelEvent evt)
        {
            if (evt.pointerId != _pointerId)
                return;
            _pointerId = -1;
            _pointerMoved = false;
        }

        private void HandleKeyboard()
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
                HandleNavigationKey(KeyCode.UpArrow);
            else if (Input.GetKeyDown(KeyCode.DownArrow))
                HandleNavigationKey(KeyCode.DownArrow);
            else if (Input.GetKeyDown(KeyCode.LeftArrow))
                HandleNavigationKey(KeyCode.LeftArrow);
            else if (Input.GetKeyDown(KeyCode.RightArrow))
                HandleNavigationKey(KeyCode.RightArrow);
        }

        private void RefreshUi()
        {
            if (!_initialized ||
                _modelLabel == null)
                return;
            VoxelPreviewModel model = CurrentModel;
            bool grid =
                _state.Mode == VoxelPreviewMode.Grid;

            _modeLabel.text =
                grid ? "GRID" : "FOCUS";
            _modelLabel.text = model.Id;
            _positionLabel.text =
                (_navigation.ModelIndex + 1) +
                "/" +
                _catalog.Count;
            _viewportIdentity.style.display =
                grid
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            _gridSelectionLabel.text = model.Id;

            if (!grid)
                RefreshChoiceStrips();

            bool hasRootPoseRow =
                IsPoseRowApplicable(grid, model);
            bool hasSocketRow =
                IsSocketRowApplicable(grid, model);
            bool hasContentRow =
                IsContentRowApplicable(
                    grid,
                    _navigation.IsRootTarget,
                    CurrentRootSocket);
            bool hasChildPoseRow =
                !grid &&
                !_navigation.IsRootTarget &&
                IsPoseRowApplicable(
                    false,
                    CurrentInspectedModel);

            _rootPoseRow.style.display =
                hasRootPoseRow
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            _socketRow.style.display =
                hasSocketRow
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            _contentRow.style.display =
                hasContentRow
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            _childPoseRow.style.display =
                hasChildPoseRow
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            _socketBeaconHost.style.display =
                grid
                    ? DisplayStyle.None
                    : DisplayStyle.Flex;

            bool hasModelChoices = _catalog.Count > 1;
            _gridControls.style.display =
                grid
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            _focusControls.style.display =
                grid
                    ? DisplayStyle.None
                    : DisplayStyle.Flex;
            _focusButton.SetEnabled(
                !string.IsNullOrWhiteSpace(
                    _state.SelectedModelId));

            SetModeButton(
                _modelAutoButton,
                _navigation.ModelAuto,
                !grid && hasModelChoices);
            SetModeButton(
                _rootPoseAutoButton,
                _navigation.RootPoseAuto,
                hasRootPoseRow);
            SetModeButton(
                _socketAutoButton,
                _navigation.SocketAuto,
                !grid && _navigation.HasSockets);
            SetModeButton(
                _contentAutoButton,
                _navigation.ContentAuto,
                hasContentRow &&
                _navigation.HasContentChoices);
            SetModeButton(
                _childPoseAutoButton,
                _navigation.ChildPoseAuto,
                hasChildPoseRow);

            SetCompactButtonActive(
                _referenceButton,
                _referenceVisible);
            SetCompactButtonActive(
                _projectionButton,
                _cameraControl.Projection ==
                OrbitCameraProjection.Orthographic);
            UpdateResponsiveControlText();
            InvalidateResponsiveLayout(displayChanged: true);

            VoxelPreviewModel inspectedModel =
                CurrentInspectedModel;
            if (!grid &&
                _focusPresenter != null &&
                _focusPresenter.HasReferenceMetrics)
            {
                VoxelPreviewReferenceMetrics metrics =
                    _focusPresenter.ReferenceMetrics;
                Vector3 size = metrics.Size;
                _sizeLabel.text =
                    "Size " +
                    FormatDimension(size.x) +
                    " × " +
                    FormatDimension(size.y) +
                    " × " +
                    FormatDimension(size.z) +
                    "u";
                _vpuLabel.text =
                    "VPU " +
                    metrics.VoxelsPerUnit.ToString(
                        CultureInfo.InvariantCulture);
                _trisLabel.text =
                    "Tris " +
                    (inspectedModel?.BakedTriangleCount ??
                     model.BakedTriangleCount).ToString(
                        "N0",
                        CultureInfo.InvariantCulture);
                _facingLabel.text =
                    "Facing -Z";
            }
            else
            {
                _sizeLabel.text =
                    _catalog.Count + " models";
                _vpuLabel.text = "Grid";
                _trisLabel.text = string.Empty;
                _facingLabel.text =
                    "Facing -Z";
            }

            FitStatusLabelsIfNeeded();
            UpdateSocketBeacons();
            UpdateReferenceUi();
        }

        private void SetModeButton(
            Button button,
            bool auto,
            bool enabled)
        {
            button.text = auto ? "A" : "M";
            button.SetEnabled(enabled);
            SetCompactButtonActive(button, auto && enabled);
        }

        private static void SetCompactButtonActive(
            Button button,
            bool active)
        {
            if (active)
                button.AddToClassList("active");
            else
                button.RemoveFromClassList("active");
        }

        private void OnResponsiveGeometryChanged(GeometryChangedEvent evt)
        {
            InvalidateResponsiveLayout(displayChanged: false);
        }

        private void InvalidateResponsiveLayout(bool displayChanged)
        {
            if (displayChanged)
                _responsiveDisplayRevision++;
            if (_responsiveLayoutScheduled || _bottomDeck == null)
                return;
            _responsiveLayoutScheduled = true;
            _bottomDeck.schedule.Execute(ApplyScheduledResponsiveLayout);
        }

        private void ApplyScheduledResponsiveLayout()
        {
            _responsiveLayoutScheduled = false;
            ApplyResponsiveLayout();
        }

        private void ApplyResponsiveLayout()
        {
            if (_responsiveLayoutApplying ||
                _bottomDeck == null ||
                _toolStrip == null ||
                _navigation == null)
            {
                return;
            }

            float deckWidth = _bottomDeck.resolvedStyle.width;
            float toolWidth = _toolStrip.resolvedStyle.width;
            if (!float.IsFinite(deckWidth) ||
                !float.IsFinite(toolWidth) ||
                deckWidth <= 1f ||
                toolWidth <= 1f)
            {
                return;
            }

            int visibilityMask = ResponsiveVisibilityMask();
            bool deckChanged =
                VoxelPreviewResponsiveUi.LayoutInputsChanged(
                    deckWidth,
                    _responsiveLastDeckWidth,
                    visibilityMask,
                    _responsiveLastVisibilityMask,
                    _responsiveDisplayRevision,
                    _responsiveLastRevision);
            bool toolChanged =
                !float.IsFinite(_responsiveLastToolWidth) ||
                Mathf.Abs(toolWidth - _responsiveLastToolWidth) > 0.25f;
            if (!deckChanged && !toolChanged)
                return;

            _responsiveLayoutApplying = true;
            try
            {
                _responsiveLastDeckWidth = deckWidth;
                _responsiveLastToolWidth = toolWidth;
                _responsiveLastVisibilityMask = visibilityMask;
                _responsiveLastRevision = _responsiveDisplayRevision;
                _responsiveLayoutApplyCount++;

                float laneWidth =
                    Mathf.Max(1f, (deckWidth - 12f) * 0.5f);
                _rowLabelDensity =
                    VoxelPreviewResponsiveUi.ChooseDensity(
                        laneWidth,
                        ComputeRowRequiredWidth(
                            VoxelPreviewLabelDensity.Full),
                        ComputeRowRequiredWidth(
                            VoxelPreviewLabelDensity.Compact),
                        ComputeRowRequiredWidth(
                            VoxelPreviewLabelDensity.Tight),
                        _rowLabelDensity);
                _toolLabelDensity =
                    VoxelPreviewResponsiveUi.ChooseDensity(
                        toolWidth,
                        ComputeToolRequiredWidth(
                            VoxelPreviewLabelDensity.Full),
                        ComputeToolRequiredWidth(
                            VoxelPreviewLabelDensity.Compact),
                        ComputeToolRequiredWidth(
                            VoxelPreviewLabelDensity.Tight),
                        _toolLabelDensity);

                UpdateResponsiveControlText();
                ApplyResponsiveControlWidths();
                RefreshChoiceStripLayout();
            }
            finally
            {
                _responsiveLayoutApplying = false;
            }
        }

        private int ResponsiveVisibilityMask()
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return 0;
            int mask = 1;
            if (_navigation.HasRootPoses)
                mask |= 2;
            if (_navigation.HasSockets)
                mask |= 4;
            if (!_navigation.IsRootTarget)
                mask |= 8;
            if (_navigation.HasSelectedChildPoses)
                mask |= 16;
            return mask;
        }

        private float ComputeRowRequiredWidth(
            VoxelPreviewLabelDensity density)
        {
            string key = density == VoxelPreviewLabelDensity.Full
                ? "Child Pose"
                : "CP";
            float keyWidth =
                MeasureText(_childPoseKeyLabel, key) + 8f;
            const float modeWidth = 28f;
            float valueMinimum = density switch
            {
                VoxelPreviewLabelDensity.Full => 190f,
                VoxelPreviewLabelDensity.Compact => 132f,
                _ => 82f
            };
            const float margins = 10f;
            return keyWidth + modeWidth + valueMinimum + margins;
        }

        private float ComputeToolRequiredWidth(
            VoxelPreviewLabelDensity density)
        {
            ToolLabels(
                density,
                out string grid,
                out string orthographic,
                out string perspective,
                out string reference,
                out string fit);
            float projection = Mathf.Max(
                MeasureText(_projectionButton, orthographic),
                MeasureText(_projectionButton, perspective));
            return MeasureText(_gridButton, grid) +
                   projection +
                   MeasureText(_referenceButton, reference) +
                   MeasureText(_fitButton, fit) +
                   112f;
        }

        private void UpdateResponsiveControlText()
        {
            bool fullRows =
                _rowLabelDensity == VoxelPreviewLabelDensity.Full;
            _modelKeyLabel.text = fullRows ? "Model" : "M";
            _rootPoseKeyLabel.text = fullRows ? "Pose" : "P";
            _socketKeyLabel.text = fullRows ? "Socket" : "S";
            _contentKeyLabel.text = fullRows ? "Content" : "C";
            _childPoseKeyLabel.text =
                fullRows ? "Child Pose" : "CP";

            _modelAutoButton.text =
                ModeText(_navigation.ModelAuto);
            _rootPoseAutoButton.text =
                ModeText(_navigation.RootPoseAuto);
            _socketAutoButton.text =
                ModeText(_navigation.SocketAuto);
            _contentAutoButton.text =
                ModeText(_navigation.ContentAuto);
            _childPoseAutoButton.text =
                ModeText(_navigation.ChildPoseAuto);

            ToolLabels(
                _toolLabelDensity,
                out string grid,
                out string orthographic,
                out string perspective,
                out string reference,
                out string fit);
            _gridButton.text = grid;
            _projectionButton.text =
                _cameraControl.Projection ==
                OrbitCameraProjection.Orthographic
                    ? orthographic
                    : perspective;
            _referenceButton.text = reference;
            _fitButton.text = fit;
        }

        private void ApplyResponsiveControlWidths()
        {
            float keyWidth = Mathf.Max(
                22f,
                Mathf.Max(
                    Mathf.Max(
                        MeasureText(
                            _modelKeyLabel,
                            _modelKeyLabel.text),
                        MeasureText(
                            _rootPoseKeyLabel,
                            _rootPoseKeyLabel.text)),
                    Mathf.Max(
                        MeasureText(
                            _socketKeyLabel,
                            _socketKeyLabel.text),
                        Mathf.Max(
                            MeasureText(
                                _contentKeyLabel,
                                _contentKeyLabel.text),
                            MeasureText(
                                _childPoseKeyLabel,
                                _childPoseKeyLabel.text)))) + 8f);
            SetWidth(_modelKeyLabel, keyWidth);
            SetWidth(_rootPoseKeyLabel, keyWidth);
            SetWidth(_socketKeyLabel, keyWidth);
            SetWidth(_contentKeyLabel, keyWidth);
            SetWidth(_childPoseKeyLabel, keyWidth);

            const float modeWidth = 28f;
            SetWidth(_modelAutoButton, modeWidth);
            SetWidth(_rootPoseAutoButton, modeWidth);
            SetWidth(_socketAutoButton, modeWidth);
            SetWidth(_contentAutoButton, modeWidth);
            SetWidth(_childPoseAutoButton, modeWidth);

            SetWidth(
                _gridButton,
                Mathf.Max(
                    34f,
                    MeasureText(
                        _gridButton,
                        _gridButton.text) + 20f));
            SetWidth(
                _projectionButton,
                Mathf.Max(
                    34f,
                    MeasureText(
                        _projectionButton,
                        _projectionButton.text) + 20f));
            SetWidth(
                _referenceButton,
                Mathf.Max(
                    34f,
                    MeasureText(
                        _referenceButton,
                        _referenceButton.text) + 20f));
            SetWidth(
                _fitButton,
                Mathf.Max(
                    34f,
                    MeasureText(
                        _fitButton,
                        _fitButton.text) + 20f));
        }

        private void RefreshChoiceStripLayout()
        {
            _modelStrip?.RefreshLayout();
            _rootPoseStrip?.RefreshLayout();
            _socketStrip?.RefreshLayout();
            _contentStrip?.RefreshLayout();
            _childPoseStrip?.RefreshLayout();
        }

        private static string ModeText(bool auto) =>
            auto ? "A" : "M";

        private static void ToolLabels(
            VoxelPreviewLabelDensity density,
            out string grid,
            out string orthographic,
            out string perspective,
            out string reference,
            out string fit)
        {
            if (density == VoxelPreviewLabelDensity.Full)
            {
                grid = "Grid";
                orthographic = "Orthographic";
                perspective = "Perspective";
                reference = "Reference";
                fit = "Fit";
                return;
            }
            if (density == VoxelPreviewLabelDensity.Compact)
            {
                grid = "Grid";
                orthographic = "Ortho";
                perspective = "Persp";
                reference = "Ref";
                fit = "Fit";
                return;
            }
            grid = "G";
            orthographic = "O";
            perspective = "P";
            reference = "R";
            fit = "F";
        }

        private static float MeasureText(TextElement element, string text)
        {
            if (element == null || string.IsNullOrEmpty(text))
                return 0f;
            return element.MeasureTextSize(
                text,
                0f,
                VisualElement.MeasureMode.Undefined,
                0f,
                VisualElement.MeasureMode.Undefined).x;
        }

        private static void SetWidth(VisualElement element, float width)
        {
            element.style.width = width;
            element.style.minWidth = width;
        }

        public static VoxelPreviewSafeAreaInsets
            ComputeSafeAreaInsets(
                Rect safeArea,
                float screenWidth,
                float screenHeight,
                float panelWidth,
                float panelHeight)
        {
            if (!float.IsFinite(screenWidth) ||
                !float.IsFinite(screenHeight) ||
                !float.IsFinite(panelWidth) ||
                !float.IsFinite(panelHeight) ||
                screenWidth <= 0f ||
                screenHeight <= 0f ||
                panelWidth <= 0f ||
                panelHeight <= 0f)
            {
                return VoxelPreviewSafeAreaInsets.Zero;
            }

            float xMin =
                Mathf.Clamp(
                    safeArea.xMin,
                    0f,
                    screenWidth);
            float xMax =
                Mathf.Clamp(
                    safeArea.xMax,
                    xMin,
                    screenWidth);
            float yMin =
                Mathf.Clamp(
                    safeArea.yMin,
                    0f,
                    screenHeight);
            float yMax =
                Mathf.Clamp(
                    safeArea.yMax,
                    yMin,
                    screenHeight);
            float horizontalScale =
                panelWidth / screenWidth;
            float verticalScale =
                panelHeight / screenHeight;

            return new VoxelPreviewSafeAreaInsets(
                xMin * horizontalScale,
                (screenHeight - yMax) * verticalScale,
                (screenWidth - xMax) * horizontalScale,
                yMin * verticalScale);
        }

        public static float ComputeInteractionDeckMaxHeight(
            float panelHeight,
            VoxelPreviewSafeAreaInsets insets)
        {
            if (!float.IsFinite(panelHeight) ||
                panelHeight <= 0f)
            {
                return 0f;
            }

            float usableHeight =
                Mathf.Max(
                    0f,
                    panelHeight -
                    Mathf.Max(0f, insets.Top) -
                    Mathf.Max(0f, insets.Bottom));
            return usableHeight * 0.25f;
        }

        private void UpdateSafeAreaLayout()
        {
            if (_bottomDeck == null ||
                _uiDocument == null)
            {
                return;
            }

            VisualElement root =
                _uiDocument.rootVisualElement;
            if (root == null)
                return;

            float panelWidth =
                root.resolvedStyle.width;
            float panelHeight =
                root.resolvedStyle.height;
            Rect safeArea = Screen.safeArea;
            int screenWidth = Screen.width;
            int screenHeight = Screen.height;
            if (screenWidth == _safeAreaScreenWidth &&
                screenHeight == _safeAreaScreenHeight &&
                safeArea == _lastSafeArea &&
                Mathf.Abs(
                    panelWidth -
                    _safeAreaPanelWidth) <=
                    0.25f &&
                Mathf.Abs(
                    panelHeight -
                    _safeAreaPanelHeight) <=
                    0.25f)
            {
                return;
            }

            _safeAreaScreenWidth = screenWidth;
            _safeAreaScreenHeight = screenHeight;
            _lastSafeArea = safeArea;
            _safeAreaPanelWidth = panelWidth;
            _safeAreaPanelHeight = panelHeight;
            _safeAreaInsets =
                ComputeSafeAreaInsets(
                    safeArea,
                    screenWidth,
                    screenHeight,
                    panelWidth,
                    panelHeight);

            root.style.paddingLeft =
                12f + _safeAreaInsets.Left;
            root.style.paddingTop =
                12f + _safeAreaInsets.Top;
            root.style.paddingRight =
                12f + _safeAreaInsets.Right;
            root.style.paddingBottom =
                12f + _safeAreaInsets.Bottom;
            _bottomDeck.style.maxHeight =
                ComputeInteractionDeckMaxHeight(
                    panelHeight,
                    _safeAreaInsets);

            if (_viewportStatus != null)
            {
                float availableStatusWidth =
                    Mathf.Max(
                        180f,
                        panelWidth -
                        24f -
                        _safeAreaInsets.Left -
                        _safeAreaInsets.Right);
                float statusWidth =
                    Mathf.Min(320f, availableStatusWidth);
                _viewportStatus.style.width = statusWidth;
                _viewportStatus.style.minWidth = statusWidth;
                _viewportStatus.style.maxWidth = statusWidth;
                _statusLastWidth = float.NaN;
                InvalidateStatusSlotWidths();
                FitStatusLabelsIfNeeded();
            }

            InvalidateResponsiveLayout(displayChanged: false);
        }

        private void OnStatusGeometryChanged(
            GeometryChangedEvent evt)
        {
            FitStatusLabelsIfNeeded();
        }

        private void FitStatusLabelsIfNeeded()
        {
            if (_viewportStatus == null)
                return;

            float width = _viewportStatus.resolvedStyle.width;
            if (!float.IsFinite(width) || width <= 1f)
                return;

            bool unchanged =
                float.IsFinite(_statusLastWidth) &&
                Mathf.Abs(width - _statusLastWidth) <= 0.25f &&
                SameResolvedWidth(_modeLabel, _statusLastModeWidth) &&
                SameResolvedWidth(_positionLabel, _statusLastPositionWidth) &&
                SameResolvedWidth(_sizeLabel, _statusLastSizeWidth) &&
                SameResolvedWidth(_vpuLabel, _statusLastVpuWidth) &&
                SameResolvedWidth(_trisLabel, _statusLastTrisWidth) &&
                SameResolvedWidth(_facingLabel, _statusLastFacingWidth) &&
                string.Equals(
                    _statusLastMode,
                    _modeLabel.text,
                    StringComparison.Ordinal) &&
                string.Equals(
                    _statusLastPosition,
                    _positionLabel.text,
                    StringComparison.Ordinal) &&
                string.Equals(
                    _statusLastSize,
                    _sizeLabel.text,
                    StringComparison.Ordinal) &&
                string.Equals(
                    _statusLastVpu,
                    _vpuLabel.text,
                    StringComparison.Ordinal) &&
                string.Equals(
                    _statusLastTris,
                    _trisLabel.text,
                    StringComparison.Ordinal) &&
                string.Equals(
                    _statusLastFacing,
                    _facingLabel.text,
                    StringComparison.Ordinal);
            if (unchanged)
                return;

            _statusLastWidth = width;
            _statusLastModeWidth = ResolvedWidth(_modeLabel);
            _statusLastPositionWidth = ResolvedWidth(_positionLabel);
            _statusLastSizeWidth = ResolvedWidth(_sizeLabel);
            _statusLastVpuWidth = ResolvedWidth(_vpuLabel);
            _statusLastTrisWidth = ResolvedWidth(_trisLabel);
            _statusLastFacingWidth = ResolvedWidth(_facingLabel);
            _statusLastMode = _modeLabel.text;
            _statusLastPosition = _positionLabel.text;
            _statusLastSize = _sizeLabel.text;
            _statusLastVpu = _vpuLabel.text;
            _statusLastTris = _trisLabel.text;
            _statusLastFacing = _facingLabel.text;

            FitStatusLabel(_modeLabel, 12f, 9f);
            FitStatusLabel(_positionLabel, 11f, 9f);
            FitStatusLabel(_sizeLabel, 12f, 9f);
            FitStatusLabel(_vpuLabel, 12f, 9f);
            FitStatusLabel(_trisLabel, 12f, 9f);
            FitStatusLabel(_facingLabel, 12f, 9f);
            _statusFitRevision++;
        }

        private void InvalidateStatusSlotWidths()
        {
            _statusLastModeWidth = float.NaN;
            _statusLastPositionWidth = float.NaN;
            _statusLastSizeWidth = float.NaN;
            _statusLastVpuWidth = float.NaN;
            _statusLastTrisWidth = float.NaN;
            _statusLastFacingWidth = float.NaN;
        }

        private static bool SameResolvedWidth(
            VisualElement element,
            float previous)
        {
            float current = ResolvedWidth(element);
            return float.IsFinite(previous) &&
                   float.IsFinite(current) &&
                   Mathf.Abs(current - previous) <= 0.25f;
        }

        private static float ResolvedWidth(VisualElement element) =>
            element?.resolvedStyle.width ?? float.NaN;

        private static void FitStatusLabel(
            Label label,
            float preferred,
            float minimum)
        {
            if (label == null)
                return;
            float available =
                label.resolvedStyle.width -
                label.resolvedStyle.paddingLeft -
                label.resolvedStyle.paddingRight;
            if (!float.IsFinite(available) || available <= 2f)
                return;

            label.style.fontSize = preferred;
            float measured =
                MeasureText(label, label.text);
            if (!float.IsFinite(measured) ||
                measured <= available ||
                measured <= 0f)
            {
                return;
            }

            float fitted =
                Mathf.Clamp(
                    preferred * available / measured,
                    minimum,
                    preferred);
            label.style.fontSize = fitted;
        }

        private void UpdateSocketBeacons()
        {
            if (_state.Mode != VoxelPreviewMode.Focus ||
                _socketBeaconOverlay == null ||
                _focusPresenter == null ||
                !_focusPresenter.HasSubject ||
                _cameraControl == null ||
                _cameraControl.targetCamera == null ||
                _uiDocument == null)
            {
                return;
            }

            VisualElement root =
                _uiDocument.rootVisualElement;
            if (root == null)
                return;

            float width = root.resolvedStyle.width;
            float height = root.resolvedStyle.height;
            float deckHeight =
                _bottomDeck?.resolvedStyle.height ?? 0f;
            if (!float.IsFinite(width) ||
                !float.IsFinite(height) ||
                width <= 1f ||
                height <= 1f)
            {
                return;
            }

            Rect viewport =
                ComputeSocketBeaconViewport(
                    width,
                    height,
                    deckHeight,
                    _safeAreaInsets);
            _socketBeaconOverlay.Update(
                _cameraControl.targetCamera,
                _focusPresenter,
                _navigation.StructuralTargetIndex,
                viewport,
                Time.unscaledTime);
        }

        public static Rect ComputeSocketBeaconViewport(
            float panelWidth,
            float panelHeight,
            float bottomDeckHeight,
            VoxelPreviewSafeAreaInsets insets)
        {
            float left =
                12f + Mathf.Max(0f, insets.Left);
            float top =
                12f + Mathf.Max(0f, insets.Top);
            float right =
                12f + Mathf.Max(0f, insets.Right);
            float bottom =
                12f +
                Mathf.Max(0f, insets.Bottom) +
                Mathf.Max(0f, bottomDeckHeight);
            float width =
                Mathf.Max(
                    1f,
                    panelWidth - left - right);
            float height =
                Mathf.Max(
                    1f,
                    panelHeight - top - bottom);
            return new Rect(left, top, width, height);
        }

        private static bool IsInside(
            VisualElement element,
            VisualElement ancestor)
        {
            if (element == null ||
                ancestor == null)
            {
                return false;
            }

            VisualElement current = element;
            while (current != null)
            {
                if (current == ancestor)
                    return true;
                current = current.parent;
            }
            return false;
        }

        private void RebuildRulerLabels()
        {
            _rulerLabels.Clear();
            _rulerLabelsContainer.Clear();
            int maximum =
                Mathf.FloorToInt(
                    _spatialReference.RulerHeight +
                    0.0001f);
            for (int i = 0; i <= maximum; i++)
            {
                var label =
                    new Label(
                        i.ToString(
                            CultureInfo.InvariantCulture) +
                        "u")
                    {
                        pickingMode =
                            PickingMode.Ignore
                    };
                label.AddToClassList("ruler-label");
                _rulerLabelsContainer.Add(label);
                _rulerLabels.Add(label);
            }
        }

        private void UpdateReferenceUi()
        {
            if (!_initialized ||
                _referenceOverlay == null ||
                _referenceMetrics == null)
            {
                return;
            }

            DisplayStyle display =
                _referenceVisible
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            _referenceOverlay.style.display = display;
            _referenceMetrics.style.display = display;
            if (!_referenceVisible ||
                _spatialReference == null ||
                _spatialReference.ConfigurationRevision <= 0)
            {
                return;
            }

            Camera camera =
                _cameraControl.targetCamera;
            VisualElement root =
                _uiDocument.rootVisualElement;
            if (camera == null || root == null)
                return;

            float width =
                root.resolvedStyle.width;
            float height =
                root.resolvedStyle.height;
            if (!float.IsFinite(width) ||
                !float.IsFinite(height) ||
                width <= 1f ||
                height <= 1f)
            {
                HideProjectedReferenceLabels();
                return;
            }

            PositionWorldLabel(
                _axisXLabel,
                _spatialReference.RightLabelPoint,
                camera,
                width,
                height);
            PositionWorldLabel(
                _axisYLabel,
                _spatialReference.UpLabelPoint,
                camera,
                width,
                height);
            PositionWorldLabel(
                _axisZLabel,
                _spatialReference.ForwardLabelPoint,
                camera,
                width,
                height);
            for (int i = 0; i < _rulerLabels.Count; i++)
            {
                PositionWorldLabel(
                    _rulerLabels[i],
                    _spatialReference
                        .RulerLabelPoint(i),
                    camera,
                    width,
                    height);
            }

            PositionCompassLabel(
                _compassXLabel,
                VoxelPreviewSpatialReference
                    .ProjectWorldDirection(
                        camera,
                        VoxelPreviewSpatialReference.WorldRight));
            PositionCompassLabel(
                _compassYLabel,
                VoxelPreviewSpatialReference
                    .ProjectWorldDirection(
                        camera,
                        VoxelPreviewSpatialReference.WorldUp));
            PositionCompassLabel(
                _compassZLabel,
                VoxelPreviewSpatialReference
                    .ProjectWorldDirection(
                        camera,
                        VoxelPreviewSpatialReference.WorldForward));
        }

        private static void PositionWorldLabel(
            Label label,
            Vector3 worldPoint,
            Camera camera,
            float width,
            float height)
        {
            if (!VoxelPreviewSpatialReference
                    .TryProjectWorldPoint(
                        camera,
                        worldPoint,
                        out Vector2 viewport))
            {
                label.style.display =
                    DisplayStyle.None;
                return;
            }

            label.style.display =
                DisplayStyle.Flex;
            label.style.left =
                viewport.x * width;
            label.style.top =
                viewport.y * height;
        }

        private static void PositionCompassLabel(
            Label label,
            Vector2 direction)
        {
            const float centerX = 32f;
            const float centerY = 37f;
            const float radius = 27f;
            label.style.left =
                centerX +
                direction.x * radius;
            label.style.top =
                centerY -
                direction.y * radius;
        }

        private void HideProjectedReferenceLabels()
        {
            _axisXLabel.style.display =
                DisplayStyle.None;
            _axisYLabel.style.display =
                DisplayStyle.None;
            _axisZLabel.style.display =
                DisplayStyle.None;
            for (int i = 0; i < _rulerLabels.Count; i++)
            {
                _rulerLabels[i].style.display =
                    DisplayStyle.None;
            }
        }

        private static string FormatDimension(float value)
        {
            return value.ToString(
                "0.##",
                CultureInfo.InvariantCulture);
        }

        private static void RequireElement(
            VisualElement element,
            string name)
        {
            if (element == null)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer UI is missing element: " +
                    name);
            }
        }
    }
}
