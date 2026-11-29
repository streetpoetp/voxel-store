using System;
using Hero.Voxel.Actor.Editor;
using UnityEditor;
using UnityEngine;
using VoxelStore.Preview.Runtime;

namespace VoxelStore.Preview.Editor
{
    [InitializeOnLoad]
    internal static class VoxelPreviewEditorAdapter
    {
        private static VoxelPreviewController _controller;
        private static IDisposable _previewScope;
        private static VoxelPreviewMode _lastMode =
            (VoxelPreviewMode)byte.MaxValue;
        private static bool _inspectorOpened;

        static VoxelPreviewEditorAdapter()
        {
            EditorApplication.update -= Update;
            EditorApplication.update += Update;
            EditorApplication.playModeStateChanged -=
                OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged +=
                OnPlayModeStateChanged;
        }

        private static void Update()
        {
            if (!EditorApplication.isPlaying)
            {
                Reset();
                return;
            }

            if (_controller == null)
            {
                _controller =
                    UnityEngine.Object.FindFirstObjectByType<
                        VoxelPreviewController>();
            }
            if (_controller == null ||
                !_controller.IsInitialized)
                return;

            VoxelPreviewMode mode = _controller.Mode;
            if (mode != _lastMode)
            {
                _previewScope?.Dispose();
                _previewScope = null;
                _lastMode = mode;
            }

            if (mode != VoxelPreviewMode.Grid)
                return;

            if (_previewScope == null)
            {
                _previewScope =
                    VoxelRuntimeInspectionController.BeginPreview(
                        _controller.World);
            }

            if (!_inspectorOpened &&
                !Application.isBatchMode)
            {
                _inspectorOpened = true;
                VoxelRuntimeInspectionInspector.Open();
            }
        }

        private static void OnPlayModeStateChanged(
            PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingPlayMode ||
                state == PlayModeStateChange.EnteredEditMode)
            {
                Reset();
            }
        }

        private static void Reset()
        {
            _previewScope?.Dispose();
            _previewScope = null;
            _controller = null;
            _lastMode = (VoxelPreviewMode)byte.MaxValue;
            _inspectorOpened = false;
        }

        internal static bool HasPreviewScopeForTesting =>
            _previewScope != null;
    }
}
