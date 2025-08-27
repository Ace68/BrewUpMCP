using Muflone.Messages.Events;
using Muflone.Core;
using MongoDB.Driver;
using SpiedoBresciano.Trattoria.ReadModel.DTOs;
using SpiedoBresciano.Trattoria.SharedKernel.Messages.Events;

namespace SpiedoBresciano.Trattoria.ReadModel.EventHandlers;

public sealed class SpiedoStartedHandler : IDomainEventHandlerAsync<SpiedoStarted>
{
    private readonly IMongoCollection<SpiedoDto> _collection;

    public SpiedoStartedHandler(IMongoDatabase database)
    {
        _collection = database.GetCollection<SpiedoDto>("spiedi");
    }

    public async Task HandleAsync(SpiedoStarted domainEvent, CancellationToken cancellationToken = default)
    {
        var dto = new SpiedoDto
        {
            Id = domainEvent.SpiedoId.ToString(),
            State = "Acceso",
            Birds = domainEvent.Birds.Select(b => b.Name).ToList(),
            StartedAt = domainEvent.StartedAt
        };

        await _collection.InsertOneAsync(dto, cancellationToken: cancellationToken).ConfigureAwait(false);
    }
    public void Dispose() { }
}
