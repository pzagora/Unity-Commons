using System;

namespace Commons
{
    public interface ITextFormat<in T>
    {
        string Format(T value, IFormatProvider provider);
    }
}
