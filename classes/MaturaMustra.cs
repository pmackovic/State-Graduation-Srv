namespace MaturaApp.Models
{
    public class MaturaMustra
    {
        public string Naziv { get; set; }
        public string Tip { get; set; }
        public string Jezik { get; set; }
        public string P1 { get; set; }
        public string P3 { get; set; }

        public string ToCsv()
        {
            return $"{Naziv};{Tip};{Jezik};{P1};{P3}";
        }
    }
}