namespace OnlineStoreEntity.DTO.CustomerDTO
{
    public class CreateCustomerDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; }
       
    }
}
