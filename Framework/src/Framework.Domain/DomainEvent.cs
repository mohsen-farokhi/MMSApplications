using MediatR;

namespace Framework.Domain
{
    public abstract record DomainEvent : INotification;
}