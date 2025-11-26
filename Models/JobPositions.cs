namespace Dapper.Web.Models
{
    public class JobPositions
    {
        public int id { get; set; }
        public string title { get; set; } = string.Empty;   
        public decimal beginning_salary { get; set; }
    }
}