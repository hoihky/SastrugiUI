using SastrugiUI.Controls;

namespace SastrugiUI.UnitTests;

public class SastrugiValidationResultTests
{
    [Fact]
    public void Valid_result_has_no_error()
    {
        var result = SastrugiValidationResult.Valid;
        Assert.True(result.IsValid);
        Assert.Null(result.ErrorMessage);
    }

    [Fact]
    public void Invalid_result_stores_message()
    {
        var result = SastrugiValidationResult.Invalid("Required");
        Assert.False(result.IsValid);
        Assert.Equal("Required", result.ErrorMessage);
    }
}
