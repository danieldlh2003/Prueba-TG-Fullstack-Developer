namespace ProductionTracking.Domain.Exceptions;

public class NotFoundException : DomainException
{
    public NotFoundException(string resource, object key)
        : base($"{resource} no encontrado: {key}") { }
}
