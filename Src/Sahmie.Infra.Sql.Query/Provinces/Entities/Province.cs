namespace Sahmie.Infra.Sql.Queries.Provinces.Entities
{
    public class Province
    {
        public long Id { get; set; }
        public Guid BusinessId { get; set; }

        public string Title { get; set; } = null!;
        public string? Abbrevation { get; set; }
        public int? Code { get; set; }
        public long CountryId { get; set; }
        public bool IsDeleted { get; set; }

        public string? CreatedByUserId { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public string? ModifiedByUserId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }
}
