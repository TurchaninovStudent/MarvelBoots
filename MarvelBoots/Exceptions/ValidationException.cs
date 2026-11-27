using System;

namespace MarvelBoots.Exceptions
{
    /// <summary>
    /// Ошибка валидации
    /// </summary>
    public class ValidationException : Exception
    {
        /// <summary>
        /// ctor
        /// </summary>
        public ValidationException(string message) : base(message) { }
    }
}
