namespace DomainLayer.Exceptions
{
    public sealed class AddressNotFoundException (string user): NotFoundException($"User {user} Not Found Address")
    {

    }
}
