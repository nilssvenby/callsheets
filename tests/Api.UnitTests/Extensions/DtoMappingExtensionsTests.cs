using api.Extensions;
using Api.UnitTests.Fixtures;
using Xunit;

namespace Api.UnitTests.Extensions;

public class DtoMappingExtensionsTests
{
    [Fact]
    public void ToModel_PreservesProductionTitle()
    {
        var dto = CallsheetSamples.CreateDto();

        var model = dto.ToModel();

        Assert.Equal(dto.ProductionInfo.Title, model.ProductionInfo.Title);
    }
}
