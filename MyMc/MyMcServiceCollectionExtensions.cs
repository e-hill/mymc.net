using Microsoft.Extensions.DependencyInjection;
using MyMc.Mappers;
using MyMc.Processors;
using MyMc.Services;

namespace MyMc;

public static class MyMcServiceCollectionExtensions
{
    public static IServiceCollection AddMyMc(
        this IServiceCollection services,
        MyMcRegistrationOptions options = default)
    {
        ArgumentNullException.ThrowIfNull(services);

        MyMcRegistration.Register(options);
        services.AddSingleton(typeof(MyMcRegistrationOptions), options);
        services.AddSingleton<ISuperblockProcessor, SuperblockProcessor>();
        services.AddSingleton<IIndirectFatTableProcessor, IndirectFatTableProcessor>();
        services.AddSingleton<IFatTableProcessor, FatTableProcessor>();
        services.AddSingleton<IAllocatableClustersProcessor, AllocatableClustersProcessor>();
        services.AddSingleton<IReservedClustersProcessor, ReservedClustersProcessor>();
        services.AddSingleton<IBackupBlock1Processor, BackupBlock1Processor>();
        services.AddSingleton<IBackupBlock2Processor, BackupBlock2Processor>();
        services.AddSingleton<IProcessManagerService, ProcessManagerService>();
        services.AddSingleton<MemoryCardSaveMapper>();
        services.AddSingleton<MemoryCardMapper>();
        services.AddSingleton<IMemoryCardOperations, MemoryCardOperations>();
        return services;
    }
}
