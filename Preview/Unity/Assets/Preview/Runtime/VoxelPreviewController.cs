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

        public void RefitCurrent() =>
            Refit(_label.resolvedStyle.width);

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
        private Label _positionLabel;
        private Label _modelKeyLabel;
        private Label _socketKeyLabel;
        private Label _contentKeyLabel;
        private Label _poseKeyLabel;
        private DropdownField _modelSelector;
        private DropdownField _socketSelector;
        private DropdownField _contentSelector;
        private DropdownField _poseSelector;
        private Label _modelNavigationPositionLabel;
        private Label _trisLabel;
        private VisualElement _viewportIdentity;
        private VisualElement _socketRow;
        private VisualElement _contentRow;
        private VisualElement _poseRow;
        private Button _previousModelButton;
        private Button _nextModelButton;
        private Button _previousSocketButton;
        private Button _nextSocketButton;
        private Button _previousContentButton;
        private Button _nextContentButton;
        private Button _previousPoseButton;
        private Button _nextPoseButton;
        private Button _modelAutoButton;
        private Button _socketAutoButton;
        private Button _contentAutoButton;
        private Button _poseAutoButton;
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
        private VoxelPreviewTextFitter _modelSelectorTextFitter;
        private VoxelPreviewTextFitter _socketSelectorTextFitter;
        private VoxelPreviewTextFitter _contentSelectorTextFitter;
        private VoxelPreviewTextFitter _poseSelectorTextFitter;
        private readonly List<string> _modelSelectorChoices =
            new List<string>();
        private readonly List<string> _socketSelectorChoices =
            new List<string>();
        private readonly List<string> _contentSelectorChoices =
            new List<string>();
        private readonly List<string> _poseSelectorChoices =
            new List<string>();
        private bool _syncingSelectors;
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
        public VoxelPreviewLabelDensity RowLabelDensity =>
            _rowLabelDensity;
        public VoxelPreviewLabelDensity ToolLabelDensity =>
            _toolLabelDensity;
        public int ResponsiveLayoutApplyCount =>
            _responsiveLayoutApplyCount;
        public int ModelSelectorChoiceCount =>
            _modelSelectorChoices.Count;
        public int SocketSelectorChoiceCount =>
            _socketSelectorChoices.Count;
        public int ContentSelectorChoiceCount =>
            _contentSelectorChoices.Count;
        public int PoseSelectorChoiceCount =>
            _poseSelectorChoices.Count;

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

        private void RefreshSelectors()
        {
            if (_modelSelector == null ||
                _socketSelector == null ||
                _contentSelector == null ||
                _poseSelector == null ||
                _navigation == null)
            {
                return;
            }

            _syncingSelectors = true;
            try
            {
                _modelSelectorChoices.Clear();
                IReadOnlyList<VoxelPreviewModel> models =
                    _catalog.Models;
                for (int i = 0; i < models.Count; i++)
                    _modelSelectorChoices.Add(models[i].Id);
                _modelSelector.choices = _modelSelectorChoices;
                _modelSelector.SetValueWithoutNotify(CurrentModel.Id);
                _modelSelector.tooltip = CurrentModel.Id;

                _socketSelectorChoices.Clear();
                _socketSelectorChoices.Add("Root");
                VoxelPreviewRootSocket[] sockets =
                    CurrentModel?.RootSockets ??
                    Array.Empty<VoxelPreviewRootSocket>();
                for (int i = 0; i < sockets.Length; i++)
                    _socketSelectorChoices.Add(sockets[i].Frame);
                _socketSelector.choices = _socketSelectorChoices;
                int socketSelection = Mathf.Clamp(
                    _navigation.StructuralTargetIndex,
                    0,
                    _socketSelectorChoices.Count - 1);
                _socketSelector.SetValueWithoutNotify(
                    _socketSelectorChoices[socketSelection]);
                _socketSelector.tooltip = CurrentSocketName;

                _contentSelectorChoices.Clear();
                _contentSelectorChoices.Add("-");
                VoxelPreviewRootSocket socket = CurrentRootSocket;
                VoxelPreviewSocketChoice[] choices =
                    socket?.Choices ??
                    Array.Empty<VoxelPreviewSocketChoice>();
                for (int i = 0; i < choices.Length; i++)
                {
                    _contentSelectorChoices.Add(
                        VoxelPreviewResponsiveUi
                            .FormatContentAuthoritative(choices[i]));
                }
                _contentSelector.choices = _contentSelectorChoices;
                int contentSelection = Mathf.Clamp(
                    _navigation.CurrentContentIndex,
                    0,
                    _contentSelectorChoices.Count - 1);
                _contentSelector.SetValueWithoutNotify(
                    _contentSelectorChoices[contentSelection]);
                _contentSelector.tooltip = CurrentContentLabel;

                _poseSelectorChoices.Clear();
                VoxelPreviewModel inspectedModel = CurrentInspectedModel;
                VoxelPreviewPose[] poses =
                    inspectedModel?.Poses ??
                    Array.Empty<VoxelPreviewPose>();
                for (int i = 0; i < poses.Length; i++)
                    _poseSelectorChoices.Add(poses[i].Name);
                if (_poseSelectorChoices.Count == 0)
                    _poseSelectorChoices.Add("-");
                _poseSelector.choices = _poseSelectorChoices;
                string poseName = CurrentPose?.Name ?? "-";
                _poseSelector.SetValueWithoutNotify(poseName);
                _poseSelector.tooltip = poseName;

                _modelSelectorTextFitter?.RefitCurrent();
                _socketSelectorTextFitter?.RefitCurrent();
                _contentSelectorTextFitter?.RefitCurrent();
                _poseSelectorTextFitter?.RefitCurrent();
            }
            finally
            {
                _syncingSelectors = false;
            }
        }

        private void OnModelSelectorChanged(ChangeEvent<string> evt)
        {
            if (_syncingSelectors)
                return;
            int index = _modelSelectorChoices.IndexOf(evt.newValue);
            if (index >= 0)
                SelectModelIndex(index);
        }

        private void OnSocketSelectorChanged(ChangeEvent<string> evt)
        {
            if (_syncingSelectors)
                return;
            int index = _socketSelectorChoices.IndexOf(evt.newValue);
            if (index >= 0)
                SelectSocketTarget(index);
        }

        private void OnContentSelectorChanged(ChangeEvent<string> evt)
        {
            if (_syncingSelectors)
                return;
            int index = _contentSelectorChoices.IndexOf(evt.newValue);
            if (index >= 0)
                SelectContentIndex(index);
        }

        private void OnPoseSelectorChanged(ChangeEvent<string> evt)
        {
            if (_syncingSelectors)
                return;
            int index = _poseSelectorChoices.IndexOf(evt.newValue);
            if (index >= 0)
                SelectPoseIndex(index);
        }

        private string FormatSelectedSocketValue(string value) =>
            VoxelPreviewResponsiveUi.FormatSocket(
                value,
                _rowLabelDensity);

        private string FormatSelectedContentValue(string value)
        {
            int index = _contentSelectorChoices.IndexOf(value);
            if (index <= 0)
                return "-";
            VoxelPreviewSocketChoice[] choices =
                CurrentRootSocket?.Choices ??
                Array.Empty<VoxelPreviewSocketChoice>();
            int choiceIndex = index - 1;
            return choiceIndex >= 0 && choiceIndex < choices.Length
                ? VoxelPreviewResponsiveUi.FormatContent(
                    choices[choiceIndex],
                    choices)
                : value;
        }

        private static string FormatContentListItem(string value) =>
            value ?? string.Empty;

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
            _modelSelectorTextFitter?.Dispose();
            _modelSelectorTextFitter = null;
            _socketSelectorTextFitter?.Dispose();
            _socketSelectorTextFitter = null;
            _contentSelectorTextFitter?.Dispose();
            _contentSelectorTextFitter = null;
            _poseSelectorTextFitter?.Dispose();
            _poseSelectorTextFitter = null;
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
                _navigation.MovePose(-1));
        }

        public void NextPose()
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.MovePose(1));
        }

        public void SelectPoseIndex(int index)
        {
            if (_state.Mode != VoxelPreviewMode.Focus)
                return;
            ApplyNavigationResult(
                _navigation.SelectPose(index));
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
            _positionLabel = root.Q<Label>("model-position");
            _modelKeyLabel = root.Q<Label>("model-key");
            _socketKeyLabel = root.Q<Label>("socket-key");
            _contentKeyLabel = root.Q<Label>("content-key");
            _poseKeyLabel = root.Q<Label>("pose-key");
            _modelSelector = root.Q<DropdownField>("model-selector");
            _socketSelector = root.Q<DropdownField>("socket-selector");
            _contentSelector = root.Q<DropdownField>("content-selector");
            _poseSelector = root.Q<DropdownField>("pose-selector");
            _modelNavigationPositionLabel =
                root.Q<Label>("model-navigation-position");
            _viewportIdentity =
                root.Q<VisualElement>("viewport-identity");
            _socketRow = root.Q<VisualElement>("socket-row");
            _contentRow = root.Q<VisualElement>("content-row");
            _poseRow = root.Q<VisualElement>("pose-row");
            _previousModelButton = root.Q<Button>("previous-model");
            _nextModelButton = root.Q<Button>("next-model");
            _previousSocketButton = root.Q<Button>("previous-socket");
            _nextSocketButton = root.Q<Button>("next-socket");
            _previousContentButton = root.Q<Button>("previous-content");
            _nextContentButton = root.Q<Button>("next-content");
            _previousPoseButton = root.Q<Button>("previous-pose");
            _nextPoseButton = root.Q<Button>("next-pose");
            _modelAutoButton = root.Q<Button>("model-auto");
            _socketAutoButton = root.Q<Button>("socket-auto");
            _contentAutoButton = root.Q<Button>("content-auto");
            _poseAutoButton = root.Q<Button>("pose-auto");
            _referenceButton = root.Q<Button>("reference");
            _projectionButton =
                root.Q<Button>("projection");
            _fitButton = root.Q<Button>("fit");
            _toolStrip = root.Q<VisualElement>("tool-strip");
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
            RequireElement(_positionLabel, "model-position");
            RequireElement(_modelKeyLabel, "model-key");
            RequireElement(_socketKeyLabel, "socket-key");
            RequireElement(_contentKeyLabel, "content-key");
            RequireElement(_poseKeyLabel, "pose-key");
            RequireElement(_modelSelector, "model-selector");
            RequireElement(_socketSelector, "socket-selector");
            RequireElement(_contentSelector, "content-selector");
            RequireElement(_poseSelector, "pose-selector");
            RequireElement(
                _modelNavigationPositionLabel,
                "model-navigation-position");
            RequireElement(_viewportIdentity, "viewport-identity");
            RequireElement(_socketRow, "socket-row");
            RequireElement(_contentRow, "content-row");
            RequireElement(_poseRow, "pose-row");
            RequireElement(_previousModelButton, "previous-model");
            RequireElement(_nextModelButton, "next-model");
            RequireElement(_previousSocketButton, "previous-socket");
            RequireElement(_nextSocketButton, "next-socket");
            RequireElement(_previousContentButton, "previous-content");
            RequireElement(_nextContentButton, "next-content");
            RequireElement(_previousPoseButton, "previous-pose");
            RequireElement(_nextPoseButton, "next-pose");
            RequireElement(_modelAutoButton, "model-auto");
            RequireElement(_socketAutoButton, "socket-auto");
            RequireElement(_contentAutoButton, "content-auto");
            RequireElement(_poseAutoButton, "pose-auto");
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
            RequireElement(
                _bottomDeck,
                "bottom-interaction-deck");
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

            _previousModelButton.clicked += PreviousModel;
            _nextModelButton.clicked += NextModel;
            _previousSocketButton.clicked += PreviousSocket;
            _nextSocketButton.clicked += NextSocket;
            _previousContentButton.clicked += PreviousContent;
            _nextContentButton.clicked += NextContent;
            _previousPoseButton.clicked += PreviousPose;
            _nextPoseButton.clicked += NextPose;
            _fitButton.clicked += FitCurrent;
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
            _modelSelector.RegisterValueChangedCallback(
                OnModelSelectorChanged);
            _socketSelector.RegisterValueChangedCallback(
                OnSocketSelectorChanged);
            _contentSelector.RegisterValueChangedCallback(
                OnContentSelectorChanged);
            _poseSelector.RegisterValueChangedCallback(
                OnPoseSelectorChanged);
            _modelSelector.formatSelectedValueCallback = value => value;
            _modelSelector.formatListItemCallback = value => value;
            _socketSelector.formatSelectedValueCallback =
                FormatSelectedSocketValue;
            _socketSelector.formatListItemCallback =
                value => value;
            _contentSelector.formatSelectedValueCallback =
                FormatSelectedContentValue;
            _contentSelector.formatListItemCallback =
                FormatContentListItem;
            _poseSelector.formatSelectedValueCallback = value => value;
            _poseSelector.formatListItemCallback = value => value;

            Label modelSelectedText =
                _modelSelector.Q<Label>(
                    className: "unity-base-popup-field__text");
            Label poseSelectedText =
                _poseSelector.Q<Label>(
                    className: "unity-base-popup-field__text");
            if (modelSelectedText != null)
            {
                _modelSelectorTextFitter =
                    new VoxelPreviewTextFitter(modelSelectedText);
            }
            if (poseSelectedText != null)
            {
                _poseSelectorTextFitter =
                    new VoxelPreviewTextFitter(poseSelectedText);
            }
            Label socketSelectedText =
                _socketSelector.Q<Label>(
                    className: "unity-base-popup-field__text");
            Label contentSelectedText =
                _contentSelector.Q<Label>(
                    className: "unity-base-popup-field__text");
            if (socketSelectedText != null)
            {
                _socketSelectorTextFitter =
                    new VoxelPreviewTextFitter(
                        socketSelectedText,
                        preferredSize: 15f,
                        minimumSize: 12f);
            }
            if (contentSelectedText != null)
            {
                _contentSelectorTextFitter =
                    new VoxelPreviewTextFitter(
                        contentSelectedText,
                        preferredSize: 15f,
                        minimumSize: 12f);
            }
            _bottomDeck.RegisterCallback<GeometryChangedEvent>(
                OnResponsiveGeometryChanged);
            _toolStrip.RegisterCallback<GeometryChangedEvent>(
                OnResponsiveGeometryChanged);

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
            _modelNavigationPositionLabel.text =
                (_navigation.ModelIndex + 1) +
                "/" +
                _catalog.Count;
            RefreshSelectors();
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
            bool hasModelChoices = _catalog.Count > 1;
            bool hasSocketChoices =
                !grid && _navigation.CurrentStructuralTargetCount > 1;
            bool hasContentChoices =
                hasContentRow && _navigation.CurrentContentCount > 1;
            bool hasPoseChoices =
                hasPoses && _navigation.CurrentPoseCount > 1;
            _modelSelector.SetEnabled(!grid && hasModelChoices);
            _previousModelButton.SetEnabled(!grid && hasModelChoices);
            _nextModelButton.SetEnabled(!grid && hasModelChoices);
            _socketSelector.SetEnabled(hasSocketChoices);
            _previousSocketButton.SetEnabled(hasSocketChoices);
            _nextSocketButton.SetEnabled(hasSocketChoices);
            _contentSelector.SetEnabled(hasContentChoices);
            _previousContentButton.SetEnabled(hasContentChoices);
            _nextContentButton.SetEnabled(hasContentChoices);
            _poseSelector.SetEnabled(hasPoseChoices);
            _previousPoseButton.SetEnabled(hasPoseChoices);
            _nextPoseButton.SetEnabled(hasPoseChoices);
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
            SetCompactButtonActive(
                _projectionButton,
                _cameraControl.Projection ==
                OrbitCameraProjection.Orthographic);
            UpdateResponsiveControlText();
            InvalidateResponsiveLayout(displayChanged: true);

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

        private void SetModeButton(
            Button button,
            bool auto,
            bool enabled)
        {
            button.text = ModeText(auto, _rowLabelDensity);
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

                _rowLabelDensity =
                    VoxelPreviewResponsiveUi.ChooseDensity(
                        deckWidth,
                        ComputeRowRequiredWidth(VoxelPreviewLabelDensity.Full),
                        ComputeRowRequiredWidth(VoxelPreviewLabelDensity.Compact),
                        ComputeRowRequiredWidth(VoxelPreviewLabelDensity.Tight),
                        _rowLabelDensity);
                _toolLabelDensity =
                    VoxelPreviewResponsiveUi.ChooseDensity(
                        toolWidth,
                        ComputeToolRequiredWidth(VoxelPreviewLabelDensity.Full),
                        ComputeToolRequiredWidth(VoxelPreviewLabelDensity.Compact),
                        ComputeToolRequiredWidth(VoxelPreviewLabelDensity.Tight),
                        _toolLabelDensity);

                UpdateResponsiveControlText();
                ApplyResponsiveControlWidths();
                RefreshSelectorDisplay();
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
            if (_navigation.HasSockets)
                mask |= 2;
            if (!_navigation.IsRootTarget)
                mask |= 4;
            if (_navigation.HasPoses)
                mask |= 8;
            return mask;
        }

        private float ComputeRowRequiredWidth(VoxelPreviewLabelDensity density)
        {
            string key = density == VoxelPreviewLabelDensity.Full
                ? "Content"
                : "C";
            float keyWidth = MeasureText(_contentKeyLabel, key) + 10f;
            float modeWidth = Mathf.Max(
                    MeasureText(_modelAutoButton, ModeText(true, density)),
                    MeasureText(_modelAutoButton, ModeText(false, density))) +
                16f;
            float valueMinimum = density switch
            {
                VoxelPreviewLabelDensity.Full => 240f,
                VoxelPreviewLabelDensity.Compact => 180f,
                _ => 120f
            };
            const float transportChrome = 118f;
            return keyWidth + modeWidth + valueMinimum + transportChrome;
        }

        private float ComputeToolRequiredWidth(VoxelPreviewLabelDensity density)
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
            _socketKeyLabel.text = fullRows ? "Socket" : "S";
            _contentKeyLabel.text = fullRows ? "Content" : "C";
            _poseKeyLabel.text = fullRows ? "Pose" : "P";

            _modelAutoButton.text =
                ModeText(_navigation.ModelAuto, _rowLabelDensity);
            _socketAutoButton.text =
                ModeText(_navigation.SocketAuto, _rowLabelDensity);
            _contentAutoButton.text =
                ModeText(_navigation.ContentAuto, _rowLabelDensity);
            _poseAutoButton.text =
                ModeText(_navigation.PoseAuto, _rowLabelDensity);

            ToolLabels(
                _toolLabelDensity,
                out string grid,
                out string orthographic,
                out string perspective,
                out string reference,
                out string fit);
            _gridButton.text = grid;
            _projectionButton.text =
                _cameraControl.Projection == OrbitCameraProjection.Orthographic
                    ? orthographic
                    : perspective;
            _referenceButton.text = reference;
            _fitButton.text = fit;
        }

        private void ApplyResponsiveControlWidths()
        {
            float keyWidth = Mathf.Max(
                20f,
                Mathf.Max(
                    Mathf.Max(
                        MeasureText(_modelKeyLabel, _modelKeyLabel.text),
                        MeasureText(_socketKeyLabel, _socketKeyLabel.text)),
                    Mathf.Max(
                        MeasureText(_contentKeyLabel, _contentKeyLabel.text),
                        MeasureText(_poseKeyLabel, _poseKeyLabel.text))) + 10f);
            SetWidth(_modelKeyLabel, keyWidth);
            SetWidth(_socketKeyLabel, keyWidth);
            SetWidth(_contentKeyLabel, keyWidth);
            SetWidth(_poseKeyLabel, keyWidth);

            float modeWidth = Mathf.Max(
                    30f,
                    Mathf.Max(
                        MeasureText(
                            _modelAutoButton,
                            ModeText(true, _rowLabelDensity)),
                        MeasureText(
                            _modelAutoButton,
                            ModeText(false, _rowLabelDensity))) + 16f);
            SetWidth(_modelAutoButton, modeWidth);
            SetWidth(_socketAutoButton, modeWidth);
            SetWidth(_contentAutoButton, modeWidth);
            SetWidth(_poseAutoButton, modeWidth);

            SetWidth(
                _gridButton,
                Mathf.Max(34f, MeasureText(_gridButton, _gridButton.text) + 20f));
            SetWidth(
                _projectionButton,
                Mathf.Max(34f, MeasureText(_projectionButton, _projectionButton.text) + 20f));
            SetWidth(
                _referenceButton,
                Mathf.Max(34f, MeasureText(_referenceButton, _referenceButton.text) + 20f));
            SetWidth(
                _fitButton,
                Mathf.Max(34f, MeasureText(_fitButton, _fitButton.text) + 20f));
        }

        private void RefreshSelectorDisplay()
        {
            if (_modelSelector != null &&
                !string.IsNullOrEmpty(_modelSelector.value))
            {
                _modelSelector.SetValueWithoutNotify(_modelSelector.value);
            }
            if (_socketSelector != null &&
                !string.IsNullOrEmpty(_socketSelector.value))
            {
                _socketSelector.SetValueWithoutNotify(_socketSelector.value);
            }
            if (_contentSelector != null &&
                !string.IsNullOrEmpty(_contentSelector.value))
            {
                _contentSelector.SetValueWithoutNotify(_contentSelector.value);
            }
            if (_poseSelector != null &&
                !string.IsNullOrEmpty(_poseSelector.value))
            {
                _poseSelector.SetValueWithoutNotify(_poseSelector.value);
            }
            _modelSelectorTextFitter?.RefitCurrent();
            _socketSelectorTextFitter?.RefitCurrent();
            _contentSelectorTextFitter?.RefitCurrent();
            _poseSelectorTextFitter?.RefitCurrent();
        }

        private static string ModeText(
            bool auto,
            VoxelPreviewLabelDensity density)
        {
            if (density == VoxelPreviewLabelDensity.Full)
                return auto ? "Auto" : "Manual";
            if (density == VoxelPreviewLabelDensity.Compact)
                return auto ? "A" : "M";
            return auto ? "A" : "-";
        }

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
            InvalidateResponsiveLayout(displayChanged: false);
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
