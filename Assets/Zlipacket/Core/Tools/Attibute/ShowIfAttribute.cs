using System;
using UnityEngine;

namespace Zlipacket.Core.Tools.Attibute
{
    [AttributeUsage(AttributeTargets.Field)]
    public class ShowIfAttribute : PropertyAttribute
    {
        public string ConditionField;
        public object ExpectedValue;

        public ShowIfAttribute(string conditionField, object expectedValue = null)
        {
            ConditionField = conditionField;
            ExpectedValue = expectedValue;
        }
    }
}