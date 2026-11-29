using System;
using Hero.Camera.Control;
using Hero.Voxel.Render.Runtime.Unity;
using UnityEngine;
using UnityEngine.UIElements;

namespace VoxelStore.Preview.Runtime
{
    public sealed class RuntimeModelReviewerController :
        MonoBehaviour
    {
        public const string CatalogResourceName =
            "RuntimeModelReviewerCatalog";

        [SerializeField] private VoxelRenderWorld _world;
        [SerializeField] private OrbitCameraControl _cameraControl;
        [SerializeField] private UIDocument _uiDocument;

        private RuntimeModelReviewerCatalog _catalog;
        private RuntimeReviewerNavigation _navigation;
        private RuntimeModelReviewerSession _session;
        private RuntimeReviewerContext _preferredEquipmentContext =
            RuntimeReviewerContext.Mounted;
        private bool _initialized;
        private int _fitCount;

        private Label _modelLabel;
        private Label _clipLabel;
        private Label _positionLabel;
        private Toggle _autoplayToggle;
        private Toggle _autoNextToggle;
        private Button _projectionButton;
        private Button _contextButton;

        public bool IsInitialized => _initialized;
        public string CurrentModelId =>
            CurrentModel?.Id ?? string.Empty;
        public string CurrentClipName =>
            CurrentClip?.Name ?? string.Empty;
        public RuntimeReviewerContext CurrentContext =>
            _session?.Context ?? _preferredEquipmentContext;
        public bool AutoplayClips =>
            _navigation != null && _navigation.AutoplayClips;
        public bool AutoNextModel =>
            _navigation != null && _navigation.AutoNextModel;
        public int FitCount => _fitCount;
        public RuntimeModelReviewerSession Session => _session;
        public OrbitCameraControl CameraControl => _cameraControl;

        private RuntimeReviewerModel CurrentModel =>
            _catalog != null && _navigation != null
                ? _catalog.GetModel(_navigation.ModelIndex)
                : null;

        private RuntimeReviewerClip CurrentClip
        {
            get
            {
                RuntimeReviewerModel model = CurrentModel;
                if (model == null || _navigation == null)
                    return null;
                return model.Clips[_navigation.ClipIndex];
            }
        }

        public void Configure(
            VoxelRenderWorld world,
            OrbitCameraControl cameraControl,
            UIDocument uiDocument)
        {
            _world = world;
            _cameraControl = cameraControl;
            _uiDocument = uiDocument;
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
                _uiDocument == null)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer scene is missing world, Hero Camera, or UIDocument.");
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

            var clipCounts = new int[_catalog.Count];
            for (int i = 0; i < clipCounts.Length; i++)
                clipCounts[i] = _catalog.GetModel(i).Clips.Length;
            _navigation =
                new RuntimeReviewerNavigation(clipCounts);
            _session =
                new RuntimeModelReviewerSession(_world);

            BindUi();
            _initialized = true;
            LoadCurrentModel(autoFit: true);
            RefreshUi();
        }

        public void Tick(float deltaSeconds)
        {
            if (!_initialized)
                return;

            _session.Advance(deltaSeconds);
            RuntimeReviewerClip clip = CurrentClip;
            RuntimeReviewerAdvanceResult result =
                _navigation.AdvanceAutoplay(
                    deltaSeconds,
                    _session.ActiveTrack.SelectedClip.Duration,
                    clip.Loop);
            ApplyNavigationResult(result);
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

        public void PreviousClip()
        {
            ApplyNavigationResult(
                _navigation.MoveClip(-1));
        }

        public void NextClip()
        {
            ApplyNavigationResult(
                _navigation.MoveClip(1));
        }

        public void SetAutoplayClips(bool value)
        {
            _navigation.AutoplayClips = value;
            RefreshUi();
        }

        public void SetAutoNextModel(bool value)
        {
            _navigation.AutoNextModel = value;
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
                    PreviousClip();
                    return true;
                case KeyCode.RightArrow:
                    NextClip();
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
            SelectCurrentClip();
            if (autoFit)
                FitCurrent();
        }

        private void SelectCurrentClip()
        {
            _session.SelectClip(CurrentClip);
            _navigation.ResetClipClock();
            RefreshUi();
        }

        private void ApplyNavigationResult(
            RuntimeReviewerAdvanceResult result)
        {
            if (result == RuntimeReviewerAdvanceResult.None)
                return;
            if (result == RuntimeReviewerAdvanceResult.ModelChanged)
                LoadCurrentModel(autoFit: true);
            else
                SelectCurrentClip();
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
            _clipLabel = root.Q<Label>("clip-name");
            _positionLabel = root.Q<Label>("model-position");
            _autoplayToggle =
                root.Q<Toggle>("autoplay-clips");
            _autoNextToggle =
                root.Q<Toggle>("auto-next-model");
            _projectionButton =
                root.Q<Button>("projection");
            _contextButton =
                root.Q<Button>("context");

            RequireElement(_modelLabel, "model-name");
            RequireElement(_clipLabel, "clip-name");
            RequireElement(_positionLabel, "model-position");
            RequireElement(_autoplayToggle, "autoplay-clips");
            RequireElement(_autoNextToggle, "auto-next-model");
            RequireElement(_projectionButton, "projection");
            RequireElement(_contextButton, "context");

            root.Q<Button>("previous-model").clicked +=
                PreviousModel;
            root.Q<Button>("next-model").clicked +=
                NextModel;
            root.Q<Button>("previous-clip").clicked +=
                PreviousClip;
            root.Q<Button>("next-clip").clicked +=
                NextClip;
            root.Q<Button>("fit").clicked +=
                FitCurrent;
            _projectionButton.clicked +=
                ToggleProjection;
            _contextButton.clicked +=
                ToggleContext;
            _autoplayToggle.RegisterValueChangedCallback(
                change =>
                    SetAutoplayClips(change.newValue));
            _autoNextToggle.RegisterValueChangedCallback(
                change =>
                    SetAutoNextModel(change.newValue));

            root.RegisterCallback<PointerDownEvent>(
                OnRootPointerDown,
                TrickleDown.TrickleDown);
            root.focusable = true;
            root.Focus();
        }

        private void OnRootPointerDown(
            PointerDownEvent evt)
        {
            if (evt.clickCount >= 2 &&
                evt.target is VisualElement target &&
                target.GetFirstAncestorOfType<Button>() == null &&
                target.GetFirstAncestorOfType<Toggle>() == null)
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
            RuntimeReviewerClip clip = CurrentClip;

            _modelLabel.text = model.Id;
            _clipLabel.text = clip.Name;
            _positionLabel.text =
                (_navigation.ModelIndex + 1) +
                " / " +
                _catalog.Count;
            _autoplayToggle.SetValueWithoutNotify(
                _navigation.AutoplayClips);
            _autoNextToggle.SetValueWithoutNotify(
                _navigation.AutoNextModel);
            _projectionButton.text =
                _cameraControl.Projection ==
                OrbitCameraProjection.Orthographic
                    ? "Orthographic"
                    : "Perspective";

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
