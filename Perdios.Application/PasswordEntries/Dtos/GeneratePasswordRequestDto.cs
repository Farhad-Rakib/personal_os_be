namespace Perdios.Application.PasswordEntries.Dtos;

public sealed record GeneratePasswordRequestDto(
    int Length,
    bool IncludeUpper,
    bool IncludeLower,
    bool IncludeNumbers,
    bool IncludeSymbols);
