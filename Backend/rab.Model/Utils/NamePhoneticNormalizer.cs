using System.Text;
using System.Text.RegularExpressions;

namespace rab.Models;

/// <summary>
/// Phonetic normalization for English-romanized Bengali names.
///
/// Romanization produces many spellings of the same name (Aziz/Ajij,
/// Karim/Kareem, Khan/Kan, Mohammad/Md/Mohd, Nur/Noor, Araf/Arap).
/// This helper collapses those variants into a single canonical key so
/// that a stored name and a user-typed search term match even when their
/// letter-for-letter spelling differs.
///
/// Apply <see cref="Normalize(string)"/> at write time to the stored value
/// and to the user's search input at query time, then compare with
/// <c>storedKey.Contains(normalizedInput)</c>.
/// </summary>
public static class NamePhoneticNormalizer
{
    // Whole-token aliases for the "Mohammad" honorific cluster.
    // Word-boundary regex so we don't touch substrings inside other names
    // (e.g. "Ahmed" containing "md" mid-word is untouched).
    private static readonly Regex MohammadAliases = new(
        @"\b(?:md|mohd|mohammed|muhammad|muhammed|mohamed)\b\.?",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <summary>
    /// Returns the canonical phonetic key for a name. Empty string if input
    /// is null/whitespace or contains no ASCII letters.
    /// </summary>
    public static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        // 1. Lowercase, then expand Mohammad-cluster aliases on the
        //    original text (before letter filtering, so the trailing
        //    period in "Md." doesn't interfere with the word boundary).
        var lower = input.ToLowerInvariant();
        lower = MohammadAliases.Replace(lower, "mohammad");

        // 2. Keep only ASCII letters.
        var letters = new StringBuilder(lower.Length);
        foreach (var ch in lower)
            if (ch >= 'a' && ch <= 'z')
                letters.Append(ch);
        if (letters.Length == 0) return string.Empty;

        var s = letters.ToString();

        // 3. Aspirated-consonant digraphs (Bengali aspirated/unaspirated
        //    pairs). `ch` before `sh` so "chh" collapses naturally:
        //    ch→s → "sh…" → sh→s.
        s = s.Replace("kh", "k")
             .Replace("gh", "g")
             .Replace("ch", "s")
             .Replace("sh", "s")
             .Replace("ph", "f")
             .Replace("th", "t")
             .Replace("dh", "d")
             .Replace("bh", "b")
             .Replace("jh", "j")
             .Replace("zh", "j")   // rare romanization of /ʒ/
             .Replace("ck", "k")
             .Replace("wh", "w");
        // Note: dropped `qu → k` — once `q → k` runs below, "qu" naturally
        // becomes "ku" then "ka". The digraph rule was dead code.

        // 4. Drop trailing 'h' (Shah/Sha, Allah/Alla, Habibullah/Habibulla).
        //    Done here, after digraphs but before single-letter folding,
        //    so that "sh"/"kh"/etc. are already consumed.
        if (s.Length > 1 && s[^1] == 'h') s = s[..^1];

        // 5. Single-letter equivalences.
        //    z/j: no native /z/ in Bengali. v/w: no v/w distinction.
        //    y/i: y acts as a vowel. q/c/x → k: variants of /k/.
        //    p → f: Bengali has no native /f/, so f/p/ph all map to /ph/
        //    (Araf/Arap, Faruk/Paruk, Padma/Fadma).
        s = s.Replace('z', 'j')
             .Replace('v', 'w')
             .Replace('y', 'i')
             .Replace('q', 'k')
             .Replace('c', 'k')
             .Replace('x', 'k')
             .Replace('p', 'f');

        // 6. Collapse all vowels to 'a' (handles aa/ee/oo/ou and onset
        //    variants like Osman/Usman, Ibrahim/Ebrahim, Noor/Nur).
        var folded = new StringBuilder(s.Length);
        foreach (var ch in s)
            folded.Append(ch is 'e' or 'i' or 'o' or 'u' ? 'a' : ch);

        // 7. Collapse adjacent duplicates (Hossain/Hosain, Razzak after z→j,
        //    runs of 'a' from vowel folding, etc.).
        var deduped = new StringBuilder(folded.Length);
        var prev = '\0';
        for (int i = 0; i < folded.Length; i++)
        {
            var ch = folded[i];
            if (ch != prev) deduped.Append(ch);
            prev = ch;
        }

        return deduped.ToString();
    }
}