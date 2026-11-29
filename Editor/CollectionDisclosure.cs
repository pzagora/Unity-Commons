using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    internal sealed class CollectionDisclosure
    {
        private const float Duration = 0.16f;

        private readonly VisualElement _body;
        private readonly bool _keepMeasured;
        private readonly List<(VisualElement Element, StyleFloat FlexShrink)> _children = new();
        private IVisualElementScheduledItem _animation;
        private StyleLength _originalHeight;
        private StyleLength _originalMinHeight;
        private StyleEnum<Overflow> _originalOverflow;
        private bool _expanded;
        private float _startHeight;
        private float _currentHeight;
        private double _startedAt;
        private Action _onSettled;

        public CollectionDisclosure(VisualElement body, bool expanded, bool keepMeasured = false)
        {
            _body = body;
            _keepMeasured = keepMeasured;
            _expanded = expanded;
            if (keepMeasured)
            {
                _body[0].RegisterCallback<GeometryChangedEvent>(_ =>
                {
                    if (_expanded && _animation == null)
                        _body.style.height = ExpandedHeight();
                });
            }
            ApplyDisplay();
        }

        public void SetExpanded(bool expanded, bool animate, Action onSettled = null)
        {
            if (expanded == _expanded)
                return;

            _expanded = expanded;
            _onSettled = onSettled;
            if (!animate || _body.panel == null)
            {
                Finish();
                return;
            }

            if (_animation == null)
            {
                _currentHeight = expanded || float.IsNaN(_body.layout.height) ? 0 : _body.layout.height;
                _originalHeight = _body.style.height;
                _originalMinHeight = _body.style.minHeight;
                _originalOverflow = _body.style.overflow;
                foreach (var child in _body.Children())
                {
                    _children.Add((child, child.style.flexShrink));
                    child.style.flexShrink = 0;
                }
                _body.style.minHeight = 0;
                _body.style.overflow = Overflow.Hidden;
                _body.RegisterCallback<DetachFromPanelEvent>(OnDetach);
                _animation = _body.schedule.Execute(Tick).Every(0);
            }

            _startHeight = _currentHeight;
            _startedAt = EditorApplication.timeSinceStartup;
            _body.style.height = _currentHeight;
            _body.style.display = DisplayStyle.Flex;
            if (_keepMeasured)
            {
                _body.style.opacity = 1;
                _body.SetEnabled(true);
            }
        }

        private void Tick()
        {
            var progress = (float)((EditorApplication.timeSinceStartup - _startedAt) / Duration);
            if (progress >= 1)
            {
                Finish();
                return;
            }

            var remaining = 1 - progress;
            var target = _expanded ? ExpandedHeight() : 0;
            var height = Mathf.Lerp(_startHeight, target, 1 - remaining * remaining);
            if (!Mathf.Approximately(height, _currentHeight))
                _body.style.height = _currentHeight = height;
        }

        private float ExpandedHeight()
        {
            var style = _body.resolvedStyle;
            var bottom = style.paddingTop + style.borderTopWidth;
            foreach (var child in _body.Children())
            {
                if (child.resolvedStyle.display != DisplayStyle.None && !float.IsNaN(child.layout.yMax))
                    bottom = Mathf.Max(bottom, child.layout.yMax + child.resolvedStyle.marginBottom);
            }
            return bottom + style.paddingBottom + style.borderBottomWidth;
        }

        private void OnDetach(DetachFromPanelEvent evt) => Finish();

        private void Finish()
        {
            if (_animation != null)
            {
                _animation.Pause();
                _animation = null;
                _body.UnregisterCallback<DetachFromPanelEvent>(OnDetach);
                _body.style.height = _originalHeight;
                _body.style.minHeight = _originalMinHeight;
                _body.style.overflow = _originalOverflow;
                foreach (var (child, flexShrink) in _children)
                    child.style.flexShrink = flexShrink;
                _children.Clear();
            }
            ApplyDisplay();
            var onSettled = _onSettled;
            _onSettled = null;
            onSettled?.Invoke();
        }

        private void ApplyDisplay()
        {
            if (_keepMeasured)
            {
                _body.style.height = _expanded ? ExpandedHeight() : 0;
                _body.style.opacity = _expanded ? 1 : 0;
                _body.SetEnabled(_expanded);
            }
            else
            {
                _body.style.display = _expanded ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
    }
}
