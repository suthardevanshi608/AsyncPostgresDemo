using System.ComponentModel.DataAnnotations;

namespace AsyncPostgresDemo.Model
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
