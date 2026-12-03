using System;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    /// <summary>Shared UI Toolkit layout for Zagora project settings and inspectors.</summary>
    public static class InspectorLayout
    {
        private const string StylePath = "Packages/com.zagoradev.unity.commons/Editor/InspectorLayout.uss";
        private static readonly ConditionalWeakTable<VisualElement, CollectionDisclosure> FoldoutDisclosures = new();

        public enum ActionTone
        {
            Info,
            Warning,
            Danger
        }

        public static VisualElement Create()
            => Create(projectSettings: false);

        public static ScrollView AddSettingsScrollView(VisualElement host)
        {
            var scroll = new ScrollView(ScrollViewMode.Vertical)
            {
                style = { flexGrow = 1, minHeight = 0, minWidth = 0 }
            };
            host.Add(scroll);
            return scroll;
        }

        public static VisualElement Create(bool projectSettings)
        {
            var root = new VisualElement();
            root.AddToClassList("zagora-inspector");
            root.EnableInClassList("zagora-inspector--settings", projectSettings);
            if (EditorGUIUtility.isProSkin)
                root.AddToClassList("zagora-inspector--dark");

            var stylesheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(StylePath);
            if (stylesheet != null)
                root.styleSheets.Add(stylesheet);

            root.RegisterCallback<ChangeEvent<bool>>(AnimateFoldoutChange);
            AddTooltips(root);
            return root;
        }

        public static VisualElement AddFoldoutSection(VisualElement root, string title, string preferenceKey)
            => AddSection(root, title, preferenceKey);

        public static VisualElement AddSection(VisualElement root, string title, string preferenceKey = null)
        {
            var animated = preferenceKey != null;
            var horizontalHeader = root.ClassListContains("zagora-inspector--settings");
            var section = new VisualElement();
            section.AddToClassList("zagora-section");
            section.EnableInClassList("zagora-section--animated", animated);
            var content = new VisualElement();
            content.AddToClassList("zagora-section__body");

            var expanded = preferenceKey == null || EditorPrefs.GetBool(preferenceKey, true);
            var viewport = animated ? new VisualElement() : content;
            if (animated)
            {
                viewport.AddToClassList("zagora-section__viewport");
                viewport.style.overflow = Overflow.Hidden;
                content.style.position = Position.Absolute;
                content.style.top = 0;
                content.style.left = 0;
                content.style.right = 0;
                viewport.Add(content);
            }
            var motion = animated ? new CollectionDisclosure(viewport, expanded, keepMeasured: true) : null;

            var rail = preferenceKey == null ? new VisualElement() : new Button();
            rail.AddToClassList("zagora-section__rail");
            rail.tooltip = title;
            Label arrow = null;
            if (animated && rail is Button)
            {
                arrow = new Label("▾") { pickingMode = PickingMode.Ignore };
                arrow.AddToClassList("zagora-section__arrow");
                rail.Add(arrow);
            }
            var heading = new Label(title);
            heading.AddToClassList("zagora-section__title");
            rail.Add(heading);
            if (rail is Button disclosure)
            {
                disclosure.clicked += () =>
                {
                    expanded = !expanded;
                    EditorPrefs.SetBool(preferenceKey, expanded);
                    ApplyDisclosure(animate: true);
                };
            }
            if (!horizontalHeader)
            {
                rail.RegisterCallback<GeometryChangedEvent>(evt =>
                {
                    if (!expanded)
                        return;

                    if (!animated)
                    {
                        var titleWidth = heading.MeasureTextSize(title, 0, VisualElement.MeasureMode.Undefined,
                            0, VisualElement.MeasureMode.Undefined).x;
                        if (!float.IsNaN(titleWidth))
                            rail.style.minHeight = Math.Max(48, titleWidth + 8);
                    }
                    heading.style.maxWidth = Math.Max(0, evt.newRect.height - 4);
                });
            }
            section.Add(rail);
            section.Add(viewport);
            ApplyDisclosure();
            root.Add(section);
            return content;

            void ApplyDisclosure(bool animate = false)
            {
                if (!animate || expanded || motion == null)
                    UpdateHeader();
                if (motion == null)
                    content.style.display = expanded ? DisplayStyle.Flex : DisplayStyle.None;
                else
                    motion.SetExpanded(expanded, animate, UpdateHeader);
                if (rail is Button button)
                    button.tooltip = expanded ? $"Collapse {title}" : $"Expand {title}";
            }

            void UpdateHeader()
            {
                section.EnableInClassList("zagora-section--collapsed", !expanded);
                arrow?.EnableInClassList("zagora-section__arrow--collapsed", !expanded);
                rail.style.minHeight = StyleKeyword.Null;
                if (!expanded || !animated || horizontalHeader)
                    heading.style.maxWidth = StyleKeyword.Null;
            }
        }

        public static void AddIMGUISection(
            VisualElement root, SerializedObject serializedObject, string title,
            Action draw, string preferenceKey = null)
        {
            var container = new IMGUIContainer(() =>
            {
                serializedObject.UpdateIfRequiredOrScript();
                draw();
                serializedObject.ApplyModifiedProperties();
            });
            AddSection(root, title, preferenceKey).Add(container);
        }

        public static Button ActionButton(string text, Action clicked, bool primary = false)
        {
            var button = new Button(clicked) { text = text };
            button.AddToClassList("zagora-action");
            if (primary)
                button.AddToClassList("zagora-action--primary");
            return button;
        }

        public static Button ActionButton(string text, Action clicked, ActionTone tone)
        {
            var button = ActionButton(text, clicked);
            SetActionTone(button, tone);
            return button;
        }

        internal static void SetActionTone(VisualElement element, ActionTone? tone)
        {
            element.EnableInClassList("zagora-action--info", tone == ActionTone.Info);
            element.EnableInClassList("zagora-action--warning", tone == ActionTone.Warning);
            element.EnableInClassList("zagora-action--danger", tone == ActionTone.Danger);
        }

        public static InspectorDropdown EnumDropdown(SerializedProperty property, string label = null,
            Func<int, ActionTone?> tone = null)
        {
            var dropdown = new InspectorDropdown(label ?? property.displayName) { tooltip = property.tooltip };
            var names = property.enumDisplayNames;
            var options = new InspectorDropdown.Option[names.Length];
            for (var i = 0; i < names.Length; i++)
                options[i] = new InspectorDropdown.Option(names[i], tone?.Invoke(i));

            dropdown.SetOptions(options, DisplayIndex());
            dropdown.TrackPropertyValue(property, _ => dropdown.SetValueWithoutNotify(DisplayIndex()));
            dropdown.RegisterValueChangedCallback(evt =>
            {
                if (evt.newValue < 0 || evt.newValue >= options.Length)
                    return;

                property.serializedObject.UpdateIfRequiredOrScript();
                property.enumValueIndex = evt.newValue;
                property.serializedObject.ApplyModifiedProperties();
            });
            return dropdown;

            int DisplayIndex() => property.hasMultipleDifferentValues ? -1 : property.enumValueIndex;
        }

        public static T AlignField<T>(T field) where T : VisualElement
        {
            field.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            return field;
        }

        public static PropertyField Field(SerializedProperty property, string label = null, string tooltip = null)
        {
            var field = label == null ? new PropertyField(property) : new PropertyField(property, label);
            if (tooltip != null)
                field.tooltip = tooltip;
            return field;
        }

        public static void AnimateFoldout(Foldout foldout)
        {
            foldout.RegisterValueChangedCallback(evt =>
            {
                if (evt.target == foldout)
                    AnimateFoldoutChange(evt);
            });
        }

        private static void AnimateFoldoutChange(ChangeEvent<bool> evt)
        {
            if (evt.target is not Foldout foldout)
                return;

            var body = foldout.contentContainer;
            var disclosure = FoldoutDisclosures.GetValue(body, element => new CollectionDisclosure(element, evt.previousValue));
            disclosure.SetExpanded(evt.newValue, animate: true);
        }

        public static VisualElement ArrayField(
            SerializedProperty property, string label = null,
            Func<SerializedProperty, int, VisualElement> createEntry = null,
            Action<SerializedProperty, int> initializeEntry = null, string emptyMessage = null)
        {
            var container = new VisualElement();
            container.AddToClassList("zagora-list");
            var header = new VisualElement();
            header.AddToClassList("zagora-list-header");
            var disclosure = new Button { tooltip = property.tooltip };
            disclosure.AddToClassList("zagora-list-header__disclosure");
            var arrow = new Label("▾");
            arrow.AddToClassList("zagora-list-header__arrow");
            disclosure.Add(arrow);
            disclosure.Add(new Label(label ?? property.displayName));
            var count = new Label();
            count.AddToClassList("zagora-list-count");
            var empty = emptyMessage == null ? null : new HelpBox(emptyMessage, HelpBoxMessageType.Warning);
            header.Add(disclosure);
            header.Add(count);
            container.Add(header);

            var list = new ListView
            {
                bindingPath = property.propertyPath,
                fixedItemHeight = 28,
                virtualizationMethod = CollectionVirtualizationMethod.DynamicHeight,
                reorderable = true,
                reorderMode = ListViewReorderMode.Animated,
                selectionType = SelectionType.Single,
                showAlternatingRowBackgrounds = AlternatingRowBackground.ContentOnly,
                showBoundCollectionSize = false
            };
            list.AddToClassList("zagora-array");
            var body = new VisualElement();
            body.Add(list);
            if (empty != null)
                body.Add(empty);
            container.Add(body);
            var bodyDisclosure = new CollectionDisclosure(body, property.isExpanded);
            list.makeItem = MakeItem;
            list.bindItem = BindItem;
            list.unbindItem = (row, _) =>
            {
                row.userData = null;
                var field = row.Q(className: "zagora-array__field");
                field.Unbind();
                if (createEntry != null)
                    field.Clear();
            };
            var add = ActionButton("+", AddItem);
            add.tooltip = "Add an item";
            header.Add(add);
            disclosure.clicked += () =>
            {
                property.isExpanded = !property.isExpanded;
                UpdateHeader(animate: true);
            };
            container.TrackPropertyValue(property.FindPropertyRelative("Array.size"), _ => UpdateHeader());
            UpdateHeader();
            return container;

            void UpdateHeader(bool animate = false)
            {
                var size = property.arraySize;
                count.text = size.ToString();
                arrow.EnableInClassList("zagora-list-header__arrow--collapsed", !property.isExpanded);
                list.style.display = size > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                if (empty != null)
                    empty.style.display = size == 0 ? DisplayStyle.Flex : DisplayStyle.None;
                bodyDisclosure.SetExpanded(property.isExpanded, animate);
            }

            VisualElement MakeItem()
            {
                var row = new VisualElement();
                row.AddToClassList("zagora-list-row");
                var field = createEntry == null ? new PropertyField { label = "" } : new VisualElement();
                field.AddToClassList("zagora-array__field");
                field.RegisterCallback<ChangeEvent<bool>>(AnimateFoldoutChange);
                var remove = ActionButton("−", () =>
                {
                    if (row.userData is int index)
                        RemoveItem(index);
                }, ActionTone.Danger);
                remove.AddToClassList("zagora-list-row__remove");
                remove.tooltip = "Remove this item";
                row.Add(field);
                row.Add(remove);
                return row;
            }

            void BindItem(VisualElement row, int index)
            {
                row.userData = index;
                var element = property.GetArrayElementAtIndex(index);
                var field = row.Q(className: "zagora-array__field");
                if (field is PropertyField propertyField)
                {
                    propertyField.BindProperty(element);
                    return;
                }

                field.Add(createEntry(element, index));
                field.Bind(property.serializedObject);
            }

            void AddItem()
            {
                property.serializedObject.UpdateIfRequiredOrScript();
                var index = property.arraySize;
                property.InsertArrayElementAtIndex(index);
                initializeEntry?.Invoke(property.GetArrayElementAtIndex(index), index);
                property.serializedObject.ApplyModifiedProperties();
                property.isExpanded = true;
                UpdateHeader(animate: true);
            }

            void RemoveItem(int index)
            {
                property.serializedObject.UpdateIfRequiredOrScript();
                var size = property.arraySize;
                if (index >= size)
                    return;

                property.DeleteArrayElementAtIndex(index);
                if (property.arraySize == size)
                    property.DeleteArrayElementAtIndex(index);
                property.serializedObject.ApplyModifiedProperties();
                UpdateHeader();
            }
        }

        public static Label Hint(string text)
        {
            var label = new Label(text);
            label.AddToClassList("zagora-hint");
            return label;
        }

        public static Toggle Toggle(SerializedProperty property, string label = null, string tooltip = null)
        {
            var toggle = new Toggle
            {
                text = label ?? property.displayName,
                bindingPath = property.propertyPath,
                tooltip = tooltip ?? property.tooltip
            };
            toggle.AddToClassList("zagora-toggle");
            return toggle;
        }

        public static Toggle Checkbox(SerializedProperty property, string label = null, string tooltip = null)
        {
            var checkbox = new Toggle(label ?? property.displayName)
            {
                bindingPath = property.propertyPath,
                tooltip = tooltip ?? property.tooltip
            };
            checkbox.AddToClassList("zagora-checkbox");
            return AlignField(checkbox);
        }

        public static Slider Range(SerializedProperty property, float minimum, float maximum)
            => AlignField(new InspectorRangeSlider(property.displayName, minimum, maximum)
            {
                bindingPath = property.propertyPath,
                tooltip = property.tooltip
            });

        public static Slider Range(string label, float minimum, float maximum)
            => AlignField(new InspectorRangeSlider(label, minimum, maximum));

        public static SliderInt RangeInt(SerializedProperty property, int minimum, int maximum)
            => AlignField(new InspectorRangeSliderInt(property.displayName, minimum, maximum)
            {
                bindingPath = property.propertyPath,
                tooltip = property.tooltip
            });

        public static SliderInt RangeInt(string label, int minimum, int maximum)
            => AlignField(new InspectorRangeSliderInt(label, minimum, maximum));

        private static void AddTooltips(VisualElement root)
        {
            var tooltip = new VisualElement { pickingMode = PickingMode.Ignore };
            tooltip.AddToClassList("zagora-tooltip");
            var title = new Label { pickingMode = PickingMode.Ignore };
            title.AddToClassList("zagora-tooltip__title");
            var body = new Label { pickingMode = PickingMode.Ignore };
            body.AddToClassList("zagora-tooltip__body");
            tooltip.Add(title);
            tooltip.Add(body);
            VisualElement hovered = null;
            var nested = false;
            var show = root.schedule.Execute(Show);
            show.Pause();

            root.RegisterCallback<AttachToPanelEvent>(_ =>
            {
                var parent = root.parent;
                while (parent != null && !parent.ClassListContains("zagora-inspector"))
                    parent = parent.parent;

                nested = parent != null;
            });
            root.RegisterCallback<PointerMoveEvent>(evt =>
            {
                if (nested)
                    return;

                var element = evt.target as VisualElement;
                while (element != null && element != root && string.IsNullOrWhiteSpace(element.tooltip))
                    element = element.parent;

                if (element == hovered)
                    return;

                Hide();
                if (element == null || element == root)
                    return;

                hovered = element;
                show.ExecuteLater(500);
            }, TrickleDown.TrickleDown);
            root.RegisterCallback<PointerLeaveEvent>(evt =>
            {
                if (evt.target == root)
                    Hide();
            });
            root.RegisterCallback<PointerDownEvent>(_ => Hide(), TrickleDown.TrickleDown);
            root.RegisterCallback<WheelEvent>(_ => Hide(), TrickleDown.TrickleDown);
            root.RegisterCallback<DetachFromPanelEvent>(_ => Hide());
            root.RegisterCallback<TooltipEvent>(evt =>
            {
                if (hovered != null)
                {
                    evt.tooltip = "";
                    evt.StopImmediatePropagation();
                }
            }, TrickleDown.TrickleDown);

            void Show()
            {
                if (hovered == null || hovered.panel != root.panel)
                    return;

                var heading = (hovered as TextElement)?.text
                    ?? hovered.Q<Label>(className: BaseField<string>.labelUssClassName)?.text;
                body.text = hovered.tooltip;
                title.text = heading;
                title.style.display = string.IsNullOrWhiteSpace(heading) || heading == body.text || heading.Length == 1
                    ? DisplayStyle.None : DisplayStyle.Flex;
                tooltip.style.maxWidth = Mathf.Min(320, root.layout.width);
                tooltip.style.left = 0;
                tooltip.style.top = 0;
                tooltip.style.visibility = Visibility.Hidden;
                root.Add(tooltip);
            }

            tooltip.RegisterCallback<GeometryChangedEvent>(evt =>
            {
                if (hovered == null)
                    return;

                var anchor = root.WorldToLocal(hovered.worldBound);
                var width = evt.newRect.width;
                var height = evt.newRect.height;
                tooltip.style.left = Mathf.Clamp(anchor.xMin, 0, Mathf.Max(0, root.layout.width - width));
                var below = anchor.yMax + 4;
                tooltip.style.top = below + height > root.layout.height && anchor.yMin >= height + 4
                    ? anchor.yMin - height - 4 : below;
                tooltip.style.visibility = Visibility.Visible;
            });

            void Hide()
            {
                hovered = null;
                show.Pause();
                tooltip.RemoveFromHierarchy();
            }
        }
    }
}
