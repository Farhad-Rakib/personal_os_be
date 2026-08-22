using Perdios.Application.PasswordEntries;
using Perdios.Application.PasswordEntries.Dtos;

namespace Perdios.Application.Tests;

public class PasswordGeneratorServiceTests
{
    private readonly PasswordGeneratorService _service = new();

    [Fact]
    public void Generate_produces_a_password_of_the_requested_length()
    {
        var password = _service.Generate(new GeneratePasswordRequestDto(24, true, true, true, true));

        Assert.Equal(24, password.Length);
    }

    [Fact]
    public void Generate_with_only_numbers_selected_produces_only_digits()
    {
        var password = _service.Generate(new GeneratePasswordRequestDto(50, false, false, true, false));

        Assert.All(password, c => Assert.True(char.IsDigit(c)));
    }

    [Fact]
    public void Generate_with_only_upper_selected_produces_only_uppercase_letters()
    {
        var password = _service.Generate(new GeneratePasswordRequestDto(50, true, false, false, false));

        Assert.All(password, c => Assert.True(char.IsUpper(c)));
    }

    [Fact]
    public void Generate_with_only_lower_selected_produces_only_lowercase_letters()
    {
        var password = _service.Generate(new GeneratePasswordRequestDto(50, false, true, false, false));

        Assert.All(password, c => Assert.True(char.IsLower(c)));
    }

    [Fact]
    public void Generate_with_only_symbols_selected_produces_no_letters_or_digits()
    {
        var password = _service.Generate(new GeneratePasswordRequestDto(50, false, false, false, true));

        Assert.All(password, c => Assert.False(char.IsLetterOrDigit(c)));
    }

    [Fact]
    public void Generate_with_multiple_sets_only_uses_characters_from_the_selected_sets()
    {
        var password = _service.Generate(new GeneratePasswordRequestDto(50, true, false, true, false));

        Assert.All(password, c => Assert.True(char.IsUpper(c) || char.IsDigit(c)));
    }

    [Fact]
    public void Generate_is_not_deterministic_across_calls()
    {
        var first = _service.Generate(new GeneratePasswordRequestDto(32, true, true, true, true));
        var second = _service.Generate(new GeneratePasswordRequestDto(32, true, true, true, true));

        Assert.NotEqual(first, second);
    }
}
