using ConsoleTest.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTest.Validation
{
    internal abstract class ValidationObject<T> : IValidationObject, IEquatable<T>
        where T : ValidationObject<T>
    {
        public abstract DataSegment DataSegment { get; }

        protected HashSet<ValidationResult> _validationResult = new HashSet<ValidationResult>();
        public ICollection<ValidationResult> ValidationResults => _validationResult;

        /// <summary>
        /// Compare base abstract class fields
        /// </summary>
        protected bool CoreEquals(T? other)
        {
            if (other == null) return false;

            var result = DataSegment == other.DataSegment;
            result = result && ValidationEquivalent(other.ValidationResults);
            return result;
        }

        public virtual bool Equals(T? other)
        {
            return CoreEquals(other);
        }

        protected bool ValidationEquivalent(IEnumerable<ValidationResult> other)
        {
            if (_validationResult.Count != other.Count())
                return false;
            foreach (var validation in _validationResult)
            {
                if (!other.Any(x => x.CheckerId == validation.CheckerId)) //!! могут быть повторы
                    return false;
            }
            return true;
        }

        public IEnumerable<System.Reflection.PropertyInfo> GetDataFieldProperties() //!! лучше вынести отдельно
        {
            return typeof(T).GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public)
                .Where(x => Attribute.IsDefined(x, typeof(DataFieldAttribute)));
        }

        public override string ToString()
        {
            var txts = GetDataFieldProperties()
                .Select(prop => prop.GetValue(this)).ToArray();
            return string.Join(", ", txts);
        }

    }

}
