namespace LostAndFoundDesktop.Models;

public class Claim
{
    public int ClaimId 
    { get; set; }
    public int ItemId 
    { get; set; }
    public int ClaimedBy
    { get; set; }
    public DateTime ClaimDate
    { get; set; }
    public string ClaimStatus
    { get; set; } = "Pending";
}
