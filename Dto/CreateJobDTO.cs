namespace Dapper.Web.Dto
{
    public class CreateJobDTO
    {
        public string title { get; init; } = string.Empty;
        public decimal beginning_salary { get; init; }
    }
}