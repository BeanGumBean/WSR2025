using DBLib;
using Microsoft.EntityFrameworkCore;

namespace APIDBTRAIN4.Manager
{
    public class ContextDB : DbContext
    {
        public ContextDB(DbContextOptions<ContextDB> options) : base(options){ }

        public virtual DbSet<Cabinet> Cabinet { get; set; }
        public virtual DbSet<Division> Division { get; set; }
        public virtual DbSet<Event> Event { get; set; }
        public virtual DbSet<News> News { get; set; }
        public virtual DbSet<Post> Post { get; set; }
        public virtual DbSet<StatusOfEvent> StatusOfEvent { get; set; }
        public virtual DbSet<Subdivision> Subdivision { get; set; }
        public virtual DbSet<TypeOfEvent> TypeOfEvent { get; set; }
        public virtual DbSet<Worker> Worker { get; set; }
        public virtual DbSet<WorkingCalendar> WorkingCalendar { get; set; }
    }
}
