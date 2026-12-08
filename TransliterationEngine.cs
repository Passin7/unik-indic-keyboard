using System.Text;

namespace UnikIndicKeyboard;

public enum IndicLanguage
{
    Marathi,
    Hindi
}

/// <summary>
/// Rule based Roman to Devanagari transliteration.
/// Consonants are emitted with a trailing virama. A following vowel replaces the virama
/// with its matra, a following consonant joins into a conjunct. A trailing virama at the
/// end of a word is dropped (implicit 'a').
/// </summary>
public class TransliterationEngine
{
    private const char Virama = '\u094D';
    private readonly IndicLanguage _language;

    private static readonly Dictionary<string, string> Consonants = new()
    {
        {"ksh", "क्ष"}, {"dny", "ज्ञ"}, {"gy", "ज्ञ"}, {"chh", "छ"},
        {"kh", "ख"}, {"gh", "घ"}, {"ch", "च"}, {"jh", "झ"},
        {"Th", "ठ"}, {"Dh", "ढ"}, {"th", "थ"}, {"dh", "ध"},
        {"ph", "फ"}, {"bh", "भ"}, {"sh", "श"}, {"Sh", "ष"},
        {"k", "क"}, {"K", "ख"}, {"g", "ग"}, {"G", "घ"},
        {"c", "च"}, {"C", "छ"}, {"j", "ज"}, {"J", "झ"},
        {"T", "ट"}, {"D", "ड"}, {"N", "ण"},
        {"t", "त"}, {"d", "द"}, {"n", "न"},
        {"p", "प"}, {"P", "फ"}, {"f", "फ"}, {"b", "ब"}, {"B", "भ"}, {"m", "म"},
        {"y", "य"}, {"r", "र"}, {"l", "ल"}, {"L", "ळ"}, {"v", "व"}, {"w", "व"},
        {"s", "स"}, {"S", "ष"}, {"h", "ह"},
        {"q", "क"}, {"z", "ज"}, {"x", "क्स"},
    };

    // key -> (independent form, matra)
    private static readonly Dictionary<string, (string Independent, string Matra)> Vowels = new()
    {
        {"aa", ("आ", "ा")}, {"a", ("अ", "")}, {"A", ("आ", "ा")},
        {"ii", ("ई", "ी")}, {"ee", ("ई", "ी")}, {"I", ("ई", "ी")}, {"i", ("इ", "ि")},
        {"uu", ("ऊ", "ू")}, {"oo", ("ऊ", "ू")}, {"U", ("ऊ", "ू")}, {"u", ("उ", "ु")},
        {"ai", ("ऐ", "ै")}, {"au", ("औ", "ौ")},
        {"e", ("ए", "े")}, {"E", ("ए", "े")}, {"o", ("ओ", "ो")}, {"O", ("ओ", "ो")},
    };

    private static readonly Dictionary<string, string> Signs = new()
    {
        {"M", "\u0902"}, // anusvara
        {"H", "\u0903"}, // visarga
    };

    public TransliterationEngine(IndicLanguage language = IndicLanguage.Marathi)
    {
        _language = language;
    }

    public string Transliterate(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        var result = new StringBuilder();
        var word = new StringBuilder();

        foreach (char c in input)
        {
            if (IsAsciiLetter(c))
            {
                word.Append(c);
                continue;
            }

            if (word.Length > 0)
            {
                result.Append(TransliterateWord(word.ToString()));
                word.Clear();
            }

            result.Append(c >= '0' && c <= '9' ? (char)('\u0966' + (c - '0')) : c);
        }

        if (word.Length > 0)
            result.Append(TransliterateWord(word.ToString()));

        return result.ToString();
    }

    public string GetPreview(string input) => Transliterate(input);

    private string TransliterateWord(string word)
    {
        // Caps lock style input (KITI) is treated as lowercase.
        if (word.Length > 1 && word.All(char.IsUpper))
            word = word.ToLowerInvariant();

        var sb = new StringBuilder();
        bool halant = false;
        int finalShortMatraIndex = -1;
        int i = 0;

        while (i < word.Length)
        {
            if (!TryMatch(word, i, out var kind, out var key, out int len))
            {
                if (halant) { sb.Length--; halant = false; }
                sb.Append(word[i]);
                i++;
                continue;
            }

            switch (kind)
            {
                case TokenKind.Consonant:
                    sb.Append(Consonants[key]);
                    sb.Append(Virama);
                    halant = true;
                    break;

                case TokenKind.Vowel:
                    var vowel = Vowels[key];
                    if (halant)
                    {
                        sb.Length--; // drop virama
                        sb.Append(vowel.Matra);
                        if ((key == "i" || key == "u") && i + len == word.Length)
                            finalShortMatraIndex = sb.Length - 1;
                    }
                    else
                    {
                        sb.Append(vowel.Independent);
                    }
                    halant = false;
                    break;

                case TokenKind.Sign:
                    if (halant) { sb.Length--; halant = false; }
                    sb.Append(Signs[key]);
                    break;
            }

            i += len;
        }

        if (halant)
            sb.Length--; // implicit 'a' at the end of the word

        // Marathi spelling: a word final i / u is written long (kiti -> किती, mi -> मी).
        if (_language == IndicLanguage.Marathi && finalShortMatraIndex >= 0)
        {
            sb[finalShortMatraIndex] = sb[finalShortMatraIndex] == 'ि' ? 'ी' : 'ू';
        }

        return sb.ToString();
    }

    private enum TokenKind { Consonant, Vowel, Sign }

    private static bool TryMatch(string word, int index, out TokenKind kind, out string key, out int length)
    {
        // exact (case sensitive) first, then a lowercase retry
        for (int pass = 0; pass < 2; pass++)
        {
            for (int len = Math.Min(3, word.Length - index); len >= 1; len--)
            {
                string candidate = word.Substring(index, len);
                if (pass == 1)
                    candidate = candidate.ToLowerInvariant();

                if (Consonants.ContainsKey(candidate)) { kind = TokenKind.Consonant; key = candidate; length = len; return true; }
                if (Vowels.ContainsKey(candidate)) { kind = TokenKind.Vowel; key = candidate; length = len; return true; }
                if (Signs.ContainsKey(candidate)) { kind = TokenKind.Sign; key = candidate; length = len; return true; }
            }
        }

        kind = default;
        key = "";
        length = 0;
        return false;
    }

    private static bool IsAsciiLetter(char c) => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
}
