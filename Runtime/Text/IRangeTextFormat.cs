using System;

namespace Commons
{
    public interface IRangeTextFormat<in T>
    {
        string Format(T value, T maximum, IFormatProvider provider);
    }
}
