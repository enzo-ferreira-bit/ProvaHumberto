public interface IVotoRepository
{
    void Adicionar(Voto voto);
    IEnumerable<Voto> ListarPorCandidato(int numeroCandidato);
}