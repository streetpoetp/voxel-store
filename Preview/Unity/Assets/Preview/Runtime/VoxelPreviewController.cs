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

    internal sealed class VoxelPreviewTextFitter : IDisposable
    {
        private readonly Label _label;
        private readonly float _preferredSize;
        private readonly float _minimumSize;
        private string _lastText;
        private float _lastWidth = float.NaN;
        private bool _fitting;

        public VoxelPreviewTextFitter(
            Label label,
            float preferredSize = 16f,
            float minimumSize = 12f)
        {
            _label = label ??
                throw new ArgumentNullException(nameof(label));
            _preferredSize = preferredSize;
            _minimumSize = minimumSize;
            _label.RegisterCallback<GeometryChangedEvent>(
                OnGeometryChanged);
        }

        internal int RefitCount { get; private set; }

        public void SetText(string value)
        {
            value ??= string.Empty;
            if (!string.Equals(
                    _label.text,
                    value,
                    StringComparison.Ordinal))
            {
                _label.text = value;
                _lastText = null;
            }
            Refit(_label.resolvedStyle.width);
        }

        internal void Refit(float availableWidth)
        {
            if (_fitting ||
                !float.IsFinite(availableWidth) ||
                availableWidth <= 0f ||
                !VoxelPreviewController.TextFitInputsChanged(
                    _label.text,
                    availableWidth,
                    _lastText,
                    _lastWidth))
            {
                return;
            }

            _fitting = true;
            try
            {
                _lastText = _label.text;
                _lastWidth = availableWidth;
                RefitCount++;

                float chosen = _minimumSize;
                for (float size = _preferredSize;
                     size >= _minimumSize;
                     size -= 1f)
                {
                    _label.style.fontSize = size;
                    Vector2 measured = _label.MeasureTextSize(
                        _label.text,
                        0f,
                        VisualElement.MeasureMode.Undefined,
                        0f,
                        VisualElement.MeasureMode.Undefined);
                    chosen = size;
                    if (measured.x <= availableWidth)
                        break;
                }
                _label.style.fontSize = chosen;
            }
            finally
            {
                _fitting = false;
            }
        }

        public void Dispose()
        {
            _label.UnregisterCallback<GeometryChangedEvent>(
                OnGeometryChanged);
        }

        private void OnGeometryChanged(
            GeometryChangedEvent evt)
        {
            Refit(evt.newRect.width);
        }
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
        private Label _poseLabel;
        private Label _positionLabel;
        private Label _socketLabel;
        private Label _contentLabel;
        private Label _modelNavigationPositionLabel;
        private Label _trisLabel;
        private VisualElement _viewportIdentity;
        private VisualElement _socketRow;
        private VisualElement _contentRow;
        private VisualElement _poseRow;
        private Button _modelAutoButton;
        private Button _socketAutoButton;
        private Button _contentAutoButton;
        private Button _poseAutoButton;
        private Button _referenceButton;
        private Button _projectionButton;
        private Button _previousPoseButton;
        private Button _nextPoseButton;
        private Button _previousSocketButton;
        private Button _nextSocketButton;
        private Button _previousContentButton;
        private Button _nextContentButton;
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
        private Label _modelNavigationLabel;
        private Label _modeLabel;
        private Label _gridSelectionLabel;
        private VisualElement _gridControls;
        private VisualElement _focusControls;
        private Button _focusButton;
        private Button _gridButton;
        private VoxelPreviewTextFitter _modelTextFitter;
        private VoxelPreviewTextFitter _socketTextFitter;
        private VoxelPreviewTextFitter _contentTextFitter;
        private VoxelPreviewTextFitter _poseTextFitter;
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
            CurrentPose?.Name ?? string.Empty;
        public string CurrentSocketName =>
            CurrentRootSocket?.Frame ?? "Root";
        public string CurrentContentLabel =>
            FormatContentChoice(CurrentContentChoice);
        public bool AutoplayPoses =>
            _navigation != null && _navigation.AutoplayPoses;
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

        private VoxelPreviewModel CurrentModel =>
            _catalog != null && _navigation != null
                ? _catalog.GetModel(_navigation.ModelIndex)
                : null;

        private VoxelPreviewPose CurrentPose
        {
            get
            {
                VoxelPreviewModel model = CurrentInspectedModel;
                if (model == null ||
                    _navigation == null ||
                    model.Poses == null ||
                    model.Poses.Length == 0)
                    return null;
                return model.Poses[_navigation.PoseIndex];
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
                       _catalog.TryGetModel(choice.ChildModelId, out VoxelPreviewModel child)
                    ? child
                    : null;
            }
        }

        private static string FormatContentChoice(
            VoxelPreviewSocketChoice choice) =>
            choice == null
                ? "-"
                : choice.ChildModelId + "@" + choice.ChildAnchorFrame;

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
            _modelTextFitter?.Dispose();
            _modelTextFitter = null;
            _socketTextFitter?.Dispose();
            _socketTextFitter = null;
            _contentTextFitter?.Dispose();
            _contentTextFitter = null;
            _poseTextFitter?.Dispose();
            _poseTextFitter = null;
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
                VoxelPreviewPose clip = CurrentPose;
                VoxelPreviewAdvanceResult result;
                float poseDuration =
                    clip != null &&
                    CurrentInspectedModel != null &&
                    CurrentInspectedModel.PoseAuthored &&
                    _focusPresenter.ActiveTrack != null
                        ? _focusPresenter.ActiveTrack
                            .SelectedClip.Duration
                        : 1f;
                bool poseLoop = clip?.Loop ?? false;
                result = _navigation.AdvanceAuto(
                    deltaSeconds,
                    poseDuration,
                    poseLoop);
                ApplyNavigationResult(result);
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

        public void PreviousPose()
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.MovePose(-1));
        }

        public void NextPose()
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.MovePose(1));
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

        public void SetAutoplayPoses(bool value)
        {
            _navigation.AutoplayPoses = value;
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
            if (CurrentPose != null)
                SelectCurrentPose();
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

        private void SelectCurrentPose()
        {
            VoxelPreviewPose pose = CurrentPose;
            if (pose == null ||
                CurrentInspectedModel == null ||
                !CurrentInspectedModel.PoseAuthored ||
                _focusPresenter.ActiveTrack == null)
                return;
            _focusPresenter.SelectPose(pose);
            _navigation.ResetPoseClock();
            RefreshUi();
        }

        private void SelectCurrentStructuralTarget()
        {
            _focusPresenter.SelectInspectionTarget(
                _navigation.StructuralTargetIndex);
            if (CurrentPose != null &&
                _focusPresenter.ActiveTrack != null &&
                !_focusPresenter.ActiveTrack.HasSelection)
            {
                SelectCurrentPose();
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
            if (CurrentPose != null &&
                _focusPresenter.ActiveTrack != null)
            {
                SelectCurrentPose();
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
                case VoxelPreviewAdvanceResult.PoseChanged:
                    SelectCurrentPose();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(result));
            }
            RefreshUi();
        }

        public static bool NavigationResultRequestsAutoFit(
            VoxelPreviewAdvanceResult result) =>
            result == VoxelPreviewAdvanceResult.ModelChanged;

        public static bool TextFitInputsChanged(
            string text,
            float availableWidth,
            string lastText,
            float lastWidth) =>
            !string.Equals(
                text,
                lastText,
                StringComparison.Ordinal) ||
            !float.IsFinite(lastWidth) ||
            Mathf.Abs(lastWidth - availableWidth) > 0.25f;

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
            _poseLabel = root.Q<Label>("pose-name");
            _positionLabel = root.Q<Label>("model-position");
            _socketLabel = root.Q<Label>("socket-name");
            _contentLabel = root.Q<Label>("content-name");
            _modelNavigationPositionLabel =
                root.Q<Label>("model-navigation-position");
            _viewportIdentity =
                root.Q<VisualElement>("viewport-identity");
            _socketRow = root.Q<VisualElement>("socket-row");
            _contentRow = root.Q<VisualElement>("content-row");
            _poseRow = root.Q<VisualElement>("pose-row");
            _modelAutoButton = root.Q<Button>("model-auto");
            _socketAutoButton = root.Q<Button>("socket-auto");
            _contentAutoButton = root.Q<Button>("content-auto");
            _poseAutoButton = root.Q<Button>("pose-auto");
            _referenceButton = root.Q<Button>("reference");
            _projectionButton =
                root.Q<Button>("projection");
            _previousPoseButton =
                root.Q<Button>("previous-pose");
            _nextPoseButton =
                root.Q<Button>("next-pose");
            _previousSocketButton =
                root.Q<Button>("previous-socket");
            _nextSocketButton =
                root.Q<Button>("next-socket");
            _previousContentButton =
                root.Q<Button>("previous-content");
            _nextContentButton =
                root.Q<Button>("next-content");
            _sizeLabel =
                root.Q<Label>("model-size");
            _vpuLabel =
                root.Q<Label>("model-vpu");
            _trisLabel =
                root.Q<Label>("model-tris");
            _facingLabel =
                root.Q<Label>("model-facing");
            _referenceMetrics =
                root.Q<VisualElement>("reference-metrics");
            _referenceOverlay =
                root.Q<VisualElement>("reference-overlay");
            _rulerLabelsContainer =
                root.Q<VisualElement>("ruler-labels");
            _compass =
                root.Q<VisualElement>("orientation-compass");
            _axisXLabel =
                root.Q<Label>("axis-label-x");
            _axisYLabel =
                root.Q<Label>("axis-label-y");
            _axisZLabel =
                root.Q<Label>("axis-label-z");
            _compassXLabel =
                root.Q<Label>("compass-x");
            _compassYLabel =
                root.Q<Label>("compass-y");
            _compassZLabel =
                root.Q<Label>("compass-z");
            _bottomDeck =
                root.Q<VisualElement>(
                    "bottom-interaction-deck");
            _modelNavigationLabel =
                root.Q<Label>(
                    "model-navigation-current");
            _modeLabel =
                root.Q<Label>("mode-name");
            _gridSelectionLabel =
                root.Q<Label>(
                    "grid-selection-current");
            _gridControls =
                root.Q<VisualElement>(
                    "grid-controls");
            _focusControls =
                root.Q<VisualElement>(
                    "focus-controls");
            _focusButton =
                root.Q<Button>("focus");
            _gridButton =
                root.Q<Button>("grid");

            RequireElement(_modelLabel, "model-name");
            RequireElement(_poseLabel, "pose-name");
            RequireElement(_positionLabel, "model-position");
            RequireElement(_socketLabel, "socket-name");
            RequireElement(_contentLabel, "content-name");
            RequireElement(
                _modelNavigationPositionLabel,
                "model-navigation-position");
            RequireElement(_viewportIdentity, "viewport-identity");
            RequireElement(_socketRow, "socket-row");
            RequireElement(_contentRow, "content-row");
            RequireElement(_poseRow, "pose-row");
            RequireElement(_modelAutoButton, "model-auto");
            RequireElement(_socketAutoButton, "socket-auto");
            RequireElement(_contentAutoButton, "content-auto");
            RequireElement(_poseAutoButton, "pose-auto");
            RequireElement(_referenceButton, "reference");
            RequireElement(_projectionButton, "projection");
            RequireElement(_previousPoseButton, "previous-pose");
            RequireElement(_nextPoseButton, "next-pose");
            RequireElement(
                _previousSocketButton,
                "previous-socket");
            RequireElement(_nextSocketButton, "next-socket");
            RequireElement(
                _previousContentButton,
                "previous-content");
            RequireElement(_nextContentButton, "next-content");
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
            RequireElement(
                _bottomDeck,
                "bottom-interaction-deck");
            RequireElement(
                _modelNavigationLabel,
                "model-navigation-current");
            RequireElement(_modeLabel, "mode-name");
            RequireElement(
                _gridSelectionLabel,
                "grid-selection-current");
            RequireElement(
                _gridControls,
                "grid-controls");
            RequireElement(
                _focusControls,
                "focus-controls");
            RequireElement(_focusButton, "focus");
            RequireElement(_gridButton, "grid");

            root.Q<Button>("previous-model").clicked +=
                PreviousModel;
            root.Q<Button>("next-model").clicked +=
                NextModel;
            _previousPoseButton.clicked +=
                PreviousPose;
            _nextPoseButton.clicked +=
                NextPose;
            _previousSocketButton.clicked +=
                PreviousSocket;
            _nextSocketButton.clicked +=
                NextSocket;
            _previousContentButton.clicked +=
                PreviousContent;
            _nextContentButton.clicked +=
                NextContent;
            root.Q<Button>("fit").clicked +=
                FitCurrent;
            _focusButton.clicked += EnterFocus;
            _gridButton.clicked += EnterGrid;
            _projectionButton.clicked +=
                ToggleProjection;
            _modelAutoButton.clicked +=
                () => SetAutoNextModel(!_navigation.ModelAuto);
            _socketAutoButton.clicked +=
                () => SetSocketAuto(!_navigation.SocketAuto);
            _contentAutoButton.clicked +=
                () => SetContentAuto(!_navigation.ContentAuto);
            _poseAutoButton.clicked +=
                () => SetAutoplayPoses(!_navigation.PoseAuto);
            _referenceButton.clicked +=
                () => SetReferenceVisible(!_referenceVisible);

            _modelTextFitter =
                new VoxelPreviewTextFitter(
                    _modelNavigationLabel);
            _socketTextFitter =
                new VoxelPreviewTextFitter(
                    _socketLabel);
            _contentTextFitter =
                new VoxelPreviewTextFitter(
                    _contentLabel);
            _poseTextFitter =
                new VoxelPreviewTextFitter(
                    _poseLabel);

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

            if (_state.Mode == VoxelPreviewMode.Focus)
            {
                if (evt.clickCount >= 2)
                    HandleViewportClick(evt.clickCount);
                return;
            }

            if (evt.button != 0 || _pointerId >= 0)
                return;

            _pointerId = evt.pointerId;
            _pointerStart = new Vector2(evt.position.x, evt.position.y);
            _pointerMoved = false;
        }

        public static bool ExceedsGridSelectionDrag(
            Vector2 start,
            Vector2 current) =>
            (current - start).sqrMagnitude > 36f;

        private void OnRootPointerMove(
            PointerMoveEvent evt)
        {
            if (_state.Mode != VoxelPreviewMode.Grid ||
                evt.pointerId != _pointerId)
                return;

            Vector2 position =
                new Vector2(
                    evt.position.x,
                    evt.position.y);
            if (ExceedsGridSelectionDrag(
                    _pointerStart,
                    position))
            {
                _pointerMoved = true;
            }
        }

        private void OnRootPointerUp(
            PointerUpEvent evt)
        {
            if (_state.Mode != VoxelPreviewMode.Grid ||
                evt.pointerId != _pointerId)
                return;

            bool moved = _pointerMoved;
            _pointerId = -1;
            _pointerMoved = false;
            if (moved)
                return;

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
            VoxelPreviewPose pose = CurrentPose;
            bool grid =
                _state.Mode == VoxelPreviewMode.Grid;

            _modeLabel.text =
                grid ? "GRID" : "FOCUS";
            _modelLabel.text = model.Id;
            _positionLabel.text =
                (_navigation.ModelIndex + 1) +
                " / " +
                _catalog.Count;
            _viewportIdentity.style.display =
                grid
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            _gridSelectionLabel.text = model.Id;
            _modelTextFitter.SetText(model.Id);
            _modelNavigationPositionLabel.text =
                (_navigation.ModelIndex + 1) +
                "/" +
                _catalog.Count;
            _socketTextFitter.SetText(CurrentSocketName);
            _contentTextFitter.SetText(CurrentContentLabel);
            _poseTextFitter.SetText(
                pose?.Name ?? string.Empty);
            VoxelPreviewModel inspectedModel = CurrentInspectedModel;
            bool hasPoses =
                IsPoseRowApplicable(grid, inspectedModel);
            bool hasSocketRow =
                IsSocketRowApplicable(grid, model);
            bool hasContentRow =
                IsContentRowApplicable(
                    grid,
                    _navigation.IsRootTarget,
                    CurrentRootSocket);
            _socketRow.style.display =
                hasSocketRow
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            _contentRow.style.display =
                hasContentRow
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            _poseRow.style.display =
                hasPoses
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            _previousPoseButton.SetEnabled(hasPoses);
            _nextPoseButton.SetEnabled(hasPoses);
            _previousSocketButton.SetEnabled(
                !grid && _navigation.HasSockets);
            _nextSocketButton.SetEnabled(
                !grid && _navigation.HasSockets);
            _previousContentButton.SetEnabled(
                hasContentRow && _navigation.HasContentChoices);
            _nextContentButton.SetEnabled(
                hasContentRow && _navigation.HasContentChoices);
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
                !grid);
            SetModeButton(
                _socketAutoButton,
                _navigation.SocketAuto,
                !grid && _navigation.HasSockets);
            SetModeButton(
                _contentAutoButton,
                _navigation.ContentAuto,
                hasContentRow && _navigation.HasContentChoices);
            SetModeButton(
                _poseAutoButton,
                _navigation.PoseAuto,
                hasPoses);
            SetCompactButtonActive(
                _referenceButton,
                _referenceVisible);
            _projectionButton.text =
                _cameraControl.Projection ==
                OrbitCameraProjection.Orthographic
                    ? "O"
                    : "P";
            SetCompactButtonActive(
                _projectionButton,
                _cameraControl.Projection ==
                OrbitCameraProjection.Orthographic);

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

            UpdateReferenceUi();
        }

        private static void SetModeButton(
            Button button,
            bool auto,
            bool enabled)
        {
            button.text = auto ? "A" : "-";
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
