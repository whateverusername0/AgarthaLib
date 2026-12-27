using System;
using System.Collections.Generic;

namespace AgarthaLib.Data.Conditions
{
    [Serializable] public class Condition<T>
    {
        public ComparisonOperator Operator;
        public T Value;

        public Condition(ComparisonOperator @operator, T value)
        {
            Operator = @operator;
            Value = value;
        }

        public virtual bool IsMet(T candidate)
        {
            var equals = EqualityComparer<T>.Default.Equals(Value, candidate);
            var compare = Comparer<T>.Default.Compare(Value, candidate);
            return Operator switch
            {
                ComparisonOperator.Equal => equals,
                ComparisonOperator.NotEqual => !equals,
                ComparisonOperator.Less => compare < 0,
                ComparisonOperator.LessOrEqual => compare < 0 || equals,
                ComparisonOperator.Greater => compare > 0,
                ComparisonOperator.GreaterOrEqual => compare > 0 || equals,
                _ => equals,
            };
        }
    }
}
