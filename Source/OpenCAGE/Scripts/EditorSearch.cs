using System;

namespace OpenCAGE
{
    /// <summary>Parse once per search. Every term must occur in the candidate, in any order.</summary>
    internal sealed class EditorSearch
    {
        public string Text { get; }
        public bool IsEmpty => _terms.Length == 0;
        private readonly string[] _terms;

        public EditorSearch(string text)
        {
            Text = (text ?? "").Trim().Replace('\\', '/');
            _terms = Text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        }

        public bool Matches(string value)
        {
            if (IsEmpty) return true;
            if (string.IsNullOrEmpty(value)) return false;

            if (Text.IndexOf('/') >= 0)
                value = value.Replace('\\', '/');

            //Keep compact searches working too, e.g. "mycomposite" finds "My Composite".
            string compact = null;
            foreach (string term in _terms)
            {
                if (value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                    continue;
                if (value.IndexOf(' ') < 0)
                    return false;
                if (compact == null)
                    compact = value.Replace(" ", "");
                if (compact.IndexOf(term, StringComparison.OrdinalIgnoreCase) < 0)
                    return false;
            }
            return true;
        }

        public bool MatchesComposite(string path, bool nameOnly)
        {
            if (IsEmpty) return true;
            if (nameOnly && path != null)
                path = path.Substring(Math.Max(path.LastIndexOf('/'), path.LastIndexOf('\\')) + 1);
            return Matches(path);
        }
    }
}
