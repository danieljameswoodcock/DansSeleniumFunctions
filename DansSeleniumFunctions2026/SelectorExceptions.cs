using System;

namespace Dans.SeleniumFunctions
{
    public class SelectorException : Exception
    {
        public string SelectorType { get; }
        public string SelectorValue { get; }

        public SelectorException(
            string selectorType,
            string selectorValue,
            Exception innerException)
            : base(
                $"Selector failed: {selectorType} = {selectorValue}",
                innerException)
        {
            SelectorType = selectorType;
            SelectorValue = selectorValue;
        }
    }
}