using Muflone.Messages.Events;
using Muflone.Core;
using MongoDB.Driver;
using SpiedoBresciano.Trattoria.ReadModel.DTOs;
using SpiedoBresciano.Trattoria.SharedKernel.Messages.Events;

namespace SpiedoBresciano.Trattoria.ReadModel.EventHandlers;

public sealed class SpiedoSuspendedHandler : IDomainEventHandlerAsync<SpiedoSuspended>
{
    private readonly IMongoCollection<SpiedoDto> _collection;
    public SpiedoSuspendedHandler(IMongoDatabase db) => _collection = db.GetCollection<SpiedoDto>("spiedi");
    public Task HandleAsync(SpiedoSuspended domainEvent, CancellationToken cancellationToken = default)
        => _collection.UpdateOneAsync(x => x.Id == domainEvent.AggregateId.ToString(), Builders<SpiedoDto>.Update.Set(x => x.State, "Sospeso"), cancellationToken: cancellationToken);
    public void Dispose() { }
}

public sealed class SpiedoResumedHandler : IDomainEventHandlerAsync<SpiedoResumed>
{
    private readonly IMongoCollection<SpiedoDto> _collection;
    public SpiedoResumedHandler(IMongoDatabase db) => _collection = db.GetCollection<SpiedoDto>("spiedi");
    public Task HandleAsync(SpiedoResumed domainEvent, CancellationToken cancellationToken = default)
        => _collection.UpdateOneAsync(x => x.Id == domainEvent.AggregateId.ToString(), Builders<SpiedoDto>.Update.Set(x => x.State, "Acceso"), cancellationToken: cancellationToken);
    public void Dispose() { }
}

public sealed class SpiedoFinishedHandler : IDomainEventHandlerAsync<SpiedoFinished>
{
    private readonly IMongoCollection<SpiedoDto> _collection;
    public SpiedoFinishedHandler(IMongoDatabase db) => _collection = db.GetCollection<SpiedoDto>("spiedi");
    public Task HandleAsync(SpiedoFinished domainEvent, CancellationToken cancellationToken = default)
        => _collection.UpdateOneAsync(x => x.Id == domainEvent.AggregateId.ToString(), Builders<SpiedoDto>.Update.Set(x => x.State, "Terminato"), cancellationToken: cancellationToken);
    public void Dispose() { }
}
