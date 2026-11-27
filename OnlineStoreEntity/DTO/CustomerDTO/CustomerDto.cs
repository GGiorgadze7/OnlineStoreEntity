namespace OnlineStoreEntity.DTO.CustomerDTO
{
    public class CustomerDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; }
        public DateTime CreateDate { get; set; }


    }
}
