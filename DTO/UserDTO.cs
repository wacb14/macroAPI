namespace macroAPI.DTO
{
    public class UserDTO
    {
        public long IdUser { get; set; }
        public required string Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}