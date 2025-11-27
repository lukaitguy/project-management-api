namespace ProjektniMenadzmentAPI.Models.ViewModels
{
    public class CreateResursRequest
    {
        public Guid? Id { get; set; }
        public string Naziv { get; set; }
        public string Tip { get; set; }
        public string Opis { get; set; }
        public decimal Cena { get; set; }
    }
}
