using AutoMapper;

namespace Tests.Helpers
{
    public static class TestMapper
    {
        // Uses the real profile, so controller tests also check the DTO mappings.
        public static IMapper Create()
        {
            MapperConfiguration configuration = new MapperConfiguration(cfg => cfg.AddProfile<Service.Mapper>());
            return configuration.CreateMapper();
        }
    }
}
