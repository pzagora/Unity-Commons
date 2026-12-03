using UnityEngine.UIElements;

namespace Commons.Editor
{
    internal sealed class InspectorRangeSlider : Slider
    {
        private readonly InspectorRangePill _pill;

        public InspectorRangeSlider(string label, float minimum, float maximum)
            : base(label, minimum, maximum)
        {
            showInputField = true;
            _pill = InspectorRangePill.Attach(this);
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
            => _pill?.Refresh(value, lowValue, highValue, showMixedValue);
    }
}
