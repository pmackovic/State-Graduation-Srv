namespace MaturaApp.Models
{
    public class Student
    {
        public string Id { get; set; }
        public string Skola { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Odeljenje { get; set; }
        public string TipMature { get; set; }
        public string Jezik { get; set; }
        public string Predmet1 { get; set; }
        public string Predmet2 { get; set; }
        public string Predmet3 { get; set; }

        public string ToCsv()
        {
            return $"{Id};{Skola};{Ime};{Prezime};{Odeljenje};{TipMature};{Jezik};{Predmet1};{Predmet2};{Predmet3}";
        }
    }
}