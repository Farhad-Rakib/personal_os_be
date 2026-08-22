using System.Security.Cryptography;
using System.Text;
using Perdios.Application.PasswordEntries.Dtos;

namespace Perdios.Application.PasswordEntries;

public sealed class PasswordGeneratorService : IPasswordGeneratorService
{
    private const string UpperChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string LowerChars = "abcdefghijklmnopqrstuvwxyz";
    private const string NumberChars = "0123456789";
    private const string SymbolChars = "!@#$%^&*()-_=+[]{}";

    public string Generate(GeneratePasswordRequestDto request)
    {
        var pool = new StringBuilder();
        if (request.IncludeUpper) pool.Append(UpperChars);
        if (request.IncludeLower) pool.Append(LowerChars);
        if (request.IncludeNumbers) pool.Append(NumberChars);
        if (request.IncludeSymbols) pool.Append(SymbolChars);

        var characters = pool.ToString();
        var result = new char[request.Length];
        for (var i = 0; i < request.Length; i++)
        {
            result[i] = characters[RandomNumberGenerator.GetInt32(characters.Length)];
        }

        return new string(result);
    }
}
