using Microsoft.AspNetCore.Mvc;
using MaturaApp.Models;

namespace MaturaApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaturaController : ControllerBase
    {
        private readonly string putanjaStudenti = "studenti.csv";
        private readonly string putanjaProfili = "profili.csv";

        [HttpGet("studenti")]
        public List<Student> GetStudenti()
        {
            List<Student> lista = new List<Student>();
            
            if (!System.IO.File.Exists(putanjaStudenti)) return lista;

            string[] linije = System.IO.File.ReadAllLines(putanjaStudenti);
            foreach (string linija in linije)
            {
                if (string.IsNullOrWhiteSpace(linija)) continue;
                string[] d = linija.Split(';');
                lista.Add(new Student 
                { 
                    Id = d[0], Skola = d[1], Ime = d[2], Prezime = d[3], Odeljenje = d[4], 
                    TipMature = d[5], Jezik = d[6], Predmet1 = d[7], Predmet2 = d[8], Predmet3 = d[9] 
                });
            }
            return lista;
        }

        [HttpPost("snimi-studenta")]
        public IActionResult SacuvajStudenta([FromBody] Student s)
        {
            if (string.IsNullOrEmpty(s.Id))
            {
                s.Id = Guid.NewGuid().ToString();
                
                System.IO.File.AppendAllLines(putanjaStudenti, new[] { s.ToCsv() });
            }
            else
            {
                var sviStudenti = GetStudenti();
                var index = sviStudenti.FindIndex(x => x.Id == s.Id);
                if (index != -1)
                {
                    sviStudenti[index] = s;
                    List<string> noveLinije = sviStudenti.Select(st => st.ToCsv()).ToList();
                    
                    System.IO.File.WriteAllLines(putanjaStudenti, noveLinije);
                }
            }
            return Ok();
        }

        [HttpDelete("obrisi-studenta/{id}")]
        public IActionResult ObrisiStudenta(string id)
        {
            var sviStudenti = GetStudenti();
            sviStudenti.RemoveAll(x => x.Id == id);
            
            List<string> noveLinije = sviStudenti.Select(st => st.ToCsv()).ToList();
            
            System.IO.File.WriteAllLines(putanjaStudenti, noveLinije);
            
            return Ok();
        }

        [HttpGet("profili")]
        public List<MaturaMustra> GetProfili()
        {
            List<MaturaMustra> lista = new List<MaturaMustra>();
            
            if (!System.IO.File.Exists(putanjaProfili)) return lista;

            string[] linije = System.IO.File.ReadAllLines(putanjaProfili);
            foreach (string linija in linije)
            {
                if (string.IsNullOrWhiteSpace(linija)) continue;
                string[] d = linija.Split(';');
                lista.Add(new MaturaMustra { Naziv = d[0], Tip = d[1], Jezik = d[2], P1 = d[3], P3 = d[4] });
            }
            return lista;
        }

        [HttpPost("snimi-profil")]
        public IActionResult SacuvajProfil([FromBody] MaturaMustra p)
        {
            System.IO.File.AppendAllLines(putanjaProfili, new[] { p.ToCsv() });
            return Ok();
        }
    }
}