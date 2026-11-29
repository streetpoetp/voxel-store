using System;
using System.Collections.Generic;
using System.Globalization;
using Hero.Camera.Control;
using Hero.Voxel.Render.Runtime.Unity;
using UnityEngine;
using UnityEngine.UIElements;

namespace VoxelStore.Preview.Runtime
{
    public readonly struct RuntimeReviewerSafeAreaInsets
    {
        public RuntimeReviewerSafeAreaInsets(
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

        public static RuntimeReviewerSafeAreaInsets Zero =>
            new RuntimeReviewerSafeAreaInsets(
                0f,
                0f,
                0f,
                0f);
    }

    public sealed class RuntimeModelReviewerController :
        MonoBehaviour
    {
        public const string CatalogResourceName =
            "RuntimeModelReviewerCatalog";

        [SerializeField] private VoxelRenderWorld _world;
        [SerializeField] private OrbitCameraControl _cameraControl;
        [SerializeField] private UIDocument _uiDocument;
        [SerializeField] private RuntimeReviewerSpatialReference _spatialReference;
        [SerializeField] private RuntimeReviewerGameStage _gameStage;
        [SerializeField] private PanelSettings _panelSettings;
        [SerializeField] private VisualTreeAsset _visualTreeAsset;

        private RuntimeModelReviewerCatalog _catalog;
        private RuntimeReviewerNavigation _navigation;
        private RuntimeModelReviewerSession _session;
        private RuntimeReviewerContext _preferredEquipmentContext =
            RuntimeReviewerContext.Mounted;
        private readonly List<Label> _rulerLabels =
            new List<Label>();
        private bool _initialized;
        private bool _referenceVisible = true;
        private int _fitCount;

        private Label _modelLabel;
        private Label _poseLabel;
        private Label _positionLabel;
        private Toggle _autoplayToggle;
        private Toggle _autoNextToggle;
        private Toggle _referenceToggle;
        private Button _projectionButton;
        private Button _contextButton;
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
        private RuntimeReviewerSafeAreaInsets _safeAreaInsets;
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
        public RuntimeReviewerContext CurrentContext =>
            _session?.Context ?? _preferredEquipmentContext;
        public bool AutoplayPoses =>
            _navigation != null && _navigation.AutoplayPoses;
        public bool AutoNextModel =>
            _navigation != null && _navigation.AutoNextModel;
        public bool ReferenceVisible => _referenceVisible;
        public int FitCount => _fitCount;
        public RuntimeModelReviewerSession Session => _session;
        public OrbitCameraControl CameraControl => _cameraControl;
        public RuntimeReviewerSpatialReference SpatialReference =>
            _spatialReference;
        public RuntimeReviewerGameStage GameStage =>
            _gameStage;
        public RuntimeReviewerSafeAreaInsets SafeAreaInsets =>
            _safeAreaInsets;
        public float BottomSafeAreaInset =>
            _safeAreaInsets.Bottom;

        private RuntimeReviewerModel CurrentModel =>
            _catalog != null && _navigation != null
                ? _catalog.GetModel(_navigation.ModelIndex)
                : null;

        private RuntimeReviewerPose CurrentPose
        {
            get
            {
                RuntimeReviewerModel model = CurrentModel;
                if (model == null || _navigation == null)
                    return null;
                return model.Poses[_navigation.PoseIndex];
            }
        }

        public void Configure(
            VoxelRenderWorld world,
            OrbitCameraControl cameraControl,
            UIDocument uiDocument,
            RuntimeReviewerSpatialReference spatialReference,
            RuntimeReviewerGameStage gameStage,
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
            RuntimeModelReviewerCatalog catalog)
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
                    GetComponent<RuntimeReviewerSpatialReference>();
            if (_gameStage == null)
                _gameStage =
                    GetComponent<RuntimeReviewerGameStage>();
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
            _session?.Dispose();
            _session = null;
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
                    Resources.Load<RuntimeModelReviewerCatalog>(
                        CatalogResourceName);
            }
            if (_catalog == null)
            {
                throw new InvalidOperationException(
                    "Prepared RuntimeModelReviewerCatalog is unavailable.");
            }
            _catalog.Validate();

            var poseCounts = new int[_catalog.Count];
            for (int i = 0; i < poseCounts.Length; i++)
                poseCounts[i] = _catalog.GetModel(i).Poses.Length;
            _navigation =
                new RuntimeReviewerNavigation(poseCounts);
            _session =
                new RuntimeModelReviewerSession(_world);

            BindUi();
            _initialized = true;
            LoadCurrentModel(autoFit: true);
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

            _session.Advance(deltaSeconds);
            RuntimeReviewerPose clip = CurrentPose;
            RuntimeReviewerAdvanceResult result =
                _navigation.AdvanceAutoplay(
                    deltaSeconds,
                    _session.ActiveTrack.SelectedClip.Duration,
                    clip.Loop);
            ApplyNavigationResult(result);
            UpdateReferenceUi();
        }

