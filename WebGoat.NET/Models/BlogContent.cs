using System;
using System.Text.RegularExpressions;

namespace WebGoatCore.Models
{
    public sealed class BlogContent
    {
        public const int DefaultMaxLength = 5000;
        public const int CommentMaxLength = 1000;

        // Whitelist: Tillader bogstaver (inkl. æøå), tal, mellemrum og almindelig tegnsætning.
        // Afviser < og > for at forhindre HTML/script-injektion ved tillidsgrænsen.
        private static readonly Regex AllowedCharactersRegex =
            new Regex(@"^[\p{L}\p{N}\s.,!?'"":;()\-_/+=@#%&*\r\n]+$", RegexOptions.Compiled);

        public string Value { get; }

        public BlogContent(string? rawContent, int maxLength = DefaultMaxLength)
        {
            if (string.IsNullOrWhiteSpace(rawContent))
            {
                throw new ArgumentException("Indholdet må ikke være tomt.", nameof(rawContent));
            }

            var trimmed = rawContent.Trim();

            if (trimmed.Length > maxLength)
            {
                throw new ArgumentException($"Indholdet må højst være {maxLength} tegn.", nameof(rawContent));
            }

            if (!AllowedCharactersRegex.IsMatch(trimmed))
            {
                throw new ArgumentException("Indholdet indeholder ugyldige tegn (HTML eller specialkode er ikke tilladt).", nameof(rawContent));
            }

            Value = trimmed;
        }

        public override string ToString() => Value;
    }
}
