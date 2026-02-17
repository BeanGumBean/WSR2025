using DBLib;
using Microsoft.EntityFrameworkCore;

namespace APIAUTHTRAIN4.Manager
{
    public class ContexnDB : DbContext
    {
        public ContexnDB(DbContextOptions<ContexnDB> options) : base(options){ }

        public virtual DbSet<Author> Author { get; set; }
        public virtual DbSet<CommentOfDocument> CommentOfDocument { get; set; }
        public virtual DbSet<Documents> Documents { get; set; }
        public virtual DbSet<Worker> Worker { get; set; }
    }
}