        public void PreviousModel()
        {
            ApplyNavigationResult(
                _navigation.MoveModel(-1));
        }

        public void NextModel()
        {
            ApplyNavigationResult(
                _navigation.MoveModel(1));
        }

        public void PreviousPose()
        {
            ApplyNavigationResult(
                _navigation.MovePose(-1));
        }

        public void NextPose()
        {
            ApplyNavigationResult(
                _navigation.MovePose(1));
        }

        public void SetAutoplayPoses(bool value)
        {
            _navigation.AutoplayPoses = value;
            RefreshUi();
        }

        public void SetAutoNextModel(bool value)
        {
            _navigation.AutoNextModel = value;
            RefreshUi();
        }

        public void SetReferenceVisible(bool value)
        {
            _referenceVisible = value;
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
            if (!_initialized || !_session.HasSubject)
                return;
            _cameraControl.Fit(
                _session.ComputeMotionEnvelope(),
                1.18f);
            _fitCount++;
        }

        public void ToggleContext()
        {
            RuntimeReviewerModel model = CurrentModel;
            if (model == null ||
                model.Kind != RuntimeReviewerModelKind.Equipment ||
                !model.SupportsMountedContext)
            {
                return;
            }

            _preferredEquipmentContext =
                _session.Context ==
                RuntimeReviewerContext.Mounted
                    ? RuntimeReviewerContext.Isolated
                    : RuntimeReviewerContext.Mounted;
            LoadCurrentModel(autoFit: true);
            RefreshUi();
        }

        public bool HandleNavigationKey(KeyCode key)
        {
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
            if (clickCount >= 2)
                FitCurrent();
        }

        private void LoadCurrentModel(bool autoFit)
        {
            RuntimeReviewerModel model = CurrentModel;
            RuntimeReviewerContext context =
                model.Kind == RuntimeReviewerModelKind.Avatar
                    ? RuntimeReviewerContext.Mounted
                    : _preferredEquipmentContext;
            _session.Load(model, context);
            SelectCurrentPose();
            Bounds envelope =
                _session.ComputeMotionEnvelope();
            _gameStage.Configure(envelope);
            ConfigureSpatialReference(envelope);
            if (autoFit)
                FitCurrent();
            RefreshUi();
        }

        private void SelectCurrentPose()
        {
            _session.SelectPose(CurrentPose);
            _navigation.ResetPoseClock();
            RefreshUi();
        }

        private void ConfigureSpatialReference(
            Bounds envelope)
        {
            _spatialReference.Configure(
                envelope,
                _session.ReferenceMetrics);
            _spatialReference.SetReferenceVisible(
                _referenceVisible);
            RebuildRulerLabels();
            UpdateReferenceUi();
        }

        private void ApplyNavigationResult(
            RuntimeReviewerAdvanceResult result)
        {
            if (result == RuntimeReviewerAdvanceResult.None)
                return;
            if (result == RuntimeReviewerAdvanceResult.ModelChanged)
                LoadCurrentModel(autoFit: true);
            else
                SelectCurrentPose();
            RefreshUi();
        }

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
            _autoplayToggle =
                root.Q<Toggle>("autoplay-poses");
            _autoNextToggle =
                root.Q<Toggle>("auto-next-model");
            _referenceToggle =
                root.Q<Toggle>("reference");
            _projectionButton =
                root.Q<Button>("projection");
            _contextButton =
                root.Q<Button>("context");
            _sizeLabel =
                root.Q<Label>("model-size");
            _vpuLabel =
                root.Q<Label>("model-vpu");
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

            RequireElement(_modelLabel, "model-name");
            RequireElement(_poseLabel, "pose-name");
            RequireElement(_positionLabel, "model-position");
            RequireElement(_autoplayToggle, "autoplay-poses");
            RequireElement(_autoNextToggle, "auto-next-model");
            RequireElement(_referenceToggle, "reference");
            RequireElement(_projectionButton, "projection");
            RequireElement(_contextButton, "context");
            RequireElement(_sizeLabel, "model-size");
            RequireElement(_vpuLabel, "model-vpu");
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

