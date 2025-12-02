namespace Huntur_Demo_Shared.Models
{
    public class Job
    {
        public string Title { get; set; }
        public string Company { get; set; }
        public string Location { get; set; }
        public string Url { get; set; }
    }

    public class Resume
    {
        public string FileName { get; set; }
        public byte[] Content { get; set; }
    }

    public class Results
    {
        public string posting_title { get; set; }
        public string posting_description { get; set; }
        public string posting_url { get; set; }
        public string posting_date { get; set; }
        public string salary {  get; set; } 
        public string company { get; set; }
        public string city { get; set; }
    }
}
