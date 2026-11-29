using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    internal sealed class InspectorRangeSlider : Slider
    {
        private VisualElement _fill;
        private Label _readout;

        public InspectorRangeSlider(string label, float minimum, float maximum)
            : base(label, minimum, maximum)
        {
            AddToClassList("zagora-range");
            showInputField = true;
            var track = this.Q(className: BaseSlider<float>.dragContainerUssClassName);
            if (track == null)
                return;

            var pill = new VisualElement { pickingMode = PickingMode.Ignore };
            pill.AddToClassList("zagora-range__pill");
            _fill = new VisualElement { pickingMode = PickingMode.Ignore };
            _fill.AddToClassList("zagora-range__fill");
            _readout = new Label { pickingMode = PickingMode.Ignore };
            _readout.AddToClassList("zagora-range__value");
            pill.Add(_fill);
            pill.Add(_readout);
            track.Add(pill);
            Refresh();
        }

        public override void SetValueWithoutNotify(float newValue)
        {
            base.SetValueWithoutNotify(newValue);
            Refresh();
        }

        protected override void UpdateMixedValueContent()
        {
            base.UpdateMixedValueContent();
            Refresh();
        }

        private void Refresh()
        {
            if (_readout == null)
                return;

            var fraction = showMixedValue ? 0 : Mathf.InverseLerp(lowValue, highValue, value);
            _fill.style.width = Length.Percent(100 * fraction);
            _readout.text = showMixedValue ? "—" : value.ToString("0.###", CultureInfo.InvariantCulture);
            _readout.EnableInClassList("zagora-range__value--filled", fraction >= 0.5f);
        }
    }
}
