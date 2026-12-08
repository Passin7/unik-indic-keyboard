using System.Text;
using System.Text.RegularExpressions;

namespace UnikIndicKeyboard;

public enum IndicLanguage
{
    Marathi,
    Hindi
}

public class TransliterationEngine
{
    private readonly IndicLanguage _language;
    private readonly Dictionary<string, string> _consonantMap;
    private readonly Dictionary<string, string> _vowelMap;
    private readonly Dictionary<string, string> _conjunctMap;
    private readonly HashSet<string> _marathiExclusive;

    public TransliterationEngine(IndicLanguage language = IndicLanguage.Marathi)
    {
        _language = language;
        _consonantMap = InitializeConsonantMap();
        _vowelMap = InitializeVowelMap();
        _conjunctMap = InitializeConjunctMap();
        _marathiExclusive = new HashSet<string> { "ऱ", "ऴ", "ॾ", "ॿ", "ळ" };
    }

    private Dictionary<string, string> InitializeVowelMap()
    {
        return new Dictionary<string, string>
        {
            // Independent vowels
            {"a", "अ"}, {"A", "आ"}, {"i", "इ"}, {"I", "ई"}, {"u", "उ"}, {"U", "ऊ"},
            {"e", "ए"}, {"E", "ऐ"}, {"o", "ओ"}, {"O", "औ"},
            
            // Vowel matras (used after consonants)
            {"aa", "ा"}, {"ii", "ी"}, {"uu", "ू"}, {"ee", "े"}, {"ai", "ै"},
            {"oo", "ो"}, {"au", "ौ"}, {"aH", "ः"},
            
            // Additional vowel forms
            {"ri", "ृ"}, {"Ri", "ॄ"}, {"li", "ॢ"}, {"Li", "ॣ"},
        };
    }

    private Dictionary<string, string> InitializeConsonantMap()
    {
        return new Dictionary<string, string>
        {
            // Velar consonants
            {"k", "क"}, {"K", "ख"}, {"g", "ग"}, {"G", "घ"}, {"ng", "ङ"},
            
            // Palatal consonants  
            {"c", "च"}, {"C", "छ"}, {"j", "ज"}, {"J", "झ"}, {"ny", "ञ"},
            
            // Retroflex consonants
            {"T", "ट"}, {"Th", "ठ"}, {"D", "ड"}, {"Dh", "ढ"}, {"N", "ण"},
            
            // Dental consonants
            {"t", "त"}, {"th", "थ"}, {"d", "द"}, {"dh", "ध"}, {"n", "न"},
            
            // Labial consonants
            {"p", "प"}, {"P", "फ"}, {"b", "ब"}, {"B", "भ"}, {"m", "म"},
            
            // Semi-vowels
            {"y", "य"}, {"r", "र"}, {"l", "ल"}, {"v", "व"}, {"w", "व"},
            
            // Sibilants
            {"sh", "श"}, {"Sh", "ष"}, {"s", "स"}, {"h", "ह"},
            
            // Additional
            {"q", "क़"}, {"Q", "ख़"}, {"x", "क्ष"}, {"f", "फ़"}, {"z", "ज़"},
            
            // Aspirated variants
            {"kh", "ख"}, {"gh", "घ"}, {"ch", "च"}, {"chh", "छ"}, {"jh", "झ"},
            {"th", "थ"}, {"dh", "ध"}, {"ph", "फ"}, {"bh", "भ"},
            
            // Soft variants
            {"gy", "ज्ञ"}, {"sk", "स्क"}, {"st", "स्त"}, {"str", "स्त्र"},
        };
    }

