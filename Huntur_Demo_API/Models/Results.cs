namespace Huntur_Demo_API.Models
{
    public class GoogleSearchResponse
    {
        public List<GoogleResult> Results { get; set; }
    }

    public class GoogleResult
    {
        public GoogleContent Content { get; set; }
    }

    public class GoogleContent
    {
        public List<GoogleOrganicResult> Organic { get; set; }
    }

    public class GoogleOrganicResult
    {
        public string Title { get; set; }
        public string Link { get; set; }
        public string Snippet { get; set; }
    }

}
