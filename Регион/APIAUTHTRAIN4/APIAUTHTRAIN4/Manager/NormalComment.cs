using DBLib;

namespace APIAUTHTRAIN4.Manager
{
    public class NormalComment
    {
        public int Id { get; set; }
        public int Document_Id { get; set; }
        public string Text { get; set; }
        public string Date_Created { get; set; }
        public string Date_Updated { get; set; }
        public virtual Manager.AuthorNorm Author { get; set; }
    }
}
