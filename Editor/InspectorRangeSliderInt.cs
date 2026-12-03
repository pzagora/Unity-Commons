using UnityEngine.UIElements;

namespace Commons.Editor
{
    internal sealed class InspectorRangeSliderInt : SliderInt
    {
        private readonly InspectorRangePill _pill;

        public InspectorRangeSliderInt(string label, int minimum, int maximum)
            : base(label, minimum, maximum)
        {
            showInputField = true;
            _pill = InspectorRangePill.Attach(this);
            Refresh();
        }

        public override void SetValueWithoutNotify(int newValue)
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
