using System;
using System.Text.RegularExpressions;

namespace WebGoat.NET.DomainPrimitives
{
    public class BlogComment
    {
        public const int MaxInputLength = 500;

        // Allowlist: bogstaver (inkl. æøå), tal, mellemrum og almindelig tegnsætning.
        // Tegn som < > & = ` { } [ ] er ikke tilladt, så kommentaren ikke kan indeholde HTML eller kode.
        private static readonly Regex AllowedCharacters = new(@"^[\p{L}\p{N}\s.,!?:;'""()\-+/@%]+$");

        public string Value { get; }

        public BlogComment(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Kommentaren må ikke være tom.");
            }

            var trimmed = value.Trim();

            if (trimmed.Length > MaxInputLength)
            {
                throw new ArgumentException($"Kommentaren må højst være {MaxInputLength} tegn.");
            }

            if (!AllowedCharacters.IsMatch(trimmed))
            {
                throw new ArgumentException("Kommentaren indeholder ikke-tilladte tegn.");
            }

            Value = trimmed;
        }

        public override string ToString() => Value;

























        private BlogComment(string value, bool skipValidation) => Value = value;

        public static BlogComment FromStorage(string value) => new BlogComment(value, true);
    }
}
