using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    internal sealed class InspectorRangePill
    {
        private readonly VisualElement _fill;
        private readonly Label _readout;

        private const string MIXED_VALUE = "—";
        private const string VALUE_FORMAT = "0.###";

        private InspectorRangePill(VisualElement fill, Label readout)
        {
            _fill = fill;
            _readout = readout;
        }

        public static InspectorRangePill Attach(VisualElement slider)
        {
            slider.AddToClassList("zagora-range");
            var track = slider.Q(className: BaseSlider<float>.dragContainerUssClassName);
            if (track == null)
                return null;

            var pill = new VisualElement { pickingMode = PickingMode.Ignore };
            pill.AddToClassList("zagora-range__pill");
            var fill = new VisualElement { pickingMode = PickingMode.Ignore };
            fill.AddToClassList("zagora-range__fill");
            var readout = new Label { pickingMode = PickingMode.Ignore };
            readout.AddToClassList("zagora-range__value");
            pill.Add(fill);
            pill.Add(readout);
            track.Add(pill);
            return new InspectorRangePill(fill, readout);
        }

        public void Refresh(float value, float minimum, float maximum, bool mixed)
        {
            var fraction = mixed ? 0 : Mathf.InverseLerp(minimum, maximum, value);
            _fill.style.width = Length.Percent(100 * fraction);
            _readout.text = mixed ? MIXED_VALUE : value.ToString(VALUE_FORMAT, CultureInfo.InvariantCulture);
            _readout.EnableInClassList("zagora-range__value--filled", fraction >= 0.5f);
        }
    }
}
