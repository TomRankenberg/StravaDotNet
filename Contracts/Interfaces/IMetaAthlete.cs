namespace Contracts.Interfaces
{
    public interface IMetaAthlete
    {
        long Id { get; set; }
        string? IdStr { get; set; }

        string ToJson();
        string ToString();
    }
}