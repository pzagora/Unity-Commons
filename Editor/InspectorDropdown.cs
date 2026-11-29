using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    /// <summary>A selection field with a UI Toolkit popup that uses the Zagora inspector stylesheet.</summary>
    public sealed class InspectorDropdown : BaseField<int>
    {
        public readonly struct Option
        {
            public Option(string label, InspectorLayout.ActionTone? tone = null)
            {
                Label = label;
                Tone = tone;
            }

            public string Label { get; }
            public InspectorLayout.ActionTone? Tone { get; }
        }

        private readonly Button _button;
        private readonly Label _selection;
        private IReadOnlyList<Option> _options = Array.Empty<Option>();

        public InspectorDropdown(string label) : this(label, new VisualElement()) { }

        private InspectorDropdown(string label, VisualElement input) : base(label, input)
        {
            InspectorLayout.AlignField(this);
            _button = new Button(Open) { tooltip = label };
            _button.AddToClassList("zagora-dropdown");
            _selection = new Label();
            _selection.AddToClassList("zagora-dropdown__value");
            _button.Add(_selection);
            var arrow = new Label("▾");
            arrow.AddToClassList("zagora-dropdown__arrow");
            _button.Add(arrow);
            input.style.flexDirection = FlexDirection.Column;
            input.style.minWidth = 0;
            input.Add(_button);
            SetValueWithoutNotify(-1);
        }

        public void SetOptions(IReadOnlyList<Option> options, int index)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            _button.SetEnabled(options.Count != 0);
            SetValueWithoutNotify(index);
        }

        public override void SetValueWithoutNotify(int newValue)
        {
            base.SetValueWithoutNotify(newValue);
            if (_selection == null)
                return;

            var hasOption = newValue >= 0 && newValue < _options.Count;
            _selection.text = hasOption ? _options[newValue].Label : "—";
            _selection.tooltip = hasOption ? _options[newValue].Label : null;
            InspectorLayout.SetActionTone(_button, hasOption ? _options[newValue].Tone : null);
        }

        private void Open()
        {
            if (_options.Count == 0 || _button.panel == null)
                return;

            var anchor = _button.worldBound;
            var popup = new OptionsPopup(_options, value, Mathf.Max(140, anchor.width), index =>
            {
                if (_button.panel == null)
                    return;

                value = index;
                _button.schedule.Execute(() => _button.Focus());
            });
            UnityEditor.PopupWindow.Show(anchor, popup);
        }

        private sealed class OptionsPopup : PopupWindowContent
        {
            private const float RowHeight = 28;
            private readonly IReadOnlyList<Option> _options;
            private readonly int _selected;
            private readonly float _width;
            private readonly Action<int> _choose;

            public OptionsPopup(IReadOnlyList<Option> options, int selected, float width, Action<int> choose)
            {
                _options = options;
                _selected = selected;
                _width = width;
                _choose = choose;
            }

            public override Vector2 GetWindowSize()
                => new(_width, Mathf.Min(_options.Count, 10) * RowHeight + 8);

            public override void OnOpen()
            {
                var root = InspectorLayout.Create();
                root.AddToClassList("zagora-dropdown-popup");
                var scroll = new ScrollView { horizontalScrollerVisibility = ScrollerVisibility.Hidden };
                scroll.AddToClassList("zagora-dropdown-popup__items");
                scroll.AddToClassList("zagora-dropdown-popup__items--opening");
                scroll.RegisterCallback<GeometryChangedEvent>(AnimateOpening);
                scroll.style.flexGrow = 1;
                root.Add(scroll);

                var rows = new Button[_options.Count];
                var focused = _selected >= 0 && _selected < rows.Length ? _selected : 0;
                for (var i = 0; i < _options.Count; i++)
                {
                    var index = i;
                    var option = _options[index];
                    var row = new Button(() =>
                    {
                        _choose(index);
                        editorWindow.Close();
                    }) { tooltip = option.Label };
                    row.AddToClassList("zagora-dropdown-popup__option");
                    InspectorLayout.SetActionTone(row, option.Tone);
                    row.Add(new Label(option.Label));
                    if (index == _selected)
                    {
                        row.AddToClassList("zagora-dropdown-popup__option--selected");
                        row.Add(new Label("✓"));
                    }
                    rows[index] = row;
                    scroll.Add(row);
                }

                root.RegisterCallback<NavigationMoveEvent>(evt =>
                {
                    if (evt.direction is not (NavigationMoveEvent.Direction.Up or NavigationMoveEvent.Direction.Down))
                        return;

                    focused = Mathf.Clamp(focused + (evt.direction == NavigationMoveEvent.Direction.Up ? -1 : 1),
                        0, rows.Length - 1);
                    FocusRow();
                    evt.StopPropagation();
                }, TrickleDown.TrickleDown);
                root.RegisterCallback<NavigationCancelEvent>(_ => editorWindow.Close());
                editorWindow.rootVisualElement.Add(root);
                root.schedule.Execute(FocusRow);

                void AnimateOpening(GeometryChangedEvent evt)
                {
                    if (evt.newRect.height <= 0)
                        return;

                    scroll.UnregisterCallback<GeometryChangedEvent>(AnimateOpening);
                    scroll.schedule.Execute(() =>
                        scroll.RemoveFromClassList("zagora-dropdown-popup__items--opening"));
                }

                void FocusRow()
                {
                    rows[focused].Focus();
                    scroll.ScrollTo(rows[focused]);
                }
            }
        }
    }
}