            root.Q<Button>("previous-model").clicked +=
                PreviousModel;
            root.Q<Button>("next-model").clicked +=
                NextModel;
            root.Q<Button>("previous-pose").clicked +=
                PreviousPose;
            root.Q<Button>("next-pose").clicked +=
                NextPose;
            root.Q<Button>("fit").clicked +=
                FitCurrent;
            _projectionButton.clicked +=
                ToggleProjection;
            _contextButton.clicked +=
                ToggleContext;
            _autoplayToggle.RegisterValueChangedCallback(
                change =>
                    SetAutoplayPoses(change.newValue));
            _autoNextToggle.RegisterValueChangedCallback(
                change =>
                    SetAutoNextModel(change.newValue));
            _referenceToggle.RegisterValueChangedCallback(
                change =>
                    SetReferenceVisible(change.newValue));

            root.RegisterCallback<PointerDownEvent>(
                OnRootPointerDown,
                TrickleDown.TrickleDown);
            root.focusable = true;
            root.Focus();
            UpdateSafeAreaLayout();
        }

        private void OnRootPointerDown(
            PointerDownEvent evt)
        {
            if (evt.clickCount >= 2 &&
                evt.target is VisualElement target &&
                target.GetFirstAncestorOfType<Button>() == null &&
                target.GetFirstAncestorOfType<Toggle>() == null &&
                !IsInside(target, _bottomDeck))
            {
                HandleViewportClick(evt.clickCount);
            }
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
            RuntimeReviewerModel model = CurrentModel;
            RuntimeReviewerPose clip = CurrentPose;

            _modelLabel.text = model.Id;
            _poseLabel.text = clip.Name;
            _positionLabel.text =
                (_navigation.ModelIndex + 1) +
                " / " +
                _catalog.Count;
            _modelNavigationLabel.text =
                model.Id +
                "  ·  " +
                (_navigation.ModelIndex + 1) +
                " / " +
                _catalog.Count;
            _autoplayToggle.SetValueWithoutNotify(
                _navigation.AutoplayPoses);
            _autoNextToggle.SetValueWithoutNotify(
                _navigation.AutoNextModel);
            _referenceToggle.SetValueWithoutNotify(
                _referenceVisible);
            _projectionButton.text =
                _cameraControl.Projection ==
                OrbitCameraProjection.Orthographic
                    ? "Orthographic"
                    : "Perspective";

            if (_session != null &&
                _session.HasReferenceMetrics)
            {
                RuntimeReviewerReferenceMetrics metrics =
                    _session.ReferenceMetrics;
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
                _facingLabel.text =
                    "Facing -Z Forward";
            }

            bool canToggleContext =
                model.Kind ==
                RuntimeReviewerModelKind.Equipment &&
                model.SupportsMountedContext;
            _contextButton.SetEnabled(canToggleContext);
            _contextButton.text =
                model.Kind ==
                RuntimeReviewerModelKind.Equipment
                    ? _session.Context.ToString()
                    : "Mounted";
            UpdateReferenceUi();
        }

        public static RuntimeReviewerSafeAreaInsets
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
                return RuntimeReviewerSafeAreaInsets.Zero;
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

            return new RuntimeReviewerSafeAreaInsets(
                xMin * horizontalScale,
                (screenHeight - yMax) * verticalScale,
                (screenWidth - xMax) * horizontalScale,
                yMin * verticalScale);
        }

        public static float ComputeInteractionDeckMaxHeight(
            float panelHeight,
            RuntimeReviewerSafeAreaInsets insets)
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
            return usableHeight * 0.4f;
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
                18f + _safeAreaInsets.Left;
            root.style.paddingTop =
                18f + _safeAreaInsets.Top;
            root.style.paddingRight =
                18f + _safeAreaInsets.Right;
            root.style.paddingBottom =
                18f + _safeAreaInsets.Bottom;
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
                RuntimeReviewerSpatialReference
                    .ProjectWorldDirection(
                        camera,
                        RuntimeReviewerSpatialReference.WorldRight));
            PositionCompassLabel(
                _compassYLabel,
                RuntimeReviewerSpatialReference
                    .ProjectWorldDirection(
                        camera,
                        RuntimeReviewerSpatialReference.WorldUp));
            PositionCompassLabel(
                _compassZLabel,
                RuntimeReviewerSpatialReference
                    .ProjectWorldDirection(
                        camera,
                        RuntimeReviewerSpatialReference.WorldForward));
        }

        private static void PositionWorldLabel(
            Label label,
            Vector3 worldPoint,
            Camera camera,
            float width,
            float height)
        {
            if (!RuntimeReviewerSpatialReference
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
