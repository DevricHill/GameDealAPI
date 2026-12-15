using System.Text.Json.Serialization;

namespace GameDealAPI.Model.CheapShark
{
    public class CheapSharkStore
    {
        public int StoreId { get; set; }
        public string? StoreName { get; set; }
        public int IsActive { get; set; }
        public StoreImages? Images { get; set; }
    }

    

    public class StoreImages
    {
        public string? Banner { get { return CheapSharkSite + field; } set; }
        public string? Logo { get { return CheapSharkSite + field; } set; }
        public string? Icon { get { return CheapSharkSite + field; } set; }

        [JsonIgnore] private const string CheapSharkSite = "https://www.cheapshark.com";
    }
}