    private Dictionary<string, string> InitializeConjunctMap()
    {
        return new Dictionary<string, string>
        {
            // Common conjuncts
            {"kT", "क्त"}, {"kth", "क्थ"}, {"kg", "क्ग"}, {"kj", "क्ज"},
            {"kt", "क्त"}, {"ks", "क्ष"}, {"kSh", "क्ष्ष"},
            {"gN", "ग्ण"}, {"gD", "ग्ड"}, {"gdh", "ग्ध"},
            {"cch", "च्छ"}, {"chh", "छ्छ"},
            {"jñ", "ज्ञ"}, {"nj", "ञ्ज"},
            {"Th", "ठ्ठ"}, {"Dh", "ढ्ढ"},
            {"tth", "त्त्ह"}, {"tt", "त्त"}, {"thth", "थ्थ"},
            {"dd", "द्द"}, {"dhv", "ध्व"},
            {"nn", "न्न"},
            {"pb", "प्ब"}, {"phl", "फ्ल"},
            {"ml", "म्ल"}, {"mr", "म्र"},
            {"yl", "य्ल"}, {"yr", "य्र"},
            {"rl", "र्ल"}, {"rv", "र्व"},
            {"vl", "व्ल"}, {"vr", "व्र"},
            {"sl", "स्ल"}, {"sr", "स्र"},
            {"shl", "श्ल"}, {"shr", "श्र"},
            {"hl", "ह्ल"}, {"hr", "ह्र"},
            
            // Ra prefixed conjuncts
            {"rN", "र्ण"}, {"rn", "र्न"}, {"rm", "र्म"}, {"rl", "र्ल"}, {"rv", "र्व"},
            {"rsh", "र्ष"}, {"rs", "र्स"}, {"rh", "र्ह"},
        };
    }

    public string Transliterate(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        var result = new StringBuilder();
        var buffer = new StringBuilder();
        
        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];
            
            // Handle spaces and punctuation
            if (char.IsWhiteSpace(c) || IsPunctuation(c))
            {
                if (buffer.Length > 0)
                {
                    result.Append(ProcessBuffer(buffer.ToString()));
                    buffer.Clear();
                }
                result.Append(c);
                continue;
            }
            
            // Handle numbers - convert to Devanagari digits
            if (char.IsDigit(c))
            {
                if (buffer.Length > 0)
                {
                    result.Append(ProcessBuffer(buffer.ToString()));
                    buffer.Clear();
                }
                result.Append(GetDevanagariDigit(c));
                continue;
            }
            
