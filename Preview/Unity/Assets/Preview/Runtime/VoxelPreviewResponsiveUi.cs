using System;
using System.Collections.Generic;

namespace VoxelStore.Preview.Runtime
{
    public enum VoxelPreviewLabelDensity : byte
    {
        Full = 0,
        Compact = 1,
        Tight = 2
    }

    public static class VoxelPreviewResponsiveUi
    {
        public const float DensityHysteresis = 4f;
        public const float VisualChoiceCellWidth = 116f;
        public const float VisualChoiceCellHeight = 92f;
        public const float TextChoiceCellWidth = 124f;
        public const float TextChoiceCellHeight = 20f;

        public static string FormatCompactFrame(string frame) =>
            string.IsNullOrWhiteSpace(frame)
                ? string.Empty
                : FormatSocket(frame, VoxelPreviewLabelDensity.Tight);

        public static VoxelPreviewLabelDensity ChooseDensity(
            float availableWidth,
            float fullRequiredWidth,
            float compactRequiredWidth,
            float tightRequiredWidth,
            VoxelPreviewLabelDensity current,
            float hysteresis = DensityHysteresis)
        {
            if (!float.IsFinite(availableWidth) ||
                !float.IsFinite(fullRequiredWidth) ||
                !float.IsFinite(compactRequiredWidth) ||
                !float.IsFinite(tightRequiredWidth) ||
                availableWidth < 0f ||
                fullRequiredWidth < 0f ||
                compactRequiredWidth < 0f ||
                tightRequiredWidth < 0f ||
                hysteresis < 0f)
            {
                throw new ArgumentOutOfRangeException();
            }

            VoxelPreviewLabelDensity desired =
                availableWidth >= fullRequiredWidth
                    ? VoxelPreviewLabelDensity.Full
                    : availableWidth >= compactRequiredWidth
                        ? VoxelPreviewLabelDensity.Compact
                        : VoxelPreviewLabelDensity.Tight;

            if (desired == current)
                return current;

            if ((int)desired < (int)current)
            {
                float promotionWidth = desired switch
                {
                    VoxelPreviewLabelDensity.Full => fullRequiredWidth,
                    VoxelPreviewLabelDensity.Compact => compactRequiredWidth,
                    _ => tightRequiredWidth
                };
                return availableWidth >= promotionWidth + hysteresis
                    ? desired
                    : current;
            }

            float currentRequired = current switch
            {
                VoxelPreviewLabelDensity.Full => fullRequiredWidth,
                VoxelPreviewLabelDensity.Compact => compactRequiredWidth,
                _ => tightRequiredWidth
            };
            return availableWidth + hysteresis < currentRequired
                ? desired
                : current;
        }

        public static bool LayoutInputsChanged(
            float width,
            float lastWidth,
            int visibilityMask,
            int lastVisibilityMask,
            int revision,
            int lastRevision) =>
            !float.IsFinite(lastWidth) ||
            Math.Abs(width - lastWidth) > 0.25f ||
            visibilityMask != lastVisibilityMask ||
            revision != lastRevision;

        public static string FormatSocket(
            string frame,
            VoxelPreviewLabelDensity density)
        {
            if (string.IsNullOrWhiteSpace(frame) ||
                string.Equals(frame, "Root", StringComparison.Ordinal))
            {
                return "Root";
            }

            if (density == VoxelPreviewLabelDensity.Full)
                return frame;

            string value = frame;
            if (value.StartsWith("Equip.", StringComparison.Ordinal))
                value = value.Substring("Equip.".Length);
            else if (value.StartsWith("Socket.", StringComparison.Ordinal))
                value = value.Substring("Socket.".Length);

            if (density == VoxelPreviewLabelDensity.Tight)
            {
                value = CompactToken(value, "Right", "R");
                value = CompactToken(value, "Left", "L");
                value = CompactToken(value, "Center", "C");
            }
            return value;
        }

        public static string FormatContent(
            VoxelPreviewSocketChoice choice,
            IReadOnlyList<VoxelPreviewSocketChoice> choices)
        {
            if (choice == null)
                return "-";

            int sameModelCount = 0;
            if (choices != null)
            {
                for (int i = 0; i < choices.Count; i++)
                {
                    VoxelPreviewSocketChoice candidate = choices[i];
                    if (candidate != null &&
                        string.Equals(
                            candidate.ChildModelId,
                            choice.ChildModelId,
                            StringComparison.Ordinal))
                    {
                        sameModelCount++;
                    }
                }
            }

            return sameModelCount <= 1
                ? choice.ChildModelId
                : choice.ChildModelId + " · " + choice.ChildAnchorFrame;
        }

        public static string FormatContentAuthoritative(
            VoxelPreviewSocketChoice choice) =>
            choice == null
                ? "-"
                : choice.ChildModelId + " · " + choice.ChildAnchorFrame;

        private static string CompactToken(
            string value,
            string token,
            string replacement)
        {
            string dotted = "." + token + ".";
            int index = value.IndexOf(dotted, StringComparison.Ordinal);
            if (index >= 0)
            {
                return value.Substring(0, index + 1) +
                       replacement +
                       value.Substring(index + dotted.Length - 1);
            }

            if (value.StartsWith(token + ".", StringComparison.Ordinal))
                return replacement + value.Substring(token.Length);
            return value;
        }
    }
}
