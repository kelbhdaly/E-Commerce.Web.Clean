using Shared.DataTransferObject.IdentityDtos;

namespace Shared.DataTransferObject.OrderDTOs
{
    public class OrderDto
    {
        public string BasketId { get; set; } = default!;
        public int DeliveryMethodId { get; set; }
        public AddressDto ShipToAddress { get; set; } = default!;
    }
}
