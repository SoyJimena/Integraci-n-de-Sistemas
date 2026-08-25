namespace Models.Cheques
{
    public class ChequeModel
    {
        public string? RFC { get; set; }
        public string? Descripcion { get; set; }
        public decimal Monto { get; set; }
        public decimal Retiros { get; set; }
        public DateOnly Fecha { get; set; }

    }
}
