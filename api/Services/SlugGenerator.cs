using System.Text;
using System.Globalization;

namespace BlogApi.Services;

public static class SlugGenerator
{
    public static string Generate(string title)
    {
        var lowerNormalizedTitle = title.ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();
        bool lastWasHyphen = false;

        foreach(char c in lowerNormalizedTitle)
        {
            if(CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (char.IsLetterOrDigit(c))
            {
                builder.Append(c);
                lastWasHyphen = false;
            } else if((char.IsWhiteSpace(c) || c == '-') && !lastWasHyphen)
            {
                builder.Append("-");
                lastWasHyphen = true;
            }
        }
        
        var result = builder.ToString().Trim('-');
        return string.IsNullOrEmpty(result) ? "post" : result;
    }
}