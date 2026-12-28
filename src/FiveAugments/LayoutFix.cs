using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using HarmonyLib;
using Il2CppBAPBAP.UI;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace FiveAugments
{
    /// <summary>
    /// Runtime layout diagnostics (enabled only with FIVEAUGMENTS_LAYOUT_AUDIT=1) and the
    /// post-layout fix for the 5-card augment row.
    /// </summary>
    internal static class LayoutFix
    {
        private static readonly bool AuditEnabled =
            Environment.GetEnvironmentVariable("FIVEAUGMENTS_LAYOUT_AUDIT") == "1";

        private static UIAugments _pendingUi;
        private static int _pendingCount;
        private static float _dueTime = -1f;
        private static bool _audited;
        private static int _layoutLogs;
        private static float _originalSpacing = -1f;

        /// <summary>Number of cards shown by the last real ClSetupAugmentSelection (-1 = none yet).</summary>
        internal static int LastActiveCount = -1;

        internal static void ScheduleAudit(UIAugments ui, int count)
        {
            if (ui == null || !AuditEnabled || _audited)
            {
                return;
            }

            _pendingUi = ui;
            _pendingCount = count;
            _dueTime = Time.unscaledTime + 0.75f;
        }

        internal static void OnSelectionShown(UIAugments ui, int count)
        {
            if (ui == null)
            {
                return;
            }

            ScheduleAudit(ui, count);

            try
            {
                ApplyLayout(ui, count);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] ApplyLayout failed: {ex.GetType().Name}: {ex.Message}");
            }
        }

        internal static void Tick()
        {
            if (!AuditEnabled || _audited || _pendingUi == null)
            {
                return;
            }

            if (Time.unscaledTime < _dueTime)
            {
                return;
            }

            _audited = true;
            try
            {
                DumpAudit(_pendingUi, _pendingCount);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] Layout audit failed: {ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                _pendingUi = null;
            }
        }

        private static void ApplyLayout(UIAugments ui, int count)
        {
            Transform container = ui.augmentElementsContainer;
            if (container == null || count < 2)
            {
                return;
            }

            RectTransform rt = container.TryCast<RectTransform>();
            HorizontalLayoutGroup hlg = container.GetComponent<HorizontalLayoutGroup>();
            Il2CppReferenceArray<UIAugmentElement> elements = ui.augmentElements;
            if (rt == null || hlg == null || elements == null || elements.Length == 0)
            {
                return;
            }

            UIAugmentElement first = elements[0];
            if (first == null)
            {
                return;
            }

            RectTransform cardRt = first.transform.TryCast<RectTransform>();
            if (cardRt == null)
            {
                return;
            }

            // The game container is 1920 wide with a HorizontalLayoutGroup using spacing 100.
            // That fits the vanilla 3 cards, but with 5 cards the row overflows the right edge
            // (and is left-aligned, clipped off-screen). Compute the target spacing from the
            // preserved original spacing so it never ratchets down to 0 on transient frames.
            if (_originalSpacing < 0f && hlg.spacing > 0f)
            {
                _originalSpacing = hlg.spacing;
            }

            // Force a quick layout pass first if rects haven't settled yet.
            float cardWidth = cardRt.rect.width;
            float containerWidth = rt.rect.width;
            if (cardWidth < 50f || containerWidth < 1000f)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
                cardWidth = cardRt.rect.width;
                containerWidth = rt.rect.width;
            }

            // When the panel opens, Unity can briefly report a narrow container (e.g. 432px) before
            // stretching to 1920px. Never collapse spacing on that transient frame — compute from
            // the full 1920 reference width if the container hasn't finished expanding yet.
            float effectiveWidth = containerWidth >= 1000f ? containerWidth : 1920f;
            float available = effectiveWidth - hlg.padding.left - hlg.padding.right;
            if (cardWidth < 50f || available < 500f)
            {
                return;
            }

            float maxCap = _originalSpacing > 0f ? _originalSpacing : hlg.spacing;
            float maxSpacing = (available - count * cardWidth) / (count - 1);
            float targetSpacing = Mathf.Clamp(Mathf.Floor(maxSpacing) - 8f, 0f, maxCap);
            float oldSpacing = hlg.spacing;

            // Always apply targetSpacing AND rebuild layout on every selection so 2nd+ opens
            // never inherit stale card positions or collapsed spacing.
            hlg.spacing = targetSpacing;

            // Always center the row horizontally inside the container (the vanilla group is left-aligned).
            TextAnchor oldAlign = hlg.childAlignment;
            TextAnchor centeredAlign = (TextAnchor)(((int)oldAlign / 3) * 3 + 1);
            bool alignChanged = oldAlign != centeredAlign;
            if (alignChanged)
            {
                hlg.childAlignment = centeredAlign;
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);

            // Measure the actual on-screen row (active cards only) and shift the container so the
            // middle of the row sits exactly on the canvas' horizontal center. Self-correcting:
            // every call re-measures world corners, so it never ratchets.
            Vector2 oldCtrPos = rt.anchoredPosition;
            float shift = 0f;
            float rowCenterX = 0f;
            float targetCenterX = 0f;
            int activeCards = 0;
            try
            {
                RectTransform firstActive = null;
                RectTransform lastActive = null;
                for (int i = 0; i < elements.Length && i < count; i++)
                {
                    UIAugmentElement e = elements[i];
                    if (e == null || !e.gameObject.activeSelf)
                    {
                        continue;
                    }

                    RectTransform ert = e.transform.TryCast<RectTransform>();
                    if (ert == null)
                    {
                        continue;
                    }

                    if (firstActive == null)
                    {
                        firstActive = ert;
                    }

                    lastActive = ert;
                    activeCards++;
                }

                Canvas canvas = rt.GetComponentInParent<Canvas>();
                RectTransform canvasRt = canvas != null ? canvas.transform.TryCast<RectTransform>() : null;
                // Only center the row once the container has reached its full width. While the panel
                // is animating open, Unity briefly reports a narrow container (e.g. 432px) with the
                // parent moving; shifting the container then pushes the row sideways until the next
                // layout pass ("first augment of the round goes sideways") — wait for the settled frame.
                bool containerSettled = containerWidth >= 1000f;
                if (containerSettled && firstActive != null && lastActive != null && canvasRt != null)
                {
                    var corners = new Il2CppStructArray<Vector3>(4);
                    firstActive.GetWorldCorners(corners);
                    float left = corners[0].x;
                    for (int c = 1; c < 4; c++)
                    {
                        if (corners[c].x < left) left = corners[c].x;
                    }

                    lastActive.GetWorldCorners(corners);
                    float right = corners[0].x;
                    for (int c = 1; c < 4; c++)
                    {
                        if (corners[c].x > right) right = corners[c].x;
                    }

                    rowCenterX = (left + right) * 0.5f;
                    targetCenterX = canvasRt.TransformPoint(new Vector3(canvasRt.rect.center.x, canvasRt.rect.center.y, 0f)).x;
                    float deltaWorld = targetCenterX - rowCenterX;
                    Transform parent = rt.parent;
                    float parentScaleX = parent != null ? parent.lossyScale.x : 1f;
                    if (Mathf.Abs(parentScaleX) < 0.0001f)
                    {
                        parentScaleX = 1f;
                    }

                    if (Mathf.Abs(deltaWorld) > 0.5f)
                    {
                        shift = deltaWorld / parentScaleX;
                        Vector2 pos = rt.anchoredPosition;
                        pos.x += shift;
                        rt.anchoredPosition = pos;
                        LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[FiveAugments] Layout centering failed: {ex.GetType().Name}: {ex.Message}");
            }

            if (Mathf.Abs(targetSpacing - oldSpacing) > 0.01f || alignChanged || Mathf.Abs(shift) > 0.01f || _layoutLogs < 4)
            {
                _layoutLogs++;
                MelonLogger.Msg(
                    $"[FiveAugments] Layout adjusted: cards={count} (active={activeCards}), cardWidth={Num(cardWidth)}, " +
                    $"container={Num(containerWidth)} (eff={Num(effectiveWidth)}), origSpacing={Num(_originalSpacing)}, " +
                    $"spacing {Num(oldSpacing)} -> {Num(targetSpacing)}, align {oldAlign} -> {hlg.childAlignment}, " +
                    $"shiftX={Num(shift)}, rowCenterX={Num(rowCenterX)} targetCenterX={Num(targetCenterX)}, scale={V3(cardRt.localScale)}; " +
                    $"ctrPos {V2(oldCtrPos)} -> {V2(rt.anchoredPosition)} ctrSize={V2(rt.sizeDelta)} ctrAnchors={V2(rt.anchorMin)}..{V2(rt.anchorMax)} ctrPivot={V2(rt.pivot)} " +
                    $"pad=({hlg.padding.left},{hlg.padding.right}) ctrlW={hlg.childControlWidth} expandW={hlg.childForceExpandWidth} " +
                    $"cardPos0={V2(cardRt.anchoredPosition)} cardAnchors0={V2(cardRt.anchorMin)}..{V2(cardRt.anchorMax)}.");
            }
        }

        private static string Num(float value)
        {
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private static string V2(Vector2 v)
        {
            return $"({Num(v.x)},{Num(v.y)})";
        }

        private static string V3(Vector3 v)
        {
            return $"({Num(v.x)},{Num(v.y)},{Num(v.z)})";
        }

        internal static string ClassName(Il2CppObjectBase obj)
        {
            try
            {
                nint cls = IL2CPP.il2cpp_object_get_class(obj.Pointer);
                string name = Marshal.PtrToStringUTF8(IL2CPP.il2cpp_class_get_name(cls));
                string ns = Marshal.PtrToStringUTF8(IL2CPP.il2cpp_class_get_namespace(cls));
                return string.IsNullOrEmpty(ns) ? name : ns + "." + name;
            }
            catch
            {
                return obj.GetType().Name;
            }
        }

        private static string ComponentNames(Transform t)
        {
            try
            {
                var comps = t.gameObject.GetComponents<Component>();
                if (comps == null)
                {
                    return "none";
                }

                var sb = new StringBuilder();
                for (int i = 0; i < comps.Length; i++)
                {
                    Component c = comps[i];
                    if (c == null)
                    {
                        continue;
                    }

                    if (sb.Length > 0)
                    {
                        sb.Append(',');
                    }

                    sb.Append(ClassName(c));
                }

                return sb.Length > 0 ? sb.ToString() : "none";
            }
            catch (Exception ex)
            {
                return "components-error:" + ex.GetType().Name;
            }
        }

        internal static void DescribeRect(StringBuilder sb, Transform t)
        {
            RectTransform rt = t.TryCast<RectTransform>();
            if (rt == null)
            {
                sb.Append(" (no RectTransform)");
                return;
            }

            sb.Append($" anchoredPos={V2(rt.anchoredPosition)} sizeDelta={V2(rt.sizeDelta)} rect=({Num(rt.rect.x)},{Num(rt.rect.y)},{Num(rt.rect.width)},{Num(rt.rect.height)})");
            sb.Append($" anchorMin={V2(rt.anchorMin)} anchorMax={V2(rt.anchorMax)} pivot={V2(rt.pivot)}");
            sb.Append($" offsetMin={V2(rt.offsetMin)} offsetMax={V2(rt.offsetMax)}");
            sb.Append($" localPos={V3(rt.localPosition)} localScale={V3(rt.localScale)}");

            try
            {
                Il2CppStructArray<Vector3> corners = new Il2CppStructArray<Vector3>(4);
                rt.GetWorldCorners(corners);
                if (corners.Length >= 4)
                {
                    sb.Append($" world=[{V2(corners[0])}..{V2(corners[2])}]");
                }
            }
            catch
            {
            }
        }

        internal static void DescribeLayoutComponents(StringBuilder sb, Transform t)
        {
            try
            {
                RectMask2D rmask = t.GetComponent<RectMask2D>();
                if (rmask != null)
                {
                    sb.Append($" RectMask2D[enabled={rmask.enabled} soft={Num(rmask.softness.x)}x{Num(rmask.softness.y)}]");
                }

                Mask mask = t.GetComponent<Mask>();
                if (mask != null)
                {
                    sb.Append($" Mask[showMask={mask.showMaskGraphic}]");
                }

                ScrollRect sr = t.GetComponent<ScrollRect>();
                if (sr != null)
                {
                    sb.Append($" ScrollRect[h={sr.horizontal} v={sr.vertical} movement={sr.movementType} sens={Num(sr.scrollSensitivity)} inertia={sr.inertia} viewport='{(sr.viewport != null ? sr.viewport.name : "null")}' content='{(sr.content != null ? sr.content.name : "null")}' vpos={Num(sr.verticalNormalizedPosition)}]");
                }

                LayoutElement leEarly = t.GetComponent<LayoutElement>();
                if (leEarly != null)
                {
                    sb.Append($" LE[ignore={leEarly.ignoreLayout} pref={Num(leEarly.preferredWidth)}x{Num(leEarly.preferredHeight)} min={Num(leEarly.minWidth)}x{Num(leEarly.minHeight)} flex={Num(leEarly.flexibleWidth)}x{Num(leEarly.flexibleHeight)}]");
                }

                HorizontalLayoutGroup h = t.GetComponent<HorizontalLayoutGroup>();
                if (h != null)
                {
                    sb.Append($" HLG[spacing={Num(h.spacing)} align={h.childAlignment} controlW={h.childControlWidth} controlH={h.childControlHeight} expandW={h.childForceExpandWidth} expandH={h.childForceExpandHeight} reverse={h.reverseArrangement} pad=({h.padding.left},{h.padding.right},{h.padding.top},{h.padding.bottom})]");
                }

                VerticalLayoutGroup v = t.GetComponent<VerticalLayoutGroup>();
                if (v != null)
                {
                    sb.Append($" VLG[spacing={Num(v.spacing)} align={v.childAlignment} controlW={v.childControlWidth} controlH={v.childControlHeight} expandW={v.childForceExpandWidth} expandH={v.childForceExpandHeight} reverse={v.reverseArrangement} pad=({v.padding.left},{v.padding.right},{v.padding.top},{v.padding.bottom})]");
                }

                GridLayoutGroup g = t.GetComponent<GridLayoutGroup>();
                if (g != null)
                {
                    sb.Append($" GRID[cell={V2(g.cellSize)} spacing={V2(g.spacing)} constraint={g.constraint} count={g.constraintCount} startAxis={g.startAxis} startCorner={g.startCorner} align={g.childAlignment}]");
                }

                ContentSizeFitter fitter = t.GetComponent<ContentSizeFitter>();
                if (fitter != null)
                {
                    sb.Append($" CSF[h={fitter.horizontalFit},v={fitter.verticalFit}]");
                }

                CanvasScaler scaler = t.GetComponentInParent<CanvasScaler>();
                if (scaler != null)
                {
                    sb.Append($" CanvasScaler[mode={scaler.uiScaleMode} ref={V2(scaler.referenceResolution)} match={Num(scaler.matchWidthOrHeight)} scaleFactor={Num(scaler.scaleFactor)}]");
                }

                Canvas canvas = t.GetComponentInParent<Canvas>();
                if (canvas != null)
                {
                    sb.Append($" Canvas[mode={canvas.renderMode} scale={Num(canvas.scaleFactor)} pixelPerfect={canvas.pixelPerfect}]");
                }
            }
            catch (Exception ex)
            {
                sb.Append(" layout-error:" + ex.GetType().Name + ":" + ex.Message);
            }
        }

        private static void DumpTree(StringBuilder sb, Transform t, int depth, int maxDepth)
        {
            if (t == null || depth > maxDepth)
            {
                return;
            }

            string indent = new string(' ', depth * 2);
            sb.AppendLine($"{indent}- {t.name} active={t.gameObject.activeSelf}/{t.gameObject.activeInHierarchy} comps=[{ComponentNames(t)}]");
            sb.Append($"{indent}  ");
            DescribeRect(sb, t);
            DescribeLayoutComponents(sb, t);
            sb.AppendLine();

            int childCount = t.childCount;
            for (int i = 0; i < childCount; i++)
            {
                DumpTree(sb, t.GetChild(i), depth + 1, maxDepth);
            }
        }

        private static void DumpAudit(UIAugments ui, int activeCount)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"[FiveAugments] === LAYOUT AUDIT (activeCards={activeCount}, screen={Screen.width}x{Screen.height}) ===");

            try
            {
                Il2CppReferenceArray<UIAugmentElement> elements = ui.augmentElements;
                sb.AppendLine($"augmentElements.Length={(elements != null ? elements.Length : -1)}");
                if (elements != null)
                {
                    for (int i = 0; i < elements.Length; i++)
                    {
                        UIAugmentElement e = elements[i];
                        sb.Append($"  card[{i}]={(e != null ? e.name : "null")}");
                        if (e != null)
                        {
                            sb.Append($" active={e.gameObject.activeSelf}");
                            DescribeRect(sb, e.transform);
                        }

                        sb.AppendLine();
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"elements error: {ex.GetType().Name}: {ex.Message}");
            }

            try
            {
                Transform container = ui.augmentElementsContainer;
                if (container == null)
                {
                    sb.AppendLine("container is null");
                }
                else
                {
                    Transform p = container.parent;
                    for (int level = 0; level < 4 && p != null; level++)
                    {
                        sb.AppendLine($"--- ancestor[{level}] {p.name} ---");
                        sb.Append("  ");
                        DescribeRect(sb, p);
                        DescribeLayoutComponents(sb, p);
                        sb.AppendLine();
                        int siblings = p.childCount;
                        for (int i = 0; i < siblings && i < 12; i++)
                        {
                            Transform s = p.GetChild(i);
                            sb.Append($"  sibling[{i}] {s.name} active={s.gameObject.activeSelf} ");
                            DescribeRect(sb, s);
                            sb.AppendLine();
                        }
                        p = p.parent;
                    }

                    sb.AppendLine("--- container subtree ---");
                    DumpTree(sb, container, 0, 4);

                    Transform holder = ui.augmentSelectHolder != null ? ui.augmentSelectHolder.transform : null;
                    if (holder != null && holder != container && !container.IsChildOf(holder))
                    {
                        sb.AppendLine("--- augmentSelectHolder tree ---");
                        DumpTree(sb, holder, 0, 3);
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"container dump error: {ex.GetType().Name}: {ex.Message}");
            }

            MelonLogger.Msg(sb.ToString());
        }
    }

    [HarmonyPatch(typeof(UIAugments), "Update")]
    internal static class UIAugmentsUpdateLayoutPatch
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            LayoutFix.Tick();
        }
    }
}
