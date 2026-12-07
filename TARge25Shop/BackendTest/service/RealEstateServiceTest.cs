using TARge25Shop.Core;
using TARge25Shop.Core.Dto;
namespace TARge25BackendTest.service;

public class RealEstateServiceTest : TestBase
{
    [Fact]
    public async Task ShouldNot_AddEmptyRealEstate_WhenReturnResult()
    {
        RealEstateDto dto = new()
        {
            //Area = 120.5,
            Location = "Test location",
            //RoomNumber = 1,
            BuildingType = "House",
            CreatedAt = DateTime.Now,
            ModifiedAt = DateTime.Now,
        };

        var result = await Svc<IRealEstateServices>().Create(dto);

        Assert.NotNull(result);
    }

    [Fact]
    public async Task Should_GetRealEstateDetails_WhenIdExists()
    {
        Guid expectedId = Guid.NewGuid();
        string expectedLocation = "Expected location";
        string expectedBuildingType = "Treehouse";
        
        await SeedRealEstateAsync(expectedId, expectedLocation, expectedBuildingType);

        var result = await Svc<IRealEstateServices>().DetailAsync(expectedId);
        
        Assert.NotNull(result);
        Assert.Equal(expectedId, result.Id);
        Assert.Equal(expectedLocation, result.Location);
        Assert.Equal(expectedBuildingType, result.BuildingType);
    }

    [Fact]
    public async Task ShouldNot_ReturnRealEstate_WhenIdDoesNotExist()
    {
        Guid wrongId = new Guid();

        var result = await Svc<IRealEstateServices>().DetailAsync(wrongId);
        
        Assert.Null(result);
    }
    
    [Fact]
    public async Task ShouldNot_GetRealEstateDetails_WhenIdIsEmptyGuid()
    {
        Guid emptyGuid = Guid.Empty;

        var result = await Svc<IRealEstateServices>().DetailAsync(emptyGuid);
        
        Assert.Null(result);
    }

    [Fact]
    public async Task Should_AddValidRealEstate_WhenResultIsReturned()
    {
        RealEstateDto dto = MockRealEstateData();
        
        var result = await Svc<IRealEstateServices>().Create(dto);
        
        Assert.NotNull(result);
        Assert.Equal("Mock Location",  result.Location);
        Assert.Equal("Bureau",  result.BuildingType);
    }

    [Fact]
    public async Task ShouldNot_AddEmptyRealEstate_WhenResultIsReturned()
    {
        RealEstateDto dto = new RealEstateDto();
        
        var result = await Svc<IRealEstateServices>().Create(dto);
        
        Assert.Null(result);
    }
    
    private RealEstateDto MockRealEstateData()
    {
        return new RealEstateDto
        {
            Location = "Mock Location",
            BuildingType = "Bureau",
            CreatedAt = DateTime.Now,
            ModifiedAt = DateTime.Now
        };
    }
}