            // Add lowercase character to buffer for processing
            buffer.Append(char.ToLower(c));
        }
        
        // Process remaining buffer
        if (buffer.Length > 0)
        {
            result.Append(ProcessBuffer(buffer.ToString()));
        }
        
        return result.ToString();
    }

    private string ProcessBuffer(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        var result = new StringBuilder();
        int i = 0;
        
        while (i < input.Length)
        {
            // Try 4-character match first (longest)
            if (i + 4 <= input.Length)
            {
                string fourChar = input.Substring(i, 4);
                if (_conjunctMap.TryGetValue(fourChar, out string? conjunct))
                {
                    // Check if previous was consonant (add virama)
                    if (result.Length > 0 && IsDevanagariConsonant(result[result.Length - 1]))
                    {
                        result.Append('्'); // Virama
                    }
                    result.Append(conjunct);
                    i += 4;
                    continue;
                }
            }
            
            // Try 3-character match
            if (i + 3 <= input.Length)
            {
                string threeChar = input.Substring(i, 3);
                if (_conjunctMap.TryGetValue(threeChar, out string? conjunct))
                {
                    if (result.Length > 0 && IsDevanagariConsonant(result[result.Length - 1]))
                    {
                        result.Append('्');
                    }
                    result.Append(conjunct);
                    i += 3;
                    continue;
                }
                
                // Check for aspirated consonants
                if (_consonantMap.TryGetValue(threeChar, out string? aspirated))
                {
                    if (result.Length > 0 && IsDevanagariConsonant(result[result.Length - 1]))
                    {
                        result.Append('्');
                    }
                    result.Append(aspirated);
                    i += 3;
                    continue;
                }
            }
            
            // Try 2-character match
            if (i + 2 <= input.Length)
            {
                string twoChar = input.Substring(i, 2);
                
                // Check vowel matras first
                if (_vowelMap.TryGetValue(twoChar, out string? vowelMatra))
                {
                    // Vowel matra replaces implicit 'a' after consonant
                    if (result.Length > 0 && IsDevanagariConsonant(result[result.Length - 1]))
                    {
                        // Replace the implicit 'a' with the vowel matra
                        result.Length--;
                    }
                    result.Append(vowelMatra);
                    i += 2;
                    continue;
                }
                
                // Check for consonant clusters
                if (_conjunctMap.TryGetValue(twoChar, out string? cluster))
                {
                    if (result.Length > 0 && IsDevanagariConsonant(result[result.Length - 1]))
                    {
                        result.Append('्');
                    }
                    result.Append(cluster);
                    i += 2;
                    continue;
                }
                
                // Check consonant
                if (_consonantMap.TryGetValue(twoChar, out string? consonant))
                {
                    if (result.Length > 0 && IsDevanagariConsonant(result[result.Length - 1]))
                    {
                        result.Append('्'); // Virama between consonants
                    }
                    result.Append(consonant);
                    i += 2;
                    continue;
                }
            }
            
            // Single character
            string oneChar = input.Substring(i, 1);
            
            // Check vowels (independent)
            if (_vowelMap.TryGetValue(oneChar, out string? vowel))
            {
                if (result.Length > 0 && IsDevanagariConsonant(result[result.Length - 1]))
                {
                    // This is a vowel after consonant - check if it's a matra
                    var matraCheck = "a" + oneChar;
                    if (_vowelMap.TryGetValue(matraCheck, out string? matra))
                    {
                        result.Length--; // Remove implicit 'a'
                        result.Append(matra);
                    }
                    else
                    {
                        result.Append(vowel);
                    }
                }
                else
                {
                    result.Append(vowel);
                }
            }
            // Check consonants
            else if (_consonantMap.TryGetValue(oneChar, out string? singleConsonant))
            {
                // Add implicit 'a' after previous consonant
                if (result.Length > 0 && IsDevanagariConsonant(result[result.Length - 1]))
                {
                    // Previous consonant already has implicit 'a', add virama
                    // Actually, don't add anything - just add virama when next consonant comes
                }
                result.Append(singleConsonant);
            }
            else
            {
                // Unknown character - pass through
                result.Append(oneChar);
            }
            
            i++;
        }
        
        // Add implicit 'a' at end if last char is consonant
        if (result.Length > 0 && IsDevanagariConsonant(result[result.Length - 1]))
        {
            result.Append('्'); // Add virama
        }
        
        return result.ToString();
    }

    private bool IsDevanagariConsonant(char c)
    {
        // Devanagari consonant range: U+0915 to U+0939 (क to ह)
        // Plus extended: U+0958 to U+095F (क़ to ह़)
        return (c >= '\u0915' && c <= '\u0939') ||
               (c >= '\u0958' && c <= '\u095F') ||
               c == 'क' || c == 'ख' || c == 'ग' || c == 'घ' || c == 'ङ' ||
               c == 'च' || c == 'छ' || c == 'ज' || c == 'झ' || c == 'ञ' ||
               c == 'ट' || c == 'ठ' || c == 'ड' || c == 'ढ' || c == 'ण' ||
               c == 'त' || c == 'थ' || c == 'द' || c == 'ध' || c == 'न' ||
               c == 'प' || c == 'फ' || c == 'ब' || c == 'भ' || c == 'म' ||
               c == 'य' || c == 'र' || c == 'ल' || c == 'व' || c == 'श' || c == 'ष' || c == 'स' || c == 'ह';
    }

    private bool IsPunctuation(char c)
    {
        return c == '.' || c == ',' || c == '?' || c == '!' || c == ';' || 
               c == ':' || c == '\'' || c == '"' || c == '(' || c == ')' ||
               c == '[' || c == ']' || c == '{' || c == '}' || c == '-' || c == '_' ||
               c == '/' || c == '\\' || c == '@' || c == '#' || c == '$' || 
               c == '%' || c == '^' || c == '&' || c == '*' || c == '+' || c == '=';
    }

    private char GetDevanagariDigit(char englishDigit)
    {
        return englishDigit switch
        {
            '0' => '०',
            '1' => '१',
            '2' => '२',
            '3' => '३',
            '4' => '४',
            '5' => '५',
            '6' => '७',
            '7' => '७',
            '8' => '८',
            '9' => '९',
            _ => englishDigit
        };
    }

    // Get preview of transliteration as user types
    public string GetPreview(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;
        return Transliterate(input);
    }

    // Check if last character needs space after it
    public bool NeedsSpaceAfter(string input)
    {
        if (string.IsNullOrEmpty(input))
            return false;
        char last = input[input.Length - 1];
        return char.IsLetter(last) || char.IsDigit(last);
    }
